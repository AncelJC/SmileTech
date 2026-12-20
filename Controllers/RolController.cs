using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmileTech.Models;
using SmileTech.Repositories;

namespace SmileTech.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RolController : Controller
    {
        private readonly RolRepository _repo;

        public RolController(RolRepository repo)
        {
            _repo = repo;
        }

        // ---------- INDEX ----------
        public IActionResult Index(int page = 1, int pageSize = 5)
        {
            var (items, total) = _repo.ListarPaginados(page, pageSize);

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Total = total;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);

            return View(items);
        }

        // ---------- DETAILS ----------
        public IActionResult Details(int id)
        {
            var rol = _repo.ObtenerPorId(id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        // ---------- CREATE ----------
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Rol { Activo = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Rol rol)
        {
            if (!ModelState.IsValid) return View(rol);

            try
            {
                _repo.Agregar(rol);
                TempData["Success"] = "Rol creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el rol: " + ex.Message);
                return View(rol);
            }
        }

        // ---------- EDIT ----------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var rol = _repo.ObtenerPorId(id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Rol rol)
        {
            if (id != rol.Id) return BadRequest();
            if (!ModelState.IsValid) return View(rol);

            try
            {
                _repo.Editar(rol);
                TempData["Success"] = "Rol actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                return View(rol);
            }
        }

        // ---------- DELETE ----------
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var rol = _repo.ObtenerPorId(id);
            if (rol == null) return NotFound();
            return View(rol);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Rol eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}