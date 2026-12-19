using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmileTech.Helpers;
using SmileTech.Models;
using SmileTech.Repositories;

namespace SmileTech.Controllers
{
    [AllowAnonymous]   // 👈 TODOS los actions son públicos
    public class LoginController : Controller
    {
        private readonly UsuarioRepository _usuarioRepo;

        public LoginController(UsuarioRepository usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        [HttpGet]
        public IActionResult Index(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var usuario = _usuarioRepo.ObtenerPorUsername(model.NombreUsuario);

            if (usuario == null || !PasswordHelper.Verify(model.Password, usuario.PasswordHash))
            {
                ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
                return View(model);
            }

            if (!usuario.Activo)
            {
                ModelState.AddModelError("", "Tu cuenta está desactivada. Contacta al administrador.");
                return View(model);
            }

            var roles = _usuarioRepo.ObtenerRolesDeUsuario(usuario.Id)
                                    .Select(r => r.Nombre)
                                    .ToList();

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new(ClaimTypes.Name,           usuario.NombreUsuario),
                new(ClaimTypes.Email,          usuario.Email),
                new("NombreCompleto",          $"{usuario.Nombres} {usuario.Apellidos}")
            };

            foreach (var rol in roles)
                claims.Add(new Claim(ClaimTypes.Role, rol));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProps = new AuthenticationProperties
            {
                IsPersistent = model.Recordarme,
                ExpiresUtc = model.Recordarme
                                 ? DateTimeOffset.UtcNow.AddDays(7)
                                 : DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authProps);

            _usuarioRepo.ActualizarUltimoAcceso(usuario.Id);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult AccesoDenegado() => View();
    }
}