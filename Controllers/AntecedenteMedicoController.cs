using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmileTech.Models;
using SmileTech.Repositories;
using SmileTech.Repository;

namespace SmileTech.Controllers
{
    [Authorize(Roles = "Admin,Odontologo,Recepcionista")]
    public class AntecedenteMedicoController : Controller
    {
        private readonly AntecedenteMedicoRepository _repo;
        private readonly PacienteRepository _pacienteRepo;

        public AntecedenteMedicoController(
            AntecedenteMedicoRepository repo,
            PacienteRepository pacienteRepo)
        {
            _repo = repo;
            _pacienteRepo = pacienteRepo;
        }

        // ---------- VER ANTECEDENTE DE UN PACIENTE ----------
        public IActionResult Index(int pacienteId)
        {
            var paciente = _pacienteRepo.ObtenerPorId(pacienteId);
            if (paciente == null) return NotFound();

            ViewBag.Paciente = paciente;
            var antecedente = _repo.ObtenerPorPaciente(pacienteId);
            return View(antecedente);
        }

        // ---------- CREAR / EDITAR (upsert) ----------
        [HttpGet]
        public IActionResult Guardar(int pacienteId)
        {
            var paciente = _pacienteRepo.ObtenerPorId(pacienteId);
            if (paciente == null) return NotFound();

            ViewBag.Paciente = paciente;

            var existente = _repo.ObtenerPorPaciente(pacienteId);
            if (existente != null)
                return View(existente);

            return View(new AntecedenteMedico
            {
                PacienteId = pacienteId,
                FechaActualizacion = DateTime.Now
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guardar(AntecedenteMedico antecedente)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Paciente = _pacienteRepo.ObtenerPorId(antecedente.PacienteId);
                return View(antecedente);
            }

            try
            {
                _repo.GuardarPorPaciente(antecedente);
                TempData["Success"] = "Antecedente médico guardado correctamente.";
                return RedirectToAction(nameof(Index), new { pacienteId = antecedente.PacienteId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                ViewBag.Paciente = _pacienteRepo.ObtenerPorId(antecedente.PacienteId);
                return View(antecedente);
            }
        }

        // ---------- ELIMINAR ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Eliminar(int id, int pacienteId)
        {
            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Antecedente médico eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }
            return RedirectToAction(nameof(Index), new { pacienteId });
        }
    }
}