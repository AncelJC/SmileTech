using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmileTech.Models;
using SmileTech.Repositories;

namespace SmileTech.Controllers
{
    [Authorize(Roles = "Admin,Odontologo,Recepcionista")]
    public class DetallePagoController : Controller
    {
        private readonly DetallePagoRepository _repo;
        private readonly PagoRepository _pagoRepo;

        public DetallePagoController(
            DetallePagoRepository repo,
            PagoRepository pagoRepo)
        {
            _repo = repo;
            _pagoRepo = pagoRepo;
        }

        // ---------- INDEX ----------
        public IActionResult Index(int? pagoId)
        {
            if (!pagoId.HasValue)
                return RedirectToAction("Index", "Pago");

            var pago = _pagoRepo.ObtenerPorId(pagoId.Value);
            if (pago == null) return NotFound();

            ViewBag.Pago = pago;
            var detalles = _repo.ListarPorPago(pagoId.Value);
            return View(detalles);
        }


        // ---------- CREATE ----------
        [HttpGet]
        public IActionResult Create(int pagoId)
        {
            var pago = _pagoRepo.ObtenerPorId(pagoId);
            if (pago == null) return NotFound();

            ViewBag.Pago = pago;
            CargarTratamientos();

            return View(new DetallePago
            {
                PagoId = pagoId,
                Cantidad = 1
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DetallePago detalle)
        {
            if (string.IsNullOrWhiteSpace(detalle.Concepto) && detalle.TratamientoId.HasValue)
            {
                var trat = _repo.ListarTratamientosActivos()
                               .FirstOrDefault(t => t.Id == detalle.TratamientoId.Value);
                detalle.Concepto = trat?.Nombre ?? "Tratamiento";
            }

            if (string.IsNullOrWhiteSpace(detalle.Concepto))
                ModelState.AddModelError("Concepto", "Debe indicar un concepto o seleccionar un tratamiento.");

            if (detalle.Cantidad <= 0)
                ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a 0.");

            detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;

            if (!ModelState.IsValid)
            {
                ViewBag.Pago = _pagoRepo.ObtenerPorId(detalle.PagoId);
                CargarTratamientos(detalle.TratamientoId);
                return View(detalle);
            }

            try
            {
                _repo.Agregar(detalle);
                TempData["Success"] = "Detalle agregado correctamente.";
                return RedirectToAction(nameof(Index), new { pagoId = detalle.PagoId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al agregar: " + ex.Message);
                ViewBag.Pago = _pagoRepo.ObtenerPorId(detalle.PagoId);
                CargarTratamientos(detalle.TratamientoId);
                return View(detalle);
            }
        }

        // ---------- EDIT ----------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var detalle = _repo.ObtenerPorId(id);
            if (detalle == null) return NotFound();

            ViewBag.Pago = _pagoRepo.ObtenerPorId(detalle.PagoId);
            CargarTratamientos(detalle.TratamientoId);

            return View(detalle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DetallePago detalle)
        {
            if (id != detalle.Id) return BadRequest();

            if (string.IsNullOrWhiteSpace(detalle.Concepto) && detalle.TratamientoId.HasValue)
            {
                var trat = _repo.ListarTratamientosActivos()
                               .FirstOrDefault(t => t.Id == detalle.TratamientoId.Value);
                detalle.Concepto = trat?.Nombre ?? "Tratamiento";
            }

            if (string.IsNullOrWhiteSpace(detalle.Concepto))
                ModelState.AddModelError("Concepto", "Debe indicar un concepto o seleccionar un tratamiento.");

            if (detalle.Cantidad <= 0)
                ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a 0.");

            detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;

            if (!ModelState.IsValid)
            {
                ViewBag.Pago = _pagoRepo.ObtenerPorId(detalle.PagoId);
                CargarTratamientos(detalle.TratamientoId);
                return View(detalle);
            }

            try
            {
                _repo.Editar(detalle);
                TempData["Success"] = "Detalle actualizado correctamente.";
                return RedirectToAction(nameof(Index), new { pagoId = detalle.PagoId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                ViewBag.Pago = _pagoRepo.ObtenerPorId(detalle.PagoId);
                CargarTratamientos(detalle.TratamientoId);
                return View(detalle);
            }
        }

        // ---------- DELETE ----------
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var detalle = _repo.ObtenerPorId(id);
            if (detalle == null) return NotFound();

            ViewBag.Pago = _pagoRepo.ObtenerPorId(detalle.PagoId);
            return View(detalle);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var detalle = _repo.ObtenerPorId(id);
            if (detalle == null) return NotFound();

            var pagoId = detalle.PagoId;

            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Detalle eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }
            return RedirectToAction(nameof(Index), new { pagoId });
        }

        // ---------- HELPERS ----------
        private void CargarTratamientos(int? seleccionado = null)
        {
            var tratamientos = _repo.ListarTratamientosActivos();
            ViewBag.Tratamientos = tratamientos;
            ViewBag.TratamientoId = new SelectList(tratamientos, "Id", "Nombre", seleccionado);
        }
    }
}