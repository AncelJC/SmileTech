using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SmileTech.Helpers;
using SmileTech.Models;
using SmileTech.Repositories;
using SmileTech.Repository;

namespace SmileTech.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly UsuarioRepository _repo;
        private readonly RolRepository _rolRepo;

        public UsuarioController(UsuarioRepository repo, RolRepository rolRepo)
        {
            _repo = repo;
            _rolRepo = rolRepo;
        }

        // ---------- INDEX ----------
        public IActionResult Index(int page = 1, int pageSize = 5)
        {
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
            var usuario = _repo.ObtenerPorId(id);
            if (usuario == null) return NotFound();

            ViewBag.Roles = _repo.ObtenerRolesDeUsuario(id);
            return View(usuario);
        }

        // ---------- CREATE ----------
        [HttpGet]
        public IActionResult Create()
        {
            CargarRoles();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Usuario usuario, string passwordPlano, int[] rolesSeleccionados)
        {
            ModelState.Remove(nameof(Usuario.PasswordHash));

            if (string.IsNullOrWhiteSpace(passwordPlano) || passwordPlano.Length < 6)
                ModelState.AddModelError("passwordPlano", "La contraseña debe tener al menos 6 caracteres.");

            if (rolesSeleccionados == null || rolesSeleccionados.Length == 0)
                ModelState.AddModelError("rolesSeleccionados", "Debe seleccionar al menos un rol.");

            if (!ModelState.IsValid)
            {
                CargarRoles(rolesSeleccionados);
                return View(usuario);
            }

            try
            {
                usuario.PasswordHash = PasswordHelper.Hash(passwordPlano);
                var nuevoId = _repo.Agregar(usuario);
                _repo.AsignarRoles(nuevoId, rolesSeleccionados!);

                TempData["Success"] = "Usuario creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al crear el usuario: " + ex.Message);
                CargarRoles(rolesSeleccionados);
                return View(usuario);
            }
        }

        // ---------- EDIT ----------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var usuario = _repo.ObtenerPorId(id);
            if (usuario == null) return NotFound();

            var rolesActuales = _repo.ObtenerRolesDeUsuario(id).Select(r => r.Id).ToArray();
            CargarRoles(rolesActuales);

            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Usuario usuario, int[] rolesSeleccionados)
        {
            if (id != usuario.Id) return BadRequest();

            ModelState.Remove(nameof(Usuario.PasswordHash));

            if (rolesSeleccionados == null || rolesSeleccionados.Length == 0)
                ModelState.AddModelError("rolesSeleccionados", "Debe seleccionar al menos un rol.");

            if (!ModelState.IsValid)
            {
                CargarRoles(rolesSeleccionados);
                return View(usuario);
            }

            try
            {
                _repo.Editar(usuario);
                _repo.AsignarRoles(id, rolesSeleccionados!);

                TempData["Success"] = "Usuario actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar el usuario: " + ex.Message);
                CargarRoles(rolesSeleccionados);
                return View(usuario);
            }
        }

        // ---------- CAMBIAR PASSWORD ----------
        [HttpGet]
        public IActionResult CambiarPassword(int id)
        {
            var usuario = _repo.ObtenerPorId(id);
            if (usuario == null) return NotFound();

            ViewBag.UsuarioId = id;
            ViewBag.UsuarioNombre = usuario.NombreUsuario;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CambiarPassword(int id, string nuevaPassword, string confirmarPassword)
        {
            var usuario = _repo.ObtenerPorId(id);
            if (usuario == null) return NotFound();

            ViewBag.UsuarioId = id;
            ViewBag.UsuarioNombre = usuario.NombreUsuario;

            if (string.IsNullOrWhiteSpace(nuevaPassword) || nuevaPassword.Length < 6)
                ModelState.AddModelError("", "La contraseña debe tener al menos 6 caracteres.");

            if (nuevaPassword != confirmarPassword)
                ModelState.AddModelError("", "Las contraseñas no coinciden.");

            if (!ModelState.IsValid) return View();

            try
            {
                _repo.CambiarPassword(id, PasswordHelper.Hash(nuevaPassword));
                TempData["Success"] = "Contraseña actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al cambiar la contraseña: " + ex.Message);
                return View();
            }
        }

        // ---------- DELETE ----------
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var usuario = _repo.ObtenerPorId(id);
            if (usuario == null) return NotFound();
            return View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _repo.Eliminar(id);
                TempData["Success"] = "Usuario eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "No se pudo eliminar: " + ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        // ---------- HELPERS ----------
        private void CargarRoles(int[]? seleccionados = null)
        {
            var roles = _rolRepo.ListarActivos();
            ViewBag.Roles = roles.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = $"{r.Nombre} — {r.Descripcion}",
                Selected = seleccionados != null && seleccionados.Contains(r.Id)
            }).ToList();
        }
    }
}