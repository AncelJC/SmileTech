using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmileTech.Data;
using SmileTech.Models;
using SmileTech.Repository;

namespace SmileTech.Controllers
{
    public class TratamientoController : Controller
    {
        private readonly AppDbContext _context;
        private readonly TratamientoRepository _tratamientoRepository;
        private readonly CategoriaTratamientoRepository _categoriaTratamientoRepository;

        public TratamientoController(AppDbContext context, TratamientoRepository tratamientoRepository, CategoriaTratamientoRepository categoriaTratamientoRepository)
        {
            _context = context;
            _tratamientoRepository = tratamientoRepository;
            _categoriaTratamientoRepository = categoriaTratamientoRepository;
        }

        // ======================================== [ Lista ] ========================================
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 5;
            // Obtener tratamientos paginados
            var (tratamientos, totalRegistros) = await _tratamientoRepository.ObtenerTratamientosPaginadosSP(page, pageSize);
            // Obtener estadísticas de tratamientos
            var estadisticas = await _tratamientoRepository.ObtenerEstadisticasTratamientoSP();
            // Datos de paginación
            ViewBag.PaginaActual = page;
            ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
            // Enviar estadísticas a la vista
            ViewBag.Estadisticas = estadisticas;
            return View(tratamientos);
        }

        // ======================================== [ Detalle ] ========================================

        // GET: Categoria/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var tratamiento = await _tratamientoRepository.ObtenerPorIdTratamientoSP(id);

            if (tratamiento == null)
            {
                return NotFound();
            }

            return View(tratamiento);
        }

        // ======================================== [ Registrar ] ========================================
        public async Task<IActionResult> Create()
        {
            var categorias = await _categoriaTratamientoRepository.ListarCategoriaTratamientoSP();

            ViewBag.CategoriaTratamientoId = new SelectList(categorias, "Id", "Nombre");
            return View();
        }

        // POST: Categoria/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tratamiento tratamiento)
        {

            if (ModelState.IsValid)
            {
                await _tratamientoRepository.AgregarTratamientoSP(tratamiento);
                return RedirectToAction(nameof(Index));
            }

            var categorias = await _categoriaTratamientoRepository.ListarCategoriaTratamientoSP();

            ViewBag.CategoriaTratamientoId = new SelectList(categorias, "Id", "Nombre");

            return View(tratamiento);
        }

        // ======================================== [ Actualizar ] ========================================
        // GET: Categoria/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Tratamientos == null)
            {
                return NotFound();
            }

            var tratamiento = await _tratamientoRepository.ObtenerPorIdTratamientoSP(id.Value);

            if (tratamiento == null)
            {
                return NotFound();
            }

            // Obtener las categorias registradas
            var categorias = await _categoriaTratamientoRepository.ListarCategoriaTratamientoSP();

            // Mostrar las categorias y seleccionar la que pertenece al tratamiento
            ViewBag.CategoriaTratamientoId = new SelectList(categorias, "Id", "Nombre", tratamiento.CategoriaTratamientoId);

            return View(tratamiento);
        }

        // POST: Categoria/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,CategoriaTratamientoId,Precio,DuracionMinutos,Activo")] Tratamiento tratamiento)
        {
            if (id != tratamiento.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _tratamientoRepository.EditarTratamientoSP(tratamiento);
                return RedirectToAction(nameof(Index));
            }

            // Si existen errores, volver a cargar las categorias
            var categorias = await _categoriaTratamientoRepository.ListarCategoriaTratamientoSP();

            ViewBag.CategoriaTratamientoId = new SelectList(categorias, "Id", "Nombre", tratamiento.CategoriaTratamientoId);

            return View(tratamiento);
        }

        // ======================================== [ Eliminar ] ========================================
        // GET: Categoria/Delete/5
        public async Task<IActionResult> Delete(int id)
        {

            var tratamiento = await _tratamientoRepository.ObtenerPorIdTratamientoSP(id);

            if (tratamiento == null)
            {
                return NotFound();
            }

            return View(tratamiento);
        }

        // POST: Categoria/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Tratamientos == null)
            {
                return Problem("Entity set 'AppDbContext.Producto'  is null.");
            }
            var tratamiento = await _context.Tratamientos.FindAsync(id);
            if (tratamiento != null)
            {
                _context.Tratamientos.Remove(tratamiento);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductoExists(int id)
        {
            return (_context.Tratamientos?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
