using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmileTech.Models;
using SmileTech.Repositories;

namespace SmileTech.Controllers
{
    [Authorize(Roles = "Admin,Odontologo")]
    public class OdontogramaController : Controller
    {
        private readonly OdontogramaRepository _repo;

        public OdontogramaController(OdontogramaRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index(int page = 1, int pageSize = 5)
        {
            var (items, total) = _repo.ListarPaginados(page, pageSize);

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Total = total;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);

            return View(items);
        }

        public IActionResult Details(int id)
        {
            var o = _repo.ObtenerPorId(id);
            if (o == null) return NotFound();
            return View(o);
        }

        [HttpGet]
        public IActionResult Create(int? pacienteId = null)
        {
            CargarPacientes(pacienteId);
            return View(new Odontograma
            {
                Fecha = DateTime.Now,
                PacienteId = pacienteId ?? 0
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Odontograma odontograma)
        {
            if (!ModelState.IsValid)
            {
                CargarPacientes(odontograma.PacienteId);
                return View(odontograma);
            }

            try
            {
                var nuevoId = _repo.Agregar(odontograma);
                TempData["Success"] = "Odontograma creado correctamente.";
                return RedirectToAction(nameof(Details), new { id = nuevoId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el odontograma: " + ex.Message);
                CargarPacientes(odontograma.PacienteId);
                return View(odontograma);
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var o = _repo.ObtenerPorId(id);
            if (o == null) return NotFound();
            CargarPacientes(o.PacienteId);
            return View(o);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Odontograma odontograma)
        {
            if (id != odontograma.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                CargarPacientes(odontograma.PacienteId);
                return View(odontograma);
            }

            try
            {
                _repo.Editar(odontograma);
                TempData["Success"] = "Odontograma actualizado correctamente.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                CargarPacientes(odontograma.PacienteId);
                return View(odontograma);
            }
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var o = _repo.ObtenerPorId(id);
            if (o == null) return NotFound();
            return View(o);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Odontograma eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        private void CargarPacientes(int? pacienteId = null)
        {
            ViewBag.Pacientes = new SelectList(_repo.ListarPacientesCombo(), "Id", "Nombres", pacienteId);
        }
    }
}