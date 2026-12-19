using Microsoft.AspNetCore.Mvc;
using SmileTech.Models;
using SmileTech.Repositories;

namespace SmileTech.Controllers
{
    public class MaterialController : Controller
    {
        private readonly MaterialRepository _repo;

        public MaterialController(MaterialRepository repo)
        {
            _repo = repo;
        }

        // ---------- INDEX (paginado) ----------
        public IActionResult Index(int page = 1, int pageSize = 5)
        {
            var (items, total) = _repo.ListarPaginados(page, pageSize);

            ViewBag.Page       = page;
            ViewBag.PageSize   = pageSize;
            ViewBag.Total      = total;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);

            return View(items);
        }

        // ---------- DETAILS ----------
        public IActionResult Details(int id)
        {
            var material = _repo.ObtenerPorId(id);
            if (material == null) return NotFound();
            return View(material);
        }

        // ---------- CREATE ----------
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Material material)
        {
            if (!ModelState.IsValid) return View(material);

            try
            {
                _repo.Agregar(material);
                TempData["Success"] = "Material creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el material: " + ex.Message);
                return View(material);
            }
        }

        // ---------- EDIT ----------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var material = _repo.ObtenerPorId(id);
            if (material == null) return NotFound();
            return View(material);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Material material)
        {
            if (id != material.Id) return BadRequest();
            if (!ModelState.IsValid) return View(material);

            try
            {
                _repo.Editar(material);
                TempData["Success"] = "Material actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar el material: " + ex.Message);
                return View(material);
            }
        }

        // ---------- DELETE ----------
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var material = _repo.ObtenerPorId(id);
            if (material == null) return NotFound();
            return View(material);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Material eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}