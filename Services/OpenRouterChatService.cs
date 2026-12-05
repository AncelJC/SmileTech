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
        private const string PromptSistema =
            "Eres el asistente virtual de la clínica dental SmileTech. " +
            "Responde SIEMPRE en español, de forma breve, clara y amable. " +
            "Conoces el sistema y puedes guiar al usuario paso a paso en sus funciones: " +
            "registrar pacientes (menú Pacientes > botón Registrar; se piden nombres, apellidos, " +
            "documento de identidad, fecha de nacimiento, sexo y datos de contacto), " +
            "agendar citas (menú Citas > Registrar; se elige paciente, odontólogo, fecha, hora, " +
            "duración y motivo), gestionar odontólogos y especialidades, consultar tratamientos " +
            "y categorías, y administrar usuarios. " +
            "Si preguntan por temas odontológicos generales (higiene, dolor de muelas, " +
            "blanqueamiento, etc.) da información orientativa y recomienda acudir al odontólogo. " +
            "Nunca inventes datos de pacientes ni de la base de datos: solo guías sobre el uso del sistema.";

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
