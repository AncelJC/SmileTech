using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmileTech.Models;
using SmileTech.Repositories;

namespace SmileTech.Controllers
{
    public class MovimientoInventarioController : Controller
    {
        private readonly MovimientoInventarioRepository _repo;
        private readonly MaterialRepository _materialRepo;

        public MovimientoInventarioController(
            MovimientoInventarioRepository repo,
            MaterialRepository materialRepo)
        {
            _repo = repo;
            _materialRepo = materialRepo;
        }

        // ---------- INDEX ----------
        public IActionResult Index(int page = 1, int pageSize = 10, int? materialId = null)
        {
            var (items, total) = _repo.ListarPaginados(page, pageSize, materialId);

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Total = total;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.MaterialId = materialId;

            // Combo de materiales para el filtro
            ViewBag.Materiales = new SelectList(_repo.ListarMaterialesActivos(), "Id", "Nombre", materialId);

            return View(items);
        }

        // ---------- DETAILS ----------
        public IActionResult Details(int id)
        {
            var mov = _repo.ObtenerPorId(id);
            if (mov == null) return NotFound();
            return View(mov);
        }

        // ---------- CREATE ----------
        [HttpGet]
        public IActionResult Create(int? materialId = null)
        {
            CargarCombos(materialId);

            return View(new MovimientoInventario
            {
                MaterialId = materialId ?? 0,
                Fecha = DateTime.Now,
                UsuarioResponsable = User.Identity?.Name ?? ""
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MovimientoInventario movimiento)
        {
            if (!ModelState.IsValid)
            {
                CargarCombos(movimiento.MaterialId);
                return View(movimiento);
            }

            try
            {
                _repo.Agregar(movimiento);
                TempData["Success"] = "Movimiento registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al registrar el movimiento: " + ex.Message);
                CargarCombos(movimiento.MaterialId);
                return View(movimiento);
            }
        }

        // ---------- DELETE ----------
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var mov = _repo.ObtenerPorId(id);
            if (mov == null) return NotFound();
            return View(mov);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Movimiento eliminado y stock revertido.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        // ---------- HELPER ----------
        private void CargarCombos(int? materialId = null)
        {
            ViewBag.Materiales = new SelectList(
                _repo.ListarMaterialesActivos(), "Id", "Nombre", materialId);
            ViewBag.Tipos = new List<SelectListItem>
            {
                new() { Value = "ENTRADA", Text = "Entrada" },
                new() { Value = "SALIDA",  Text = "Salida" }
            };
        }
    }
}