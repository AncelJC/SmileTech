
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmileTech.Models;
using SmileTech.Data;
using SmileTech.Repository;

public class PacientesController : Controller
{
    private readonly AppDbContext _context;

    private readonly PacienteRepository _repo;

    public PacientesController(AppDbContext context, PacienteRepository repo)
    {
        _context = context;
        _repo = repo;
    }

    // GET: PACIENTES
    public async Task<IActionResult> Index(int page = 1, string buscar = null)
    {
        int pageSize = 5; // Número de elementos por página
        if (page < 1) page = 1;
        var (pacientes, totalRegistros) = await _repo.ObtenerPacientesPaginadosSP(page, pageSize, buscar);
        ViewBag.PaginaActual = page;
        ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
        ViewBag.Buscar = buscar;
        ViewBag.TotalRegistros = totalRegistros;
        return View(pacientes);
    }

    // GET: PACIENTES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paciente = await _repo.ObtenerPorId(id.Value);
        if (paciente == null)
        {
            return NotFound();
        }

        return View(paciente);
    }

    // GET: PACIENTES/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PACIENTES/Create
    // Guarda a través del stored procedure sp_insertar_pacientes,
    // que valida documentos duplicados en la base de datos.
    // El [Bind] NO incluye navegaciones (AntecedenteMedico, Citas,
    // HistoriasClinicas): se asignan por separado y evita over-posting.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombres,Apellidos,DocumentoIdentidad,FechaNacimiento,Sexo,Direccion,Telefono,Email,Ocupacion,ContactoEmergencia,TelefonoEmergencia,Activo,FechaRegistro")] Paciente paciente)
    {
        // Se asigna ANTES de validar para que el campo siempre tenga valor.
        paciente.FechaRegistro = DateTime.Now;

        Normalizar(paciente);

        ValidarReglasDeNegocio(paciente);

        if (ModelState.IsValid)
        {
            try
            {
                await _repo.InsertarPaciente(paciente);
                TempData["Mensaje"] = "Paciente registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ModelState.AddModelError(string.Empty, TraducirError(ex));
            }
        }
        return View(paciente);
    }

    // GET: PACIENTES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paciente = await _repo.ObtenerPorId(id.Value);
        if (paciente == null)
        {
            return NotFound();
        }
        return View(paciente);
    }

    // POST: PACIENTES/Edit/5
    // Guarda a través del stored procedure sp_actualizar_pacientes,
    // que valida documentos duplicados en la base de datos.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nombres,Apellidos,DocumentoIdentidad,FechaNacimiento,Sexo,Direccion,Telefono,Email,Ocupacion,ContactoEmergencia,TelefonoEmergencia,Activo,FechaRegistro")] Paciente paciente)
    {
        if (id != paciente.Id)
        {
            return NotFound();
        }

        // Si el campo oculto no llega con valor, se asigna ANTES de validar.
        if (paciente.FechaRegistro == default)
        {
            paciente.FechaRegistro = DateTime.Now;
        }

        Normalizar(paciente);

        ValidarReglasDeNegocio(paciente);

        if (ModelState.IsValid)
        {
            try
            {
                var actualizado = await _repo.ActualizarPaciente(paciente);
                if (!actualizado)
                {
                    return NotFound();
                }
                TempData["Mensaje"] = "Paciente actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex)
            {
                ModelState.AddModelError(string.Empty, TraducirError(ex));
            }
        }
        return View(paciente);
    }

    // GET: PACIENTES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var paciente = await _repo.ObtenerPorId(id.Value);
        if (paciente == null)
        {
            return NotFound();
        }

        return View(paciente);
    }

    // POST: PACIENTES/Delete/5
    // Eliminación LÓGICA (cambia Activo a 0) usando
    // sp_cambiarEstado_pacientes. Evita violaciones de llave
    // foránea cuando el paciente tiene citas o historias.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var desactivado = await _repo.CambiarEstadoPaciente(id.Value, activo: false);
        if (!desactivado)
        {
            return NotFound();
        }

        TempData["Mensaje"] = "Paciente desactivado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // POST: PACIENTES/Activar/5
    // Reactiva un paciente desactivado (alta lógica).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activar(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        await _repo.CambiarEstadoPaciente(id.Value, activo: true);
        TempData["Mensaje"] = "Paciente activado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    // ============================================
    // Validaciones de negocio en servidor
    // ============================================

    // Limpia y normaliza los campos de texto antes de validar.
    private static void Normalizar(Paciente paciente)
    {
        paciente.Nombres = paciente.Nombres?.Trim();
        paciente.Apellidos = paciente.Apellidos?.Trim();
        paciente.DocumentoIdentidad = paciente.DocumentoIdentidad?.Trim();
        paciente.Sexo = paciente.Sexo?.Trim();
        paciente.Direccion = paciente.Direccion?.Trim();
        paciente.Telefono = paciente.Telefono?.Trim();
        paciente.Email = paciente.Email?.Trim();
        paciente.Ocupacion = paciente.Ocupacion?.Trim();
        paciente.ContactoEmergencia = paciente.ContactoEmergencia?.Trim();
        paciente.TelefonoEmergencia = paciente.TelefonoEmergencia?.Trim();
    }

    // Reglas adicionales que no cubren los DataAnnotations.
    private void ValidarReglasDeNegocio(Paciente paciente)
    {
        // La fecha de nacimiento no puede ser futura ni anterior a 120 años.
        if (paciente.FechaNacimiento > DateTime.Today)
        {
            ModelState.AddModelError(nameof(paciente.FechaNacimiento),
                "La fecha de nacimiento no puede ser una fecha futura.");
        }
        else if (paciente.FechaNacimiento < DateTime.Today.AddYears(-120))
        {
            ModelState.AddModelError(nameof(paciente.FechaNacimiento),
                "La fecha de nacimiento no puede ser anterior a 120 años.");
        }
    }

    // Traduce los errores del motor de base de datos a mensajes claros.
      private static string TraducirError(SqlException ex)
    {
        switch (ex.Number)
        {
            case 50001: 
            case 50002: 
            case 50003: 
            case 50004: 
            case 50005: 
            case 50006: 
            case 50007: 
            case 50008: 
            case 50009: 
                return ex.Message; // Muestra el mensaje exacto del Stored Procedure
            case 2601:
            case 2627: 
                return "Ya existe un paciente registrado con ese documento de identidad.";
            case 547: 
                return "No se puede completar la operación porque el registro está relacionado con otros datos.";
            default:
                return "Error en base de datos: " + ex.Message; // Muestra el error real si es otro
        }
    }
}
