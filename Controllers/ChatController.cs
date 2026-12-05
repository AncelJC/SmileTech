using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SmileTech.Repository;
using SmileTech.Services;

public class ChatController : Controller
{
    private readonly OpenRouterChatService _chat;
    private readonly PacienteRepository _repo;

    public ChatController(OpenRouterChatService chat, PacienteRepository repo)
    {
        _chat = chat;
        _repo = repo;
    }

    // GET: CHAT
    public IActionResult Index()
    {
        ViewBag.ApiConfigurada = _chat.TieneApiKey();
        return View();
    }

    // Modelos de la petición JSON desde el navegador.
    public record ChatMensaje(string Rol, string Contenido);
    public record ChatPeticion(string? Mensaje, List<ChatMensaje>? Historial);

    // Modelos del "function calling": la IA responde con este JSON
    // cuando detecta que el usuario quiere registrar un paciente.
    private record ChatAccion(string? Accion, ChatDatos? Datos);
    private record ChatDatos(string? Nombres, string? Apellidos, string? Documento,
        string? FechaNacimiento, string? Telefono);

    // POST: CHAT/ENVIAR  (recibe y devuelve JSON)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enviar([FromBody] ChatPeticion peticion)
    {
        if (peticion is null || string.IsNullOrWhiteSpace(peticion.Mensaje))
        {
            return BadRequest(new { error = "El mensaje no puede estar vacío." });
        }

        try
        {
            // Se envían solo los últimos 10 mensajes para no exceder el límite del modelo.
            var historial = peticion.Historial?
                .Where(m => !string.IsNullOrWhiteSpace(m.Contenido))
                .TakeLast(10)
                .Select(m => (m.Rol, m.Contenido))
                .ToList();

            var respuesta = await _chat.EnviarAsync(peticion.Mensaje.Trim(), historial);

            // Function calling: si la IA devolvió el JSON de registro,
            // se ejecuta la acción en la base de datos y se responde con
            // la confirmación (o el error exacto) en lugar del JSON crudo.
            var respuestaFinal = await ProcesarRespuestaIAAsync(respuesta);

            return Json(new { respuesta = respuestaFinal });
        }
        catch (HttpRequestException)
        {
            return StatusCode(502, new { error = "No hay conexión con el servicio de IA. Revisa tu internet o la URL de OpenRouter." });
        }
        catch (Exception)
        {
            return StatusCode(500, new { error = "Ocurrió un error inesperado al procesar el mensaje." });
        }
    }

    // ============================================================
    // FUNCTION CALLING
    // Analiza la respuesta de la IA. Si contiene el JSON de la
    // acción "registrar_paciente", guarda el paciente con el
    // PacienteRepository (SP sp_insertar_pacientes) y devuelve un
    // mensaje de confirmación o el error exacto (ej. documento duplicado).
    // ============================================================
    private async Task<string> ProcesarRespuestaIAAsync(string respuesta)
    {
        if (string.IsNullOrWhiteSpace(respuesta))
        {
            return respuesta;
        }

        var jsonAccion = ExtraerJson(respuesta);
        if (jsonAccion is null)
        {
            return respuesta; // Charla normal: se devuelve el texto tal cual.
        }

        ChatAccion? accion;
        try
        {
            var opciones = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            accion = JsonSerializer.Deserialize<ChatAccion>(jsonAccion, opciones);
        }
        catch (JsonException)
        {
            return respuesta; // No era el JSON de acción válido.
        }

        if (accion is null ||
            !string.Equals(accion.Accion, "registrar_paciente", StringComparison.OrdinalIgnoreCase) ||
            accion.Datos is null)
        {
            return respuesta;
        }

        var d = accion.Datos;

        // Validación de los datos mínimos del paciente.
        if (string.IsNullOrWhiteSpace(d.Nombres) ||
            string.IsNullOrWhiteSpace(d.Apellidos) ||
            string.IsNullOrWhiteSpace(d.Documento))
        {
            return "No pude registrar el paciente todavía: necesito al menos los " +
                   "nombres, los apellidos y el documento de identidad. " +
                   "¿Me puedes indicar los datos que faltan?";
        }

        if (!DateTime.TryParse(d.FechaNacimiento?.Trim(), CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var fechaNacimiento))
        {
            return "No pude registrar el paciente: la fecha de nacimiento \"" +
                   (d.FechaNacimiento ?? "") + "\" no es válida. Indícame la fecha con " +
                   "el formato AAAA-MM-DD (ejemplo: 1995-08-20).";
        }

        var paciente = new SmileTech.Models.Paciente
        {
            Nombres = d.Nombres.Trim(),
            Apellidos = d.Apellidos.Trim(),
            DocumentoIdentidad = d.Documento.Trim(),
            FechaNacimiento = fechaNacimiento,
            Telefono = d.Telefono?.Trim() ?? string.Empty,
            FechaRegistro = DateTime.Now,
            Activo = true
        };

        try
        {
            var id = await _repo.InsertarPaciente(paciente);
            return $"¡Listo! El paciente {paciente.Nombres} {paciente.Apellidos} " +
                   $"ha sido registrado correctamente en el sistema (Id #{id}).";
        }
        catch (SqlException ex)
        {
            // Error exacto del Stored Procedure (ej. documento duplicado,
            // error 50001) para que el usuario sepa qué corregir.
            return "No se pudo registrar el paciente: " + ex.Message;
        }
        catch (Exception)
        {
            return "No se pudo registrar el paciente porque no hay conexión con " +
                   "la base de datos. Verifica que SQL Server esté en ejecución e inténtalo de nuevo.";
        }
    }

    // Extrae el primer bloque JSON {...} de la respuesta de la IA
    // (tolera texto alrededor y bloques de código markdown).
    private static string? ExtraerJson(string texto)
    {
        var inicio = texto.IndexOf('{');
        var fin = texto.LastIndexOf('}');

        if (inicio < 0 || fin <= inicio)
        {
            return null;
        }

        var candidato = texto.Substring(inicio, fin - inicio + 1);

        // Solo es una acción si menciona explícitamente la palabra clave.
        return candidato.Contains("registrar_paciente", StringComparison.OrdinalIgnoreCase)
            ? candidato
            : null;
    }
}
