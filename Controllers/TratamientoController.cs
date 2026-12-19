
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SmileTech.Data;
using SmileTech.Models;
using SmileTech.Repository;

namespace SmileTech.Controllers
{
    public class TratamientoController : Controller
    {
        private readonly TratamientoRepository _repo;
        private readonly AppDbContext _context;

        public TratamientoController(
            TratamientoRepository repo,
            AppDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        // ============================================
        // INDEX: LISTAR Y PAGINAR
        // ============================================
        public IActionResult Index(string? buscar, int page = 1)
        {
            int pageSize = 5;

            var lista = _repo.ListarPaginados(
                page,
                pageSize,
                buscar,
                out int totalRegistros
            );

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Total = totalRegistros;
            ViewBag.TotalPages =
                (int)Math.Ceiling(totalRegistros / (double)pageSize);

            ViewBag.Buscar = buscar;

            return View(lista);
        }

        // ============================================
        // DETAILS: DETALLE DEL TRATAMIENTO
        // ============================================
        public IActionResult Details(int id)
        {
            var tratamiento = _repo.ObtenerPorId(id);

            if (tratamiento == null)
            {
                TempData["MensajeError"] =
                    "No se encontró el tratamiento.";

                return RedirectToAction(nameof(Index));
            }

            return View(tratamiento);
        }

        // ============================================
        // CREATE: MOSTRAR FORMULARIO
        // ============================================
        public IActionResult Create()
        {
            CargarCategorias();

            return View();
        }

        // ============================================
        // CREATE: REGISTRAR
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Tratamiento tratamiento)
        {
            if (!ModelState.IsValid)
            {
                CargarCategorias(tratamiento.CategoriaTratamientoId);
                return View(tratamiento);
            }

            try
            {
                tratamiento.Activo = true;

                int id = _repo.Registrar(tratamiento);

                TempData["MensajeExito"] =
                    "Tratamiento registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("",
                    "No se pudo registrar el tratamiento: " + ex.Message);

                CargarCategorias(tratamiento.CategoriaTratamientoId);

                return View(tratamiento);
            }
        }

        // ============================================
        // EDIT: MOSTRAR FORMULARIO
        // ============================================
        public IActionResult Edit(int id)
        {
            var tratamiento = _repo.ObtenerPorId(id);

            if (tratamiento == null)
            {
                TempData["MensajeError"] =
                    "No se encontró el tratamiento.";

                return RedirectToAction(nameof(Index));
            }

            CargarCategorias(tratamiento.CategoriaTratamientoId);

            return View(tratamiento);
        }

        // ============================================
        // EDIT: ACTUALIZAR
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Tratamiento tratamiento)
        {
            if (id != tratamiento.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                CargarCategorias(tratamiento.CategoriaTratamientoId);
                return View(tratamiento);
            }

            try
            {
                bool actualizado = _repo.Actualizar(tratamiento);

                if (!actualizado)
                {
                    TempData["MensajeError"] =
                        "No se pudo actualizar. Verifica que el tratamiento exista.";

                    CargarCategorias(tratamiento.CategoriaTratamientoId);
                    return View(tratamiento);
                }

                TempData["MensajeExito"] =
                    "Tratamiento actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("",
                    "No se pudo actualizar el tratamiento: " + ex.Message);

                CargarCategorias(tratamiento.CategoriaTratamientoId);

                return View(tratamiento);
            }
        }

        // ============================================
        // DELETE: MOSTRAR CONFIRMACIÓN
        // ============================================
        public IActionResult Delete(int id)
        {
            var tratamiento = _repo.ObtenerPorId(id);

            if (tratamiento == null)
            {
                TempData["MensajeError"] =
                    "No se encontró el tratamiento.";

                return RedirectToAction(nameof(Index));
            }

            return View(tratamiento);
        }

        // ============================================
        // DELETE: DESACTIVAR
        // ============================================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                bool desactivado = _repo.Desactivar(id);

                TempData[desactivado ? "MensajeExito" : "MensajeError"] =
                    desactivado
                        ? "Tratamiento desactivado correctamente."
                        : "No se pudo desactivar el tratamiento.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["MensajeError"] =
                    "Ocurrió un error: " + ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        // ============================================
        // CARGAR CATEGORÍAS ACTIVAS EN EL COMBO
        // ============================================
        private void CargarCategorias(int? categoriaSeleccionada = null)
        {
            var categorias = _context.CategoriaTratamientos
                .AsNoTracking()
                .Where(c => c.Activo)
                .OrderBy(c => c.Nombre)
                .ToList();

            ViewBag.CategoriaTratamientoId = new SelectList(
                categorias,
                "Id",
                "Nombre",
                categoriaSeleccionada
            );
        }
    }
}
