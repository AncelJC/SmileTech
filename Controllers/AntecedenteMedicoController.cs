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

            public async Task<IActionResult> Index(int? pacienteId)
            {
                if (!pacienteId.HasValue)
                    return RedirectToAction("Index", "Paciente");

                var paciente = await _pacienteRepo.ObtenerPorId(pacienteId.Value);
                if (paciente == null) return NotFound();

                ViewBag.Paciente = paciente;
                var antecedente = _repo.ObtenerPorPaciente(pacienteId.Value);
                return View(antecedente);
            }

            [HttpGet]
            public async Task<IActionResult> Guardar(int pacienteId)
            {
                var paciente = await _pacienteRepo.ObtenerPorId(pacienteId);
                if (paciente == null) return NotFound();

                ViewBag.Paciente = paciente;

                var existente = _repo.ObtenerPorPaciente(pacienteId);
                if (existente != null)
                    return View(existente);

                return View(new AntecedenteMedico
                {
                    PacienteId = pacienteId,   // ← esto debe estar
                    FechaActualizacion = DateTime.Now
                });
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Guardar(AntecedenteMedico antecedente)
            {
                System.Diagnostics.Debug.WriteLine("=== POST Guardar ===");
                System.Diagnostics.Debug.WriteLine($"Id: {antecedente.Id}");
                System.Diagnostics.Debug.WriteLine($"PacienteId: {antecedente.PacienteId}");
                System.Diagnostics.Debug.WriteLine($"Alergias: {antecedente.Alergias}");
                System.Diagnostics.Debug.WriteLine($"Diabetes: {antecedente.Diabetes}");
                System.Diagnostics.Debug.WriteLine($"Hipertension: {antecedente.Hipertension}");
                System.Diagnostics.Debug.WriteLine($"ProblemasCardiacos: {antecedente.ProblemasCardiacos}");
                System.Diagnostics.Debug.WriteLine($"Embarazo: {antecedente.Embarazo}");
                System.Diagnostics.Debug.WriteLine($"Hemorragias: {antecedente.Hemorragias}");
                System.Diagnostics.Debug.WriteLine($"Fuma: {antecedente.Fuma}");
                System.Diagnostics.Debug.WriteLine($"ConsumeAlcohol: {antecedente.ConsumeAlcohol}");
                System.Diagnostics.Debug.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

                if (!ModelState.IsValid)
                {
                    foreach (var kvp in ModelState)
                    {
                        foreach (var error in kvp.Value.Errors)
                        {
                            System.Diagnostics.Debug.WriteLine($"Error en {kvp.Key}: {error.ErrorMessage}");
                        }
                    }

                    ViewBag.Paciente = await _pacienteRepo.ObtenerPorId(antecedente.PacienteId);
                    return View(antecedente);
                }

                try
                {
                    System.Diagnostics.Debug.WriteLine("Llamando a GuardarPorPaciente...");
                    var id = _repo.GuardarPorPaciente(antecedente);
                    System.Diagnostics.Debug.WriteLine($"Guardado con Id: {id}");
                    TempData["Success"] = "Antecedente médico guardado correctamente.";
                    return RedirectToAction(nameof(Index), new { pacienteId = antecedente.PacienteId });
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR: {ex.Message}");
                    System.Diagnostics.Debug.WriteLine($"STACK: {ex.StackTrace}");
                    ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                    ViewBag.Paciente = await _pacienteRepo.ObtenerPorId(antecedente.PacienteId);
                    return View(antecedente);
                }
            }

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