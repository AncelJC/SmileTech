using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmileTech.Models;
using SmileTech.Repositories;

namespace SmileTech.Controllers
{
    [Authorize(Roles = "Admin,Odontologo")]
    public class HistoriaClinicaController : Controller
    {
        private readonly HistoriaClinicaRepository _repo;

        public HistoriaClinicaController(HistoriaClinicaRepository repo)
        {
            _repo = repo;
        }

        // ---------- INDEX ----------
        public IActionResult Index(int page = 1, int pageSize = 10, int? pacienteId = null)
        {
            var (items, total) = _repo.ListarPaginados(page, pageSize, pacienteId);

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Total = total;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.PacienteId = pacienteId;

            return View(items);   // 👈 AHORA SÍ
        }

        // ---------- DETAILS ----------
        public IActionResult Details(int id)
        {
            var h = _repo.ObtenerPorId(id);
            if (h == null) return NotFound();
            return View(h);
        }

        // ---------- CREATE ----------
        [HttpGet]
        public IActionResult Create(int? pacienteId = null)
        {
            CargarCombos(pacienteId);
            return View(new HistoriaClinica
            {
                Fecha = DateTime.Now,
                PacienteId = pacienteId ?? 0
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(HistoriaClinica historia)
        {
            if (!ModelState.IsValid)
            {
                CargarCombos(historia.PacienteId);
                return View(historia);
            }

            try
            {
                _repo.Agregar(historia);
                TempData["Success"] = "Historia clínica creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear la historia: " + ex.Message);
                CargarCombos(historia.PacienteId);
                return View(historia);
            }
        }

        // ---------- EDIT ----------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var h = _repo.ObtenerPorId(id);
            if (h == null) return NotFound();
            CargarCombos(h.PacienteId);
            return View(h);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, HistoriaClinica historia)
        {
            if (id != historia.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                CargarCombos(historia.PacienteId);
                return View(historia);
            }

            try
            {
                _repo.Editar(historia);
                TempData["Success"] = "Historia clínica actualizada correctamente.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                CargarCombos(historia.PacienteId);
                return View(historia);
            }
        }

        // ---------- DELETE ----------
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var h = _repo.ObtenerPorId(id);
            if (h == null) return NotFound();
            return View(h);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Historia clínica eliminada correctamente.";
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
            ViewBag.Odontologos = new SelectList(_repo.ListarOdontologosCombo(), "Id", "Nombres");
        }
    }
}