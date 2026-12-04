# SmileTech — Corrección de Pacientes y Citas + Validaciones Estrictas

Fecha: 2026-12-05 · Proyecto: ASP.NET Core MVC 8 (net8.0) + SQL Server (localdb) + EF Core + Stored Procedures

---

## 1. Causa raíz de los problemas de guardado

### Citas (error al guardar)
- Las columnas `Motivo` y `Observaciones` de la tabla `Citas` son **NOT NULL** en la base de datos, pero el formulario permitía guardar el motivo vacío → EF Core intentaba insertar `NULL` → `SqlException` al hacer `SaveChangesAsync()`.
- Si no se seleccionaba paciente u odontólogo, llegaban `PacienteId = 0` / `OdontologoId = 0` → violación de llave foránea sin mensaje claro.
- `DuracionMinutos` y `Estado` no tenían ningún control de rango/catálogo.
- No existía validación de fecha pasada (se podían agendar citas en el pasado desde la app).

### Pacientes (error al guardar)
- El índice único de `DocumentoIdentidad` provocaba una excepción **no manejada** (página de error 500) al registrar o editar con un documento duplicado.
- El botón "Eliminar" hacía **borrado físico** (`Remove`), que explota con error de llave foránea si el paciente tiene citas, historias u odontogramas (las FK están en `Restrict`). Los SPs ya traían `sp_cambiarEstado_pacientes` para baja lógica pero **nadie lo usaba**.

### Funciones faltantes
- Los SPs `sp_insertar_pacientes`, `sp_actualizar_pacientes`, `sp_insertar_citas`, `sp_actualizar_citas`, `sp_cambiarEstado_*` existían en los scripts pero **no había funciones en los repositorios ni los controladores los invocaban** (Create/Edit usaban EF directo, sin las validaciones de los SPs).
- Adicional: `OdontologoRepository` llamaba a SPs que **no existen** (`sp_registrar_odontologo`, `sp_actualizar_odontologo`, `sp_desactivar_odontologo`) → el módulo Odontólogos fallaría al guardar. Se corrigió a los nombres reales.

---

## 2. Archivos modificados / creados (17)

| # | Archivo | Estado | Qué se cambió |
|---|---------|--------|---------------|
| 1 | `Data/Sp/sp_citas.txt` | Modificado | `sp_insertar_citas` y `sp_actualizar_citas`: validaciones estrictas (paciente/odontólogo > 0 y existentes, fecha obligatoria y no pasada, duración 1–600, motivo obligatorio, estado dentro del catálogo `Pendiente|Confirmada|EnCurso|Atendida|Cancelada|NoAsistio`), `Observaciones` nunca NULL (`ISNULL(..., N'')`), trim de textos y `SYSDATETIME()` local en vez de `SYSUTCDATETIME()` (la app guarda hora local). `sp_cambiarEstado_citas` valida el catálogo de estados. |
| 2 | `Data/Sp/sp_pacientes.txt` | Modificado | `sp_insertar_pacientes` y `sp_actualizar_pacientes`: validan nombres/apellidos/documento obligatorios, documento **solo números** (`LIKE '%[^0-9]%'`), fecha de nacimiento obligatoria y no futura, teléfono y teléfono de emergencia **solo números**. Mensajes de error con `THROW` numerados (50001–50009). |
| 3 | `Models/Paciente.cs` | Modificado | DataAnnotations: documento `^[0-9]{6,20}$`, teléfonos `^[0-9]{6,20}$`, nombres/apellidos solo letras, sexo solo `M`/`F`, email con formato, mensajes de error en español. |
| 4 | `Models/Cita.cs` | Modificado | `Motivo` ahora `[Required]` + máx. 500 caracteres (corregía el crash de insertar NULL), `Observaciones` máx. 500 y por defecto `""`, `PacienteId`/`OdontologoId` con `[Range(1, ...)]`, `DuracionMinutos` con `[Range(1, 600)]`, `Estado` con expresión regular del catálogo. |
| 5 | `Repository/PacienteRepository.cs` | Modificado | Funciones nuevas: `InsertarPaciente()` (SP `sp_insertar_pacientes`, devuelve Id), `ActualizarPaciente()` (SP `sp_actualizar_pacientes`), `CambiarEstadoPaciente(id, activo)` (SP `sp_cambiarEstado_pacientes`), `ObtenerPorId(id)` (SP `sp_obtenerPorId_pacientes`). Listados paginado/completo ahora mapean las 14 columnas (antes saltaban Direccion/Ocupacion/ContactoEmergencia/TelefonoEmergencia) y usan parámetros tipados. |
| 6 | `Repository/CitaRepository.cs` | Modificado | Funciones nuevas: `InsertarCita()` (SP `sp_insertar_citas`), `ActualizarCita()` (SP `sp_actualizar_citas`), `CambiarEstadoCita(id, estado)` (SP `sp_cambiarEstado_citas`), `ObtenerPorId(id)` (SP `sp_obtenerPorId_citas`). Listados con parámetros tipados y trim de filtros. |
| 7 | `Controllers/PacientesController.cs` | Modificado | Create/Edit ahora guardan **vía SP** (el SP valida duplicados en BD) con `catch (SqlException)` que traduce los errores 50001/2601/2627/547 a mensajes amigables en `ModelState` (ya no crashea con documento duplicado). Validaciones extra en servidor: fecha de nacimiento no futura ni > 120 años, normalización/trim de todos los campos. Delete ahora es **baja lógica** vía `CambiarEstadoPaciente(id, false)`; se agregó acción `Activar` para reactivar. Mensajes de éxito con `TempData`. |
| 8 | `Controllers/CitasController.cs` | Modificado | Create/Edit guardan **vía SP** con `catch (SqlException)` que mapea 50001–50008 a mensajes claros (solapamiento de horario, motivo obligatorio, etc.). Validaciones en servidor: paciente y odontólogo existen y están activos, fecha obligatoria / no pasada al crear / máx. 1 año a futuro, estado dentro del catálogo. Delete convertido a **baja lógica** (Activo=0 y estado Cancelada) en vez de borrado físico. Nueva acción `CambiarEstado(id, estado)` para el flujo de atención. `Details`/`Delete` (GET) ahora leen del SP `sp_obtenerPorId_citas`. |
| 9 | `Views/Pacientes/Create.cshtml` | Modificado | `maxlength` en todos los inputs, `inputmode="numeric"` y placeholder "Solo números" en DocumentoIdentidad, Telefono y TelefonoEmergencia (la validación de regex se activa sola en cliente vía jquery-validation). |
| 10 | `Views/Pacientes/Edit.cshtml` | Modificado | Igual que Create. |
| 11 | `Views/Pacientes/Index.cshtml` | Modificado | Alerta Bootstrap que muestra `TempData["Mensaje"]` tras guardar/desactivar. |
| 12 | `Views/Citas/Create.cshtml` | Modificado | `maxlength="500"` en Motivo/Observaciones, `max="600"` en Duración. |
| 13 | `Views/Citas/Edit.cshtml` | Modificado | Igual que Create. |
| 14 | `Views/Citas/Index.cshtml` | Modificado | Alerta Bootstrap para `TempData["Mensaje"]`. |
| 15 | `Views/Citas/Details.cshtml` | Modificado | Muestra `Model.NombrePaciente` / `Model.NombreOdontologo` (datos que devuelve el SP) en lugar de la navegación `Model.Paciente?.Nombres` que quedaba vacía al leer por SP. |
| 16 | `Views/Citas/Delete.cshtml` | Modificado | Igual que Details. |
| 17 | `Repository/OdontologoRepository.cs` | Modificado | **Corrección adicional**: `Registrar` → `sp_insertar_odontologos` (+ `@Activo`), `Actualizar` → `sp_actualizar_odontologos` (+ `@Activo`), `Desactivar` → `sp_cambiarEstado_odontologos` con `@Activo = 0`. Antes llamaba a SPs inexistentes. |

**Verificación:** el proyecto se compiló con .NET 8 SDK → `0 errores`. Los scripts SP usan solo T-SQL estándar soportado por SQL Server 2016+.

---

## 3. Commits sugeridos (ordenados)

Se recomienda 6 commits atómicos en este orden:

### Commit 1 — Scripts de BD
```
fix(sql): validaciones estrictas en SPs de Pacientes y Citas

- sp_insertar/actualizar_pacientes: obligatoriedad de nombres, apellidos y
  documento; documento y teléfonos solo números; fecha de nacimiento no futura
- sp_insertar_citas: motivo obligatorio, duración 1-600, catálogo de estados,
  fecha obligatoria y no pasada; Observaciones nunca NULL
- sp_actualizar_citas y sp_cambiarEstado_citas con las mismas validaciones
- SYSDATETIME() local en lugar de SYSUTCDATETIME() para coincidir con la app
```

### Commit 2 — Modelos
```
feat(models): validaciones estrictas con DataAnnotations en Paciente y Cita

- Paciente: documento y teléfonos solo números (^[0-9]{6,20}$), nombres y
  apellidos solo letras, sexo M/F, email con formato
- Cita: Motivo requerido (corrige insert NULL en columna NOT NULL),
  PacienteId/OdontologoId Range(1..), DuracionMinutos 1-600, Estado con
  catálogo válido, Observaciones máx. 500
```

### Commit 3 — Repositorios
```
feat(repository): funciones CRUD vía stored procedures en Pacientes y Citas

- PacienteRepository: InsertarPaciente, ActualizarPaciente,
  CambiarEstadoPaciente, ObtenerPorId (usan sp_insertar/actualizar/
  cambiarEstado/obtenerPorId_pacientes)
- CitaRepository: InsertarCita, ActualizarCita, CambiarEstadoCita, ObtenerPorId
- Listados con parámetros tipados (SqlDbType) y mapeo completo de columnas
```

### Commit 4 — Controladores
```
fix(controllers): guardado de Pacientes y Citas vía SP con manejo de errores

- Create/Edit llaman a los SPs; SqlException traducida a ModelState con
  mensajes claros (documento duplicado, horario traslapado, motivo vacío, etc.)
- Pacientes: Delete ahora es baja lógica (sp_cambiarEstado_pacientes) y nueva
  acción Activar; validación de fecha de nacimiento en servidor
- Citas: validación de paciente/odontólogo activos, fecha no pasada, estado
  válido; Delete es baja lógica con estado Cancelada; nueva acción CambiarEstado
- Details/Delete leen por sp_obtenerPorId_*
```

### Commit 5 — Vistas
```
feat(views): validación en cliente y feedback en Pacientes y Citas

- Pacientes: maxlength e inputmode numeric en documento/teléfonos
- Citas: maxlength 500 en motivo/observaciones, max 600 en duración
- Index muestran alerta de éxito con TempData
- Details/Delete de Citas usan NombrePaciente/NombreOdontologo del SP
```

### Commit 6 — Odontólogos
```
fix(repository): nombres correctos de SPs en OdontologoRepository

- Registrar -> sp_insertar_odontologos (+ @Activo)
- Actualizar -> sp_actualizar_odontologos (+ @Activo)
- Desactivar -> sp_cambiarEstado_odontologos con @Activo = 0
```

---

## 4. Comandos Git de referencia

```bash
cd SmileTech-master

# 1. Crear una rama de trabajo (opcional pero recomendado)
git checkout -b fix/pacientes-citas-guardado

# 2. Commit 1: scripts SQL
git add Data/Sp/sp_citas.txt Data/Sp/sp_pacientes.txt
git commit -m "fix(sql): validaciones estrictas en SPs de Pacientes y Citas"

# 3. Commit 2: modelos
git add Models/Paciente.cs Models/Cita.cs
git commit -m "feat(models): validaciones estrictas con DataAnnotations en Paciente y Cita"

# 4. Commit 3: repositorios (sin el de Odontologo)
git add Repository/PacienteRepository.cs Repository/CitaRepository.cs
git commit -m "feat(repository): funciones CRUD via stored procedures en Pacientes y Citas"

# 5. Commit 4: controladores
git add Controllers/PacientesController.cs Controllers/CitasController.cs
git commit -m "fix(controllers): guardado de Pacientes y Citas via SP con manejo de errores"

# 6. Commit 5: vistas
git add Views/Pacientes/*.cshtml Views/Citas/*.cshtml
git commit -m "feat(views): validacion en cliente y feedback en Pacientes y Citas"

# 7. Commit 6: odontologos
git add Repository/OdontologoRepository.cs
git commit -m "fix(repository): nombres correctos de SPs en OdontologoRepository"

# 8. Subir a GitHub
git push -u origin fix/pacientes-citas-guardado
# Luego abrir Pull Request, o si prefieres directo a main:
# git checkout main && git merge fix/pacientes-citas-guardado && git push origin main
```

> Nota: los mensajes están sin acentos voluntariamente en los ejemplos para evitar problemas de codificación en consolas Windows; puedes usarlos con acentos si tu terminal está en UTF-8.

---

## 5. Notas importantes para desplegar

1. **Ejecutar los SPs actualizados** en tu base `smilebd` (SQL Server / localdb). Como los SPs ya existen, usa `CREATE OR ALTER PROCEDURE ...` o haz `DROP PROCEDURE` + el script tal cual antes de cada `CREATE`. Ejemplo:
   ```sql
   DROP PROCEDURE IF EXISTS dbo.sp_insertar_citas;
   GO
   -- ... luego ejecutar el bloque correspondiente de Data/Sp/sp_citas.txt
   ```
2. **No se requieren migraciones EF nuevas**: todos los cambios de esquema-compatible se resuelven en nivel de aplicación y SPs. Las columnas `Motivo`/`Observaciones` siguen NOT NULL y ahora la app nunca les envía NULL.
3. Los pacientes eliminados ya no se borran físicamente: quedan con `Activo = 0` (aparecen como "Inactivo" en el listado y se pueden reactivar con el endpoint `POST /Pacientes/Activar/{id}`).
4. La validación de **solapamiento de horarios del odontólogo** ahora aplica en todos los guardados de citas porque pasa por el SP `sp_insertar_citas` / `sp_actualizar_citas`.
