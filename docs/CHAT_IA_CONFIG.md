# Chat IA de SmileTech - Configuración de OpenRouter

El proyecto incluye un asistente de Chat IA en el menú (**Chat IA**). Usa la API de
[OpenRouter](https://openrouter.ai), que da acceso a modelos gratuitos y de pago.

## 1. Obtener tu API key

1. Crea una cuenta en <https://openrouter.ai>.
2. Entra a <https://openrouter.ai/keys> y pulsa **Create Key**.
3. Copia la key (empieza por `sk-or-...`).

## 2. COLOCA TU API KEY AQUÍ

Abre el archivo **`appsettings.json`** en la raíz del proyecto y busca esta sección:

```json
"OpenRouter": {
  "ApiKey": "COLOCA_TU_API_KEY_AQUI",
  "Model": "openai/gpt-oss-20b:free",
  "Url": "https://openrouter.ai/api/v1/chat/completions"
}
```

Reemplaza `COLOCA_TU_API_KEY_AQUI` por tu key real:

```json
"ApiKey": "sk-or-v1-tu-key-completa"
```

Guarda y reinicia el proyecto (F5). Entra al menú **Chat IA** y prueba.

## 3. NUNCA subas tu key real a GitHub

- En el repositorio, `appsettings.json` queda con el texto `COLOCA_TU_API_KEY_AQUI`.
- Cuando cambies la key en tu entorno local, **no hagas commit de ese archivo**.
  Para que Git lo ignore en tus commits locales ejecuta una sola vez:

  ```bash
  git update-index --skip-worktree appsettings.json
  ```

  Así puedes poner tu key con total seguridad y el repositorio no la verá.
  Para volver a subir cambios del archivo (solo con el placeholder):

  ```bash
  git update-index --no-skip-worktree appsettings.json
  ```

## 4. Cambiar de modelo

El modelo por defecto es `openai/gpt-oss-20b:free` (gratuito). Puedes cambiar el
valor de `"Model"` por cualquiera del catálogo de <https://openrouter.ai/models>,
por ejemplo:

| Modelo | Coste |
| --- | --- |
| `openai/gpt-oss-20b:free` | Gratis |
| `meta-llama/llama-3.3-70b-instruct:free` | Gratis |
| `openai/gpt-4o-mini` | De pago |

## 5. Qué puede hacer el asistente

- Guía paso a paso para **registrar pacientes**, **agendar citas**, gestionar
  odontólogos, especialidades, tratamientos y usuarios del sistema.
- Responde dudas odontológicas generales con recomendación de acudir al especialista.
- Mantiene el contexto de la conversación (últimos 10 mensajes).

Si no configuraste la key, la página del chat muestra una advertencia con las
instrucciones y el servicio responde con un mensaje amable en lugar de fallar.
