
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmileTech.Models;
using SmileTech.Data;
using SmileTech.Repository;

public class CitasController : Controller
{
    private readonly AppDbContext _context;

    private readonly CitaRepository _repo;

    private static readonly string[] EstadosValidos =
        { "Pendiente", "Confirmada", "EnCurso", "Atendida", "Cancelada", "NoAsistio" };

    public CitasController(AppDbContext context, CitaRepository repo)
    {
        _context = context;
        _repo = repo;
    }

    // GET: CITAS
    public async Task<IActionResult> Index(int page = 1, string buscar = null, string estado = null)
    {
        int pageSize = 5; // Número de elementos por página
        if (page < 1) page = 1;
        var (citas, totalRegistros) = await _repo.ObtenerCitasPaginadosSP(page, pageSize, buscar, estado);
        ViewBag.PaginaActual = page;
        ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
        ViewBag.Buscar = buscar;
        ViewBag.Estado = estado;
        ViewBag.TotalRegistros = totalRegistros;
        return View(citas);
    }

    // GET: CITAS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _repo.ObtenerPorId(id.Value);
        if (cita == null)
        {
            return NotFound();
        }

        return View(cita);
    }

    // GET: CITAS/Create
    public IActionResult Create()
    {
        CargarSelects();
        return View();
    }

    // POST: CITAS/Create
    // Guarda a través del stored procedure sp_insertar_citas,
    // que valida paciente/odontólogo existentes y solapamiento
    // de horarios en la base de datos.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,PacienteId,OdontologoId,FechaHora,DuracionMinutos,Estado,Motivo,Observaciones,Activo")] Cita cita)
    {
        // Se asigna ANTES de validar para que el campo siempre tenga valor.
        cita.FechaCreacion = DateTime.Now;

        Normalizar(cita);

        ValidarReglasDeNegocio(cita, esNueva: true);

        if (ModelState.IsValid)
        {
            try
            {
                await _repo.InsertarCita(cita);
                TempData["Mensaje"] = "Cita registrada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ModelState.AddModelError(string.Empty, TraducirError(ex));
            }
        }
        CargarSelects(cita);
        return View(cita);
    }

    // GET: CITAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _repo.ObtenerPorId(id.Value);
        if (cita == null)
        {
            return NotFound();
        }
        CargarSelects(cita);
        return View(cita);
    }

    // POST: CITAS/Edit/5
    // Guarda a través del stored procedure sp_actualizar_citas,
    // que valida paciente/odontólogo existentes y solapamiento
    // de horarios en la base de datos.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,PacienteId,OdontologoId,FechaHora,DuracionMinutos,Estado,Motivo,Observaciones,Activo")] Cita cita)
    {
        if (id != cita.Id)
        {
            return NotFound();
        }

        // Fecha de modificación se asigna ANTES de validar.
        cita.FechaModificacion = DateTime.Now;

        Normalizar(cita);

        ValidarReglasDeNegocio(cita, esNueva: false);

        if (ModelState.IsValid)
        {
            try
            {
                var actualizado = await _repo.ActualizarCita(cita);
                if (!actualizado)
                {
                    return NotFound();
                }
                TempData["Mensaje"] = "Cita actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ModelState.AddModelError(string.Empty, TraducirError(ex));
            }
        }
        CargarSelects(cita);
        return View(cita);
    }

    // GET: CITAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _repo.ObtenerPorId(id.Value);
        if (cita == null)
        {
            return NotFound();
        }

        return View(cita);
    }

    // POST: CITAS/Delete/5
    // Eliminación LÓGICA (Activo = 0) y marca la cita como
    // Cancelada usando sp_cambiarEstado_citas.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _repo.ObtenerPorId(id.Value);
        if (cita == null)
        {
            return NotFound();
        }

        cita.Activo = false;
        if (cita.Estado == "Pendiente" || cita.Estado == "Confirmada" || cita.Estado == "EnCurso")
        {
            cita.Estado = "Cancelada";
        }

        await _repo.ActualizarCita(cita);
        TempData["Mensaje"] = "Cita cancelada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // POST: CITAS/CambiarEstado/5
    // Cambia el estado de una cita (flujo de atención).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int? id, string estado)
    {
        if (id == null || string.IsNullOrWhiteSpace(estado)
            || !EstadosValidos.Contains(estado))
        {
            return BadRequest();
        }

        await _repo.CambiarEstadoCita(id.Value, estado);
        TempData["Mensaje"] = $"Estado de la cita actualizado a {estado}.";
        return RedirectToAction(nameof(Index));
    }

    // ============================================
    // Validaciones de negocio en servidor
    // ============================================

    // Limpia y normaliza los campos de texto antes de validar.
    private static void Normalizar(Cita cita)
    {
        cita.Motivo = cita.Motivo?.Trim();
        cita.Observaciones = cita.Observaciones?.Trim();
        cita.Estado = string.IsNullOrWhiteSpace(cita.Estado) ? "Pendiente" : cita.Estado.Trim();
        if (cita.DuracionMinutos <= 0)
        {
            cita.DuracionMinutos = 30;
        }
    }

    // Reglas adicionales que no cubren los DataAnnotations.
    private void ValidarReglasDeNegocio(Cita cita, bool esNueva)
    {
        // El paciente seleccionado debe existir y estar activo.
        if (cita.PacienteId > 0 &&
            !_context.Pacientes.Any(p => p.Id == cita.PacienteId && p.Activo))
        {
            ModelState.AddModelError(nameof(cita.PacienteId),
                "El paciente seleccionado no existe o está inactivo.");
        }

        // El odontólogo seleccionado debe existir y estar activo.
        if (cita.OdontologoId > 0 &&
            !_context.Odontologos.Any(o => o.Id == cita.OdontologoId && o.Activo))
        {
            ModelState.AddModelError(nameof(cita.OdontologoId),
                "El odontólogo seleccionado no existe o está inactivo.");
        }

        // La fecha no puede estar vacía ni ser muy lejana.
        if (cita.FechaHora == default)
        {
            ModelState.AddModelError(nameof(cita.FechaHora),
                "La fecha y hora de la cita son obligatorias.");
        }
        else if (cita.FechaHora > DateTime.Today.AddYears(1))
        {
            ModelState.AddModelError(nameof(cita.FechaHora),
                "La cita no puede agendarse con más de un año de anticipación.");
        }
        else if (esNueva && cita.FechaHora < DateTime.Now.AddMinutes(-5))
        {
            ModelState.AddModelError(nameof(cita.FechaHora),
                "No se puede registrar una cita en una fecha u hora pasada.");
        }

        // El estado debe pertenecer al catálogo válido.
        if (!EstadosValidos.Contains(cita.Estado))
        {
            ModelState.AddModelError(nameof(cita.Estado),
                "El estado de la cita no es válido.");
        }
    }

    // Traduce los errores del motor de base de datos a mensajes claros.
    private static string TraducirError(SqlException ex)
    {
        switch (ex.Number)
        {
            case 50001:
                return "El paciente indicado no existe.";
            case 50002:
                return "El odontólogo indicado no existe.";
            case 50003:
                return ex.Message; // Horario traslapado (mensaje del SP)
            case 50004:
                return "El motivo de la cita es obligatorio.";
            case 50005:
                return "El estado de la cita no es válido.";
            case 50006:
                return "No se puede registrar una cita en una fecha u hora pasada.";
            case 547: // Violación de llave foránea
                return "El paciente u odontólogo indicado no existe.";
            default:
                return "Ocurrió un error al guardar los datos. Verifique la información e intente nuevamente.";
        }
    }

    // Combos de pacientes, odontólogos y estados
    private void CargarSelects(Cita cita = null)
    {
        ViewBag.PacienteId = new SelectList(
            _context.Pacientes.Where(p => p.Activo).OrderBy(p => p.Apellidos)
                .Select(p => new { p.Id, NombreCompleto = p.Apellidos + ", " + p.Nombres }),
            "Id", "NombreCompleto", cita?.PacienteId);
        ViewBag.OdontologoId = new SelectList(
            _context.Odontologos.Where(o => o.Activo).OrderBy(o => o.Apellidos)
                .Select(o => new { o.Id, NombreCompleto = o.Apellidos + ", " + o.Nombres }),
            "Id", "NombreCompleto", cita?.OdontologoId);
        ViewBag.Estados = new SelectList(
            new List<string> { "Pendiente", "Confirmada", "EnCurso", "Atendida", "Cancelada", "NoAsistio" },
            cita?.Estado);
    }
}
