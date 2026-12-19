
using Microsoft.AspNetCore.Mvc;
using SmileTech.Models;
using SmileTech.Repository;

namespace SmileTech.Controllers
{
    public class PresupuestoController : Controller
    {
        private readonly PresupuestoRepository _repo;

        private readonly string[] estados =
        {
            "Pendiente",
            "Aprobado",
            "Rechazado",
            "Vencido"
        };

        public PresupuestoController(PresupuestoRepository repo)
        {
            _repo = repo;
        }


        public IActionResult Index(
            string? buscar,
            string? estado,
            int page = 1)
        {
            int pageSize = 5;

            var lista = _repo.ListarPaginados(
                page,
                pageSize,
                buscar,
                estado,
                out int totalRegistros
            );

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Total = totalRegistros;

            ViewBag.TotalPages = (int)Math.Ceiling(
                totalRegistros / (double)pageSize);

            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;

            return View(lista);
        }

        public IActionResult Details(int id)
        {
            var presupuesto = _repo.ObtenerPorId(id);

            if (presupuesto == null)
            {
                TempData["MensajeError"] =
                    "No se encontró el presupuesto.";

                return RedirectToAction(nameof(Index));
            }

            return View(presupuesto);
        }


        public IActionResult Create()
        {
            ViewBag.Estados = estados;

            return View(new Presupuesto
            {
                Fecha = DateTime.Now,
                Estado = "Pendiente"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Presupuesto presupuesto)
        {
            ValidarPresupuesto(presupuesto);

            if (!ModelState.IsValid)
            {
                ViewBag.Estados = estados;
                return View(presupuesto);
            }

            try
            {
                presupuesto.Fecha = presupuesto.Fecha == default
                    ? DateTime.Now
                    : presupuesto.Fecha;

                int id = _repo.Registrar(presupuesto);

                TempData["MensajeExito"] =
                    $"Presupuesto N.° {id} registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("",
                    "No se pudo registrar el presupuesto: " + ex.Message);

                ViewBag.Estados = estados;

                return View(presupuesto);
            }
        }


        public IActionResult Edit(int id)
        {
            var presupuesto = _repo.ObtenerPorId(id);

            if (presupuesto == null)
            {
                TempData["MensajeError"] =
                    "No se encontró el presupuesto.";

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Estados = estados;

            return View(presupuesto);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Presupuesto presupuesto)
        {
            if (id != presupuesto.Id)
            {
                return NotFound();
            }

            ValidarPresupuesto(presupuesto);

            if (!ModelState.IsValid)
            {
                ViewBag.Estados = estados;
                return View(presupuesto);
            }

            try
            {
                bool actualizado = _repo.Actualizar(presupuesto);

                if (!actualizado)
                {
                    TempData["MensajeError"] =
                        "No se encontró el presupuesto para actualizar.";

                    return RedirectToAction(nameof(Index));
                }

                TempData["MensajeExito"] =
                    "Presupuesto actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("",
                    "No se pudo actualizar el presupuesto: " + ex.Message);

                ViewBag.Estados = estados;

                return View(presupuesto);
            }
        }


        public IActionResult Delete(int id)
        {
            var presupuesto = _repo.ObtenerPorId(id);

            if (presupuesto == null)
            {
                TempData["MensajeError"] =
                    "No se encontró el presupuesto.";

                return RedirectToAction(nameof(Index));
            }

            return View(presupuesto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                bool eliminado = _repo.Eliminar(id);

                TempData[eliminado ? "MensajeExito" : "MensajeError"] =
                    eliminado
                        ? "Presupuesto eliminado correctamente."
                        : "No se pudo eliminar el presupuesto.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] =
                    "Ocurrió un error al eliminar: " + ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        private void ValidarPresupuesto(Presupuesto presupuesto)
        {
            if (presupuesto.PacienteId <= 0)
            {
                ModelState.AddModelError(
                    nameof(presupuesto.PacienteId),
                    "Debes ingresar un paciente válido.");
            }

            if (presupuesto.Total < 0 ||
                presupuesto.Total > 99999999.99m)
            {
                ModelState.AddModelError(
                    nameof(presupuesto.Total),
                    "El total debe ser mayor o igual a cero y no exceder el límite permitido.");
            }

            if (string.IsNullOrWhiteSpace(presupuesto.Estado) ||
                !estados.Contains(
                    presupuesto.Estado,
                    StringComparer.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(
                    nameof(presupuesto.Estado),
                    "Selecciona un estado válido.");
            }

            if (presupuesto.Fecha == default)
            {
                ModelState.AddModelError(
                    nameof(presupuesto.Fecha),
                    "La fecha es obligatoria.");
            }

            if (presupuesto.Observaciones == null)
            {
                presupuesto.Observaciones = string.Empty;
            }
        }
    }
}
