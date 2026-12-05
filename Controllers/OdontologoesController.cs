
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmileTech.Data;
using SmileTech.Models;
using SmileTech.Repository;

public class OdontologoesController : Controller
{
    private readonly AppDbContext _context;
    private readonly OdontologoRepository _repo;

    public OdontologoesController(
        AppDbContext context,
        OdontologoRepository repo)
    {
        _context = context;
        _repo = repo;
    }

    // ============================================
    // INDEX - LISTAR ODONTOLOGOS
    // ============================================

    public async Task<IActionResult> Index(int page = 1)
    {
        int pageSize = 5;

        var (odontologo, totalRegistros) =
            await _repo.ObtenerOdontologoPaginadosSP(page, pageSize);

        ViewBag.PaginaActual = page;

        ViewBag.TotalPaginas =
            (int)Math.Ceiling((double)totalRegistros / pageSize);

        return View(odontologo);
    }

    // ============================================
    // DETAILS - DETALLES DEL ODONTOLOGO
    // ============================================

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var odontologo = await _repo.ObtenerPorId(id.Value);

        if (odontologo == null)
            return NotFound();

        // Cargar nombre de especialidad
        var especialidad = await _context.Especialidades
            .FirstOrDefaultAsync(e => e.Id == odontologo.EspecialidadId);

        odontologo.Especialidad = especialidad;

        return View(odontologo);
    }

    // ============================================
    // CREATE - MOSTRAR FORMULARIO
    // ============================================

    public async Task<IActionResult> Create()
    {
        await CargarEspecialidades();

        return View();
    }

    // ============================================
    // CREATE - REGISTRAR ODONTOLOGO
    // ============================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nombres,Apellidos,DocumentoIdentidad,NumeroColegiatura,Telefono,Email,EspecialidadId,Activo")]
        Odontologo odontologo)
    {
        // Se asigna ANTES de validar para que el campo siempre tenga valor.
        odontologo.FechaRegistro = DateTime.Now;

        if (ModelState.IsValid)
        {
            try
            {
                await _repo.Registrar(odontologo);

                TempData["Mensaje"] =
                    "Odontólogo registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                ModelState.AddModelError(
                    "",
                    "El documento de identidad o número de colegiatura ya está registrado."
                );
            }
            catch (SqlException ex)
            {
                // Muestra los errores reales del Stored Procedure (50001-50009)
                ModelState.AddModelError("", TraducirError(ex));
            }
        }

        await CargarEspecialidades();

        return View(odontologo);
    }

    // ============================================
    // EDIT - MOSTRAR FORMULARIO
    // ============================================

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var odontologo = await _repo.ObtenerPorId(id.Value);

        if (odontologo == null)
            return NotFound();

        await CargarEspecialidades();

        return View(odontologo);
    }

    // ============================================
    // EDIT - ACTUALIZAR ODONTOLOGO
    // ============================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Nombres,Apellidos,DocumentoIdentidad,NumeroColegiatura,Telefono,Email,EspecialidadId,Activo")]
        Odontologo odontologo)
    {
        if (id != odontologo.Id)
            return NotFound();

        // Fecha de registro se conserva; si no llega, se asigna ANTES de validar.
        if (odontologo.FechaRegistro == default)
        {
            odontologo.FechaRegistro = DateTime.Now;
        }

        if (ModelState.IsValid)
        {
            try
            {
                bool actualizado = await _repo.Actualizar(odontologo);

                if (!actualizado)
                    return NotFound();

                TempData["Mensaje"] =
                    "Odontólogo actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (SqlException ex) when (
                ex.Number == 2601 || ex.Number == 2627)
            {
                ModelState.AddModelError(
                    "",
                    "El documento de identidad o número de colegiatura ya pertenece a otro odontólogo."
                );
            }
            catch (SqlException ex)
            {
                // Muestra los errores reales del Stored Procedure (50001-50009)
                ModelState.AddModelError("", TraducirError(ex));
            }
        }

        await CargarEspecialidades();

        return View(odontologo);
    }

    // ============================================
    // DELETE - CONFIRMAR DESACTIVACION
    // ============================================

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var odontologo = await _repo.ObtenerPorId(id.Value);

        if (odontologo == null)
            return NotFound();

        var especialidad = await _context.Especialidades
            .FirstOrDefaultAsync(e => e.Id == odontologo.EspecialidadId);

        odontologo.Especialidad = especialidad;

        return View(odontologo);
    }

    // ============================================
    // DELETE - DESACTIVAR ODONTOLOGO
    // ============================================

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var desactivado = await _repo.Desactivar(id);

        if (!desactivado)
            return NotFound();

        TempData["Mensaje"] =
            "Odontólogo desactivado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // ============================================
    // CARGAR ESPECIALIDADES PARA LOS COMBOBOX
    // ============================================

    private async Task CargarEspecialidades()
    {
        var especialidades = await _context.Especialidades
            .Where(e => e.Activo)
            .OrderBy(e => e.Nombre)
            .ToListAsync();

        ViewBag.EspecialidadId = new SelectList(
            especialidades,
            "Id",
            "Nombre"
        );
    }

    // Traduce los errores del motor de base de datos a mensajes claros.
    private static string TraducirError(SqlException ex)
    {
        if (ex.Number >= 50001 && ex.Number <= 50009)
        {
            return ex.Message; // Mensaje exacto del Stored Procedure
        }
        if (ex.Number == 547)
        {
            return "La especialidad indicada no existe o el registro está relacionado con otros datos.";
        }
        return "Error al guardar el odontólogo: " + ex.Message;
    }
}
