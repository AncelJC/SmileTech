using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmileTech.Models;
using SmileTech.Repositories;

namespace SmileTech.Controllers
{
    [Authorize(Roles = "Admin,Odontologo")]
    public class DetalleHistoriaController : Controller
    {
        private readonly DetalleHistoriaRepository _repo;
        private readonly HistoriaClinicaRepository _historiaRepo;

        public DetalleHistoriaController(
            DetalleHistoriaRepository repo,
            HistoriaClinicaRepository historiaRepo)
        {
            _repo = repo;
            _historiaRepo = historiaRepo;
        }

        // ---------- INDEX ----------
        public IActionResult Index(int historiaId)
        {
            var historia = _historiaRepo.ObtenerPorId(historiaId);
            if (historia == null) return NotFound();

            ViewBag.Historia = historia;
            var detalles = _repo.ListarPorHistoria(historiaId);
            return View(detalles);
        }

        // ---------- CREATE ----------
        [HttpGet]
        public IActionResult Create(int historiaId)
        {
            var historia = _historiaRepo.ObtenerPorId(historiaId);
            if (historia == null) return NotFound();

            ViewBag.Historia = historia;
            return View(new DetalleHistoria
            {
                HistoriaClinicaId = historiaId
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DetalleHistoria detalle)
        {
            if (string.IsNullOrWhiteSpace(detalle.Procedimiento))
                ModelState.AddModelError("Procedimiento", "El procedimiento es obligatorio.");

            if (!ModelState.IsValid)
            {
                ViewBag.Historia = _historiaRepo.ObtenerPorId(detalle.HistoriaClinicaId);
                return View(detalle);
            }

            try
            {
                _repo.Agregar(detalle);
                TempData["Success"] = "Detalle agregado correctamente.";
                return RedirectToAction(nameof(Index), new { historiaId = detalle.HistoriaClinicaId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al agregar: " + ex.Message);
                ViewBag.Historia = _historiaRepo.ObtenerPorId(detalle.HistoriaClinicaId);
                return View(detalle);
            }
        }

        // ---------- EDIT ----------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var detalle = _repo.ObtenerPorId(id);
            if (detalle == null) return NotFound();

            ViewBag.Historia = _historiaRepo.ObtenerPorId(detalle.HistoriaClinicaId);
            return View(detalle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DetalleHistoria detalle)
        {
            if (id != detalle.Id) return BadRequest();

            if (string.IsNullOrWhiteSpace(detalle.Procedimiento))
                ModelState.AddModelError("Procedimiento", "El procedimiento es obligatorio.");

            if (!ModelState.IsValid)
            {
                ViewBag.Historia = _historiaRepo.ObtenerPorId(detalle.HistoriaClinicaId);
                return View(detalle);
            }

            try
            {
                _repo.Editar(detalle);
                TempData["Success"] = "Detalle actualizado correctamente.";
                return RedirectToAction(nameof(Index), new { historiaId = detalle.HistoriaClinicaId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                ViewBag.Historia = _historiaRepo.ObtenerPorId(detalle.HistoriaClinicaId);
                return View(detalle);
            }
        }

        // ---------- DELETE ----------
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var detalle = _repo.ObtenerPorId(id);
            if (detalle == null) return NotFound();

            ViewBag.Historia = _historiaRepo.ObtenerPorId(detalle.HistoriaClinicaId);
            return View(detalle);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var detalle = _repo.ObtenerPorId(id);
            if (detalle == null) return NotFound();

            var historiaId = detalle.HistoriaClinicaId;

            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Detalle eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }
            return RedirectToAction(nameof(Index), new { historiaId });
        }
    }
}