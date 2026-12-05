using System.Text;
using System.Text.Json;

namespace SmileTech.Services
{
    // ============================================================
    // CHAT IA - Servicio de OpenRouter (https://openrouter.ai)
    // ============================================================
    // La API key se configura en appsettings.json -> "OpenRouter:ApiKey".
    // En GitHub el archivo queda con el placeholder "COLOCA_TU_API_KEY_AQUI";
    // cada desarrollador coloca su propia key en su entorno local y
    // NUNCA la sube al repositorio (ver docs/CHAT_IA_CONFIG.md).
    public class OpenRouterChatService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        // Personalidad y conocimientos del asistente de SmileTech.
        // Incluye el protocolo de "function calling": cuando el usuario
        // pide registrar un paciente con sus datos, la IA responde
        // ÚNICAMENTE con el JSON de acción y el ChatController lo ejecuta.
        private const string PromptSistema =
            "Eres el asistente virtual de la clínica dental SmileTech. " +
            "Responde SIEMPRE en español, de forma breve, clara y amable. " +
            "PUEDES REGISTRAR PACIENTES en el sistema de forma automática. " +
            "Cuando el usuario pida registrar un paciente y entregue sus datos, responde ÚNICAMENTE " +
            "con este JSON, sin texto adicional y sin bloques de código markdown: " +
            "{\"accion\": \"registrar_paciente\", \"datos\": {\"nombres\": \"...\", \"apellidos\": \"...\", " +
            "\"documento\": \"...\", \"fechaNacimiento\": \"YYYY-MM-DD\", \"telefono\": \"...\"}}. " +
            "Incluye en el JSON únicamente los campos que el usuario haya indicado. " +
            "Si faltan los nombres, los apellidos o el documento de identidad, NO generes el JSON: " +
            "pide al usuario los datos que faltan con un mensaje de texto normal. " +
            "Si el usuario solo conversa, pregunta por el uso del sistema o consulta temas odontológicos " +
            "generales (higiene, dolor de muelas, blanqueamiento, etc.), responde con texto normal " +
            "(nunca JSON) y recomienda acudir al odontólogo cuando corresponda. " +
            "Conoces el sistema y puedes guiar al usuario paso a paso: registrar pacientes (menú " +
            "Pacientes > botón Registrar), agendar citas (menú Citas > Registrar), gestionar " +
            "odontólogos, especialidades, tratamientos, categorías y usuarios. " +
            "Nunca inventes datos de pacientes ni de la base de datos.";

        public OpenRouterChatService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;
        }

        // Indica si ya se colocó una API key real en el archivo de configuración.
        public bool TieneApiKey()
        {
            var key = _config["OpenRouter:ApiKey"];
            return !string.IsNullOrWhiteSpace(key)
                && key != "COLOCA_TU_API_KEY_AQUI";
        }

        // Envia el mensaje (con historial breve) y devuelve el texto de respuesta.
        public async Task<string> EnviarAsync(string mensaje,
            List<(string Rol, string Contenido)>? historial)
        {
            if (!TieneApiKey())
            {
                return "El asistente no está configurado todavía. " +
                       "Abre appsettings.json y en la sección \"OpenRouter\" reemplaza " +
                       "COLOCA_TU_API_KEY_AQUI por tu API key de https://openrouter.ai/keys";
            }

            var url = _config["OpenRouter:Url"] ?? "https://openrouter.ai/api/v1/chat/completions";
            var model = _config["OpenRouter:Model"] ?? "openai/gpt-oss-20b:free";

            var mensajes = new List<object> { new { role = "system", content = PromptSistema } };

            if (historial != null)
            {
                foreach (var (rol, textoMensaje) in historial)
                {
                    var role = rol == "user" ? "user" : "assistant";
                    mensajes.Add(new { role, content = textoMensaje });
                }
            }

            mensajes.Add(new { role = "user", content = mensaje });

            var cuerpo = new
            {
                model,
                messages = mensajes,
                temperature = 0.4,
                max_tokens = 700
            };

            var peticion = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(cuerpo),
                    Encoding.UTF8,
                    "application/json")
            };
            peticion.Headers.Add("Authorization", "Bearer " + _config["OpenRouter:ApiKey"]);

            var respuestaHttp = await _http.SendAsync(peticion);
            var texto = await respuestaHttp.Content.ReadAsStringAsync();

            if (!respuestaHttp.IsSuccessStatusCode)
            {
                return "La IA no pudo responder (error " +
                       (int)respuestaHttp.StatusCode + "). Verifica tu API key y tu modelo en appsettings.json.";
            }

            using var doc = JsonDocument.Parse(texto);
            var contenido = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return string.IsNullOrWhiteSpace(contenido)
                ? "La IA devolvió una respuesta vacía. Intenta de nuevo."
                : contenido.Trim();
        }
    }
}
