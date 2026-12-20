using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmileTech.Models;
using SmileTech.Repositories;
using SmileTech.Repository;

namespace SmileTech.Controllers
{
    [Authorize(Roles = "Admin,Odontologo,Recepcionista")]
    public class PresupuestoDetalleController : Controller
    {
        private readonly PresupuestoDetalleRepository _repo;
        private readonly PresupuestoRepository _presupuestoRepo;

        public PresupuestoDetalleController(
            PresupuestoDetalleRepository repo,
            PresupuestoRepository presupuestoRepo)
        {
            _repo = repo;
            _presupuestoRepo = presupuestoRepo;
        }

        // ---------- LISTAR DETALLES DE UN PRESUPUESTO ----------
        public IActionResult Index(int presupuestoId)
        {
            var presupuesto = _presupuestoRepo.ObtenerPorId(presupuestoId);
            if (presupuesto == null) return NotFound();

            ViewBag.Presupuesto = presupuesto;
            var detalles = _repo.ListarPorPresupuesto(presupuestoId);
            return View(detalles);
        }

        // ---------- CREATE ----------
        [HttpGet]
        public IActionResult Create(int presupuestoId)
        {
            var presupuesto = _presupuestoRepo.ObtenerPorId(presupuestoId);
            if (presupuesto == null) return NotFound();

            ViewBag.Presupuesto = presupuesto;
            CargarTratamientos();

            return View(new PresupuestoDetalle
            {
                PresupuestoId = presupuestoId,
                Cantidad = 1
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PresupuestoDetalle detalle)
        {
            // Si eligió tratamiento y dejó descripción vacía, completar con nombre del tratamiento
            if (string.IsNullOrWhiteSpace(detalle.Descripcion) && detalle.TratamientoId.HasValue)
            {
                var trat = _repo.ListarTratamientosActivos()
                               .FirstOrDefault(t => t.Id == detalle.TratamientoId.Value);
                detalle.Descripcion = trat?.Nombre ?? "Tratamiento";
            }

            if (string.IsNullOrWhiteSpace(detalle.Descripcion))
                ModelState.AddModelError("Descripcion", "Debe indicar una descripción o seleccionar un tratamiento.");

            if (detalle.Cantidad <= 0)
                ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a 0.");

            // Calcular subtotal
            detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;

            if (!ModelState.IsValid)
            {
                var presupuesto = _presupuestoRepo.ObtenerPorId(detalle.PresupuestoId);
                ViewBag.Presupuesto = presupuesto;
                CargarTratamientos();
                return View(detalle);
            }

            try
            {
                _repo.Agregar(detalle);
                TempData["Success"] = "Detalle agregado correctamente.";
                return RedirectToAction(nameof(Index), new { presupuestoId = detalle.PresupuestoId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al agregar el detalle: " + ex.Message);
                var presupuesto = _presupuestoRepo.ObtenerPorId(detalle.PresupuestoId);
                ViewBag.Presupuesto = presupuesto;
                CargarTratamientos();
                return View(detalle);
            }
        }

        // ---------- EDIT ----------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var detalle = _repo.ObtenerPorId(id);
            if (detalle == null) return NotFound();

            var presupuesto = _presupuestoRepo.ObtenerPorId(detalle.PresupuestoId);
            ViewBag.Presupuesto = presupuesto;
            CargarTratamientos(detalle.TratamientoId);

            return View(detalle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, PresupuestoDetalle detalle)
        {
            if (id != detalle.Id) return BadRequest();

            if (string.IsNullOrWhiteSpace(detalle.Descripcion) && detalle.TratamientoId.HasValue)
            {
                var trat = _repo.ListarTratamientosActivos()
                               .FirstOrDefault(t => t.Id == detalle.TratamientoId.Value);
                detalle.Descripcion = trat?.Nombre ?? "Tratamiento";
            }

            if (string.IsNullOrWhiteSpace(detalle.Descripcion))
                ModelState.AddModelError("Descripcion", "Debe indicar una descripción o seleccionar un tratamiento.");

            if (detalle.Cantidad <= 0)
                ModelState.AddModelError("Cantidad", "La cantidad debe ser mayor a 0.");

            detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;

            if (!ModelState.IsValid)
            {
                var presupuesto = _presupuestoRepo.ObtenerPorId(detalle.PresupuestoId);
                ViewBag.Presupuesto = presupuesto;
                CargarTratamientos(detalle.TratamientoId);
                return View(detalle);
            }

            try
            {
                _repo.Editar(detalle);
                TempData["Success"] = "Detalle actualizado correctamente.";
                return RedirectToAction(nameof(Index), new { presupuestoId = detalle.PresupuestoId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar el detalle: " + ex.Message);
                var presupuesto = _presupuestoRepo.ObtenerPorId(detalle.PresupuestoId);
                ViewBag.Presupuesto = presupuesto;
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

            var presupuesto = _presupuestoRepo.ObtenerPorId(detalle.PresupuestoId);
            ViewBag.Presupuesto = presupuesto;

            return View(detalle);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var detalle = _repo.ObtenerPorId(id);
            if (detalle == null) return NotFound();

            var presupuestoId = detalle.PresupuestoId;

            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Detalle eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }
            return RedirectToAction(nameof(Index), new { presupuestoId });
        }
        

        // ---------- HELPERS ----------
        private void CargarTratamientos(int? seleccionado = null)
        {
            var tratamientos = _repo.ListarTratamientosActivos();
            ViewBag.Tratamientos = new SelectList(tratamientos, "Id", "Nombre", seleccionado);
            ViewBag.TratamientosList = tratamientos;
        }
    }
}