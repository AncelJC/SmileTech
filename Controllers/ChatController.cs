using Microsoft.AspNetCore.Mvc;
using SmileTech.Services;

public class ChatController : Controller
{
    private readonly OpenRouterChatService _chat;

    public ChatController(OpenRouterChatService chat)
    {
        _chat = chat;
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
            return Json(new { respuesta });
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
}
