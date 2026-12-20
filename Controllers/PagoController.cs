using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmileTech.Models;
using SmileTech.Repositories;

namespace SmileTech.Controllers
{
    [Authorize(Roles = "Admin,Odontologo,Recepcionista")]
    public class PagoController : Controller
    {
        private readonly PagoRepository _repo;

        public PagoController(PagoRepository repo)
        {
            _repo = repo;
        }

        // ---------- INDEX ----------
        public IActionResult Index(int page = 1, int pageSize = 10)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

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
            var p = _repo.ObtenerPorId(id);
            if (p == null) return NotFound();
            return View(p);
        }

        // ---------- CREATE ----------
        [HttpGet]
        public IActionResult Create(int? pacienteId = null)
        {
            CargarCombos(pacienteId);
            return View(new Pago
            {
                Fecha = DateTime.Now,
                MetodoPago = "Efectivo",
                Observaciones = string.Empty,
                Estado = "Pendiente",
                PacienteId = pacienteId ?? 0,
                MontoPagado = 0,
                Detalles = new List<DetallePago>()
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(
            Pago pago,
            string[]? detalleConcepto,
            int?[]? detalleTratamientoId,
            int[]? detalleCantidad,
            decimal[]? detallePrecioUnitario)
        {
            pago.Detalles ??= new List<DetallePago>();
            pago.MetodoPago = string.IsNullOrWhiteSpace(pago.MetodoPago) ? "Efectivo" : pago.MetodoPago.Trim();
            pago.Observaciones = pago.Observaciones?.Trim() ?? string.Empty;
            pago.MontoPagado = Math.Max(0m, pago.MontoPagado);

            // Evita que validaciones automáticas sobre navegación o campos calculados bloqueen el POST
            ModelState.Remove(nameof(Pago.Paciente));
            ModelState.Remove(nameof(Pago.CitaId));
            ModelState.Remove(nameof(Pago.Detalles));
            ModelState.Remove(nameof(Pago.Estado));
            ModelState.Remove(nameof(Pago.MetodoPago));
            ModelState.Remove(nameof(Pago.Observaciones));
            ModelState.Remove(nameof(Pago.Total));
            ModelState.Remove(nameof(Pago.Saldo));

            if (pago.PacienteId <= 0)
            {
                ModelState.AddModelError(nameof(Pago.PacienteId), "Debe seleccionar un paciente.");
            }

            if (detalleConcepto == null || detalleConcepto.Length == 0)
            {
                ModelState.AddModelError(string.Empty, "Debe agregar al menos un detalle.");
            }
            else
            {
                var tratamientosActivos = _repo.ListarTratamientosActivos();

                for (int i = 0; i < detalleConcepto.Length; i++)
                {
                    string concepto = detalleConcepto[i]?.Trim() ?? string.Empty;
                    int? tratamientoIdRaw = (detalleTratamientoId != null && i < detalleTratamientoId.Length)
                        ? detalleTratamientoId[i]
                        : null;
                    int? tratamientoId = (tratamientoIdRaw.HasValue && tratamientoIdRaw.Value > 0)
                        ? tratamientoIdRaw.Value
                        : null;

                    int cant = (detalleCantidad != null && i < detalleCantidad.Length)
                        ? detalleCantidad[i]
                        : 0;
                    decimal precio = (detallePrecioUnitario != null && i < detallePrecioUnitario.Length)
                        ? Math.Max(0m, detallePrecioUnitario[i])
                        : 0m;

                    if (string.IsNullOrEmpty(concepto) && tratamientoId.HasValue)
                    {
                        var trat = tratamientosActivos.FirstOrDefault(t => t.Id == tratamientoId.Value);
                        concepto = trat?.Nombre ?? "Tratamiento";
                    }

                    if (string.IsNullOrEmpty(concepto))
                        ModelState.AddModelError(string.Empty, $"El detalle #{i + 1} debe tener concepto o tratamiento.");

                    if (cant <= 0)
                        ModelState.AddModelError(string.Empty, $"La cantidad del detalle #{i + 1} debe ser mayor a 0.");

                    pago.Detalles.Add(new DetallePago
                    {
                        Concepto = concepto,
                        TratamientoId = tratamientoId,
                        Cantidad = cant,
                        PrecioUnitario = precio,
                        Subtotal = decimal.Round(cant * precio, 2, MidpointRounding.AwayFromZero)
                    });
                }

                pago.Total = pago.Detalles.Sum(d => d.Subtotal);
                pago.Saldo = Math.Max(0m, pago.Total - pago.MontoPagado);

                if (pago.Total > 0 && pago.MontoPagado >= pago.Total)
                    pago.Estado = "Pagado";
                else if (pago.MontoPagado > 0)
                    pago.Estado = "Parcial";
                else
                    pago.Estado = "Pendiente";
            }

            if (!ModelState.IsValid)
            {
                CargarCombos(pago.PacienteId);
                return View(pago);
            }

            try
            {
                _repo.Agregar(pago);
                TempData["Success"] = "Pago registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al registrar el pago: " + ex.Message);
                CargarCombos(pago.PacienteId);
                return View(pago);
            }
        }

        // ---------- EDIT (solo cabecera) ----------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var p = _repo.ObtenerPorId(id);
            if (p == null) return NotFound();
            CargarCombos(p.PacienteId);
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Pago pago)
        {
            if (id != pago.Id) return BadRequest();

            pago.MetodoPago = string.IsNullOrWhiteSpace(pago.MetodoPago) ? "Efectivo" : pago.MetodoPago.Trim();
            pago.Observaciones = pago.Observaciones?.Trim() ?? string.Empty;
            pago.MontoPagado = Math.Max(0m, pago.MontoPagado);
            pago.Saldo = Math.Max(0m, pago.Total - pago.MontoPagado);

            if (pago.Total > 0 && pago.MontoPagado >= pago.Total)
                pago.Estado = "Pagado";
            else if (pago.MontoPagado > 0)
                pago.Estado = "Parcial";
            else
                pago.Estado = "Pendiente";

            ModelState.Remove(nameof(Pago.Estado));
            ModelState.Remove(nameof(Pago.MetodoPago));
            ModelState.Remove(nameof(Pago.Observaciones));
            ModelState.Remove(nameof(Pago.Saldo));

            if (!ModelState.IsValid)
            {
                CargarCombos(pago.PacienteId);
                return View(pago);
            }

            try
            {
                _repo.Editar(pago);
                TempData["Success"] = "Pago actualizado correctamente.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error al actualizar: " + ex.Message);
                CargarCombos(pago.PacienteId);
                return View(pago);
            }
        }

        // ---------- CAMBIAR ESTADO ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarEstado(int id, string estado)
        {
            try
            {
                _repo.CambiarEstado(id, estado);
                TempData["Success"] = $"Estado cambiado a {estado}.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo cambiar el estado: " + ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // ---------- DELETE ----------
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var p = _repo.ObtenerPorId(id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Pago eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        // ---------- HELPERS ----------
        private void CargarCombos(int? pacienteId = null)
        {
            ViewBag.Pacientes = new SelectList(_repo.ListarPacientesCombo(), "Id", "Nombres", pacienteId);
            ViewBag.Tratamientos = _repo.ListarTratamientosActivos();
        }
    }
}