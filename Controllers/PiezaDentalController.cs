using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmileTech.Models;
using SmileTech.Repositories;

namespace SmileTech.Controllers
{
    [Authorize(Roles = "Admin,Odontologo")]
    public class PiezaDentalController : Controller
    {
        private readonly PiezaDentalRepository _repo;
        private readonly OdontogramaRepository _odontogramaRepo;

        public PiezaDentalController(
            PiezaDentalRepository repo,
            OdontogramaRepository odontogramaRepo)
        {
            _repo = repo;
            _odontogramaRepo = odontogramaRepo;
        }

        public IActionResult Index(int? odontogramaId)
        {
            if (!odontogramaId.HasValue)
                return RedirectToAction("Index", "Odontograma");

            var odontograma = _odontogramaRepo.ObtenerPorId(odontogramaId.Value);
            if (odontograma == null) return NotFound();

            ViewBag.Odontograma = odontograma;
            var piezas = _repo.ListarPorOdontograma(odontogramaId.Value);
            return View(piezas);
        }

        [HttpGet]
        public IActionResult Create(int odontogramaId)
        {
            var odontograma = _odontogramaRepo.ObtenerPorId(odontogramaId);
            if (odontograma == null) return NotFound();

            ViewBag.Odontograma = odontograma;
            return View(new PiezaDental
            {
                OdontogramaId = odontogramaId,
                Estado = "Sano"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PiezaDental pieza)
        {
            if (string.IsNullOrWhiteSpace(pieza.NumeroPieza))
                ModelState.AddModelError("NumeroPieza", "El número de pieza es obligatorio.");

            if (string.IsNullOrWhiteSpace(pieza.Estado))
                ModelState.AddModelError("Estado", "El estado es obligatorio.");

            if (!ModelState.IsValid)
            {
                ViewBag.Odontograma = _odontogramaRepo.ObtenerPorId(pieza.OdontogramaId);
                return View(pieza);
            }

            try
            {
                _repo.Agregar(pieza);
                TempData["Success"] = "Pieza dental agregada correctamente.";
                return RedirectToAction(nameof(Index), new { odontogramaId = pieza.OdontogramaId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al agregar: " + ex.Message);
                ViewBag.Odontograma = _odontogramaRepo.ObtenerPorId(pieza.OdontogramaId);
                return View(pieza);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var pieza = _repo.ObtenerPorId(id);
            if (pieza == null) return NotFound();

            ViewBag.Odontograma = _odontogramaRepo.ObtenerPorId(pieza.OdontogramaId);
            return View(pieza);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, PiezaDental pieza)
        {
            if (id != pieza.Id) return BadRequest();

            if (string.IsNullOrWhiteSpace(pieza.NumeroPieza))
                ModelState.AddModelError("NumeroPieza", "El número de pieza es obligatorio.");

            if (string.IsNullOrWhiteSpace(pieza.Estado))
                ModelState.AddModelError("Estado", "El estado es obligatorio.");

            if (!ModelState.IsValid)
            {
                ViewBag.Odontograma = _odontogramaRepo.ObtenerPorId(pieza.OdontogramaId);
                return View(pieza);
            }

            try
            {
                _repo.Editar(pieza);
                TempData["Success"] = "Pieza dental actualizada correctamente.";
                return RedirectToAction(nameof(Index), new { odontogramaId = pieza.OdontogramaId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                ViewBag.Odontograma = _odontogramaRepo.ObtenerPorId(pieza.OdontogramaId);
                return View(pieza);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var pieza = _repo.ObtenerPorId(id);
            if (pieza == null) return NotFound();

            ViewBag.Odontograma = _odontogramaRepo.ObtenerPorId(pieza.OdontogramaId);
            return View(pieza);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var pieza = _repo.ObtenerPorId(id);
            if (pieza == null) return NotFound();

            var odontogramaId = pieza.OdontogramaId;

            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Pieza dental eliminada correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }
            return RedirectToAction(nameof(Index), new { odontogramaId });
        }
    }
}