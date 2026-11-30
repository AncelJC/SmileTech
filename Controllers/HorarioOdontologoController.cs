using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmileTech.Data;
using SmileTech.Helpers;
using SmileTech.Models;
using SmileTech.Repository;

namespace SmileTech.Controllers
{
    public class HorarioOdontologoController : Controller
    {
        private readonly HorarioOdontologoRepository _repo;
        private readonly AppDbContext _context;

        public HorarioOdontologoController(
            HorarioOdontologoRepository repo,
            AppDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        // LISTAR
        public async Task<IActionResult> Index()
        {
            var lista = await _repo.Listar();

            return View(lista);
        }

        // DETALLES
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var horario = await _repo.ObtenerPorId(id.Value);

            if (horario == null)
                return NotFound();

            return View(horario);
        }

        // CREAR - GET
        public async Task<IActionResult> Create()
        {
            await CargarCombos();

            return View();
        }

        // CREAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("OdontologoId,DiaSemana,HoraInicio,HoraFin")]
            HorarioOdontologo horario)
        {
            if (horario.HoraFin <= horario.HoraInicio)
            {
                ModelState.AddModelError(
                    "HoraFin",
                    "La hora de fin debe ser posterior a la hora de inicio.");
            }

            if (ModelState.IsValid)
            {
                await _repo.Registrar(horario);

                return RedirectToAction(nameof(Index));
            }

            await CargarCombos();

            return View(horario);
        }

        // EDITAR - GET
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var horario = await _repo.ObtenerPorId(id.Value);

            if (horario == null || !horario.Activo)
                return NotFound();

            await CargarCombos();

            return View(horario);
        }

        // EDITAR - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,OdontologoId,DiaSemana,HoraInicio,HoraFin")]
            HorarioOdontologo horario)
        {
            if (id != horario.Id)
                return NotFound();

            if (horario.HoraFin <= horario.HoraInicio)
            {
                ModelState.AddModelError(
                    "HoraFin",
                    "La hora de fin debe ser posterior a la hora de inicio.");
            }

            if (ModelState.IsValid)
            {
                bool actualizado = await _repo.Actualizar(horario);

                if (!actualizado)
                    return NotFound();

                return RedirectToAction(nameof(Index));
            }

            await CargarCombos();

            return View(horario);
        }

        // DESACTIVAR - GET
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var horario = await _repo.ObtenerPorId(id.Value);

            if (horario == null)
                return NotFound();

            return View(horario);
        }

        // DESACTIVAR - POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _repo.Desactivar(id);

            return RedirectToAction(nameof(Index));
        }

        // CARGAR COMBOS
        private async Task CargarCombos()
        {
            var odontologos = await _context.Odontologos
                .Where(o => o.Activo)
                .OrderBy(o => o.Apellidos)
                .ThenBy(o => o.Nombres)
                .Select(o => new
                {
                    o.Id,
                    NombreCompleto = o.Apellidos + ", " + o.Nombres
                })
                .ToListAsync();

            ViewBag.OdontologoId = new SelectList(
                odontologos,
                "Id",
                "NombreCompleto"
            );

            ViewBag.DiasSemana = DiaSemanaHelper.ObtenerSelectList();
        }
    }
}