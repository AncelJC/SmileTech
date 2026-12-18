using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmileTech.Data;
using SmileTech.Models;
using SmileTech.Repository;

namespace SmileTech.Controllers
{
    public class CategoriaTratamientoController : Controller
    {
        private readonly AppDbContext _context;
        private readonly CategoriaTratamientoRepository _categoriaTratamientoRepository;

        public CategoriaTratamientoController(AppDbContext context, CategoriaTratamientoRepository categoriaTratamientoRepository)
        {
            _context = context;
            _categoriaTratamientoRepository = categoriaTratamientoRepository;
        }

        // ======================================== [ Lista ] ========================================

        // GET: Categoria
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 5;
            // Obtener categorias paginadas
            var (categoriaTratamientos, totalRegistros) = await _categoriaTratamientoRepository.ObtenerCategoriaTratamientosPaginadosSP(page, pageSize);
            // Obtener estadísticas
            var estadisticas = await _categoriaTratamientoRepository.ObtenerEstadisticasCategoriaTratamientoSP();
            // Información de paginación
            ViewBag.PaginaActual = page;
            ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
            // Estadísticas del dashboard
            ViewBag.Estadisticas = estadisticas;
            return View(categoriaTratamientos);
        }

        // ======================================== [ Detalle ] ========================================

        // GET: Categoria/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.CategoriaTratamientos == null)
            {
                return NotFound();
            }

            var categoriaTratamiento = await _context.CategoriaTratamientos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (categoriaTratamiento == null)
            {
                return NotFound();
            }

            return View(categoriaTratamiento);
        }

        // ======================================== [ Registrar ] ========================================

        // GET: Categoria/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categoria/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoriaTratamiento categoriaTratamiento)
        {
            if (ModelState.IsValid)
            {
                await _categoriaTratamientoRepository.AgregarCategoriaTratamientoSP(categoriaTratamiento);
                return RedirectToAction(nameof(Index));
            }
            return View(categoriaTratamiento);
        }

        // ======================================== [ Actualizar ] ========================================

        // GET: Categoria/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.CategoriaTratamientos == null)
            {
                return NotFound();
            }

            var categoriaTratamiento = await _context.CategoriaTratamientos.FindAsync(id);
            if (categoriaTratamiento == null)
            {
                return NotFound();
            }
            return View(categoriaTratamiento);
        }

        // POST: Categoria/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Descripcion,Activo")] CategoriaTratamiento categoriaTratamiento)
        {
            if (id != categoriaTratamiento.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoriaTratamiento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductoExists(categoriaTratamiento.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(categoriaTratamiento);
        }

        // ======================================== [ Eliminar ] ========================================

        // GET: Categoria/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.CategoriaTratamientos == null)
            {
                return NotFound();
            }

            var categoriaTratamiento = await _context.CategoriaTratamientos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (categoriaTratamiento == null)
            {
                return NotFound();
            }

            return View(categoriaTratamiento);
        }

        // POST: Categoria/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.CategoriaTratamientos == null)
            {
                return Problem("Entity set 'AppDbContext.Producto'  is null.");
            }
            var categoriaTratamiento = await _context.CategoriaTratamientos.FindAsync(id);
            if (categoriaTratamiento != null)
            {
                _context.CategoriaTratamientos.Remove(categoriaTratamiento);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductoExists(int id)
        {
            return (_context.CategoriaTratamientos?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
