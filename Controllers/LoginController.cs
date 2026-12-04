using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmileTech.Data;
using SmileTech.Models;
using SmileTech.Repository;

namespace SmileTech.Controllers
{
    public class LoginController : Controller
    {
        private readonly UsuarioRepository _usuarioRepo;

        public LoginController(UsuarioRepository usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpPost]
        public async Task<IActionResult> Index(string nombreUsuario, string password)
        {
            var (usuario, rol) = await _usuarioRepo.ValidarLoginSP(nombreUsuario, password);

            if (usuario != null)
            {
                HttpContext.Session.SetString("Usuario", usuario.NombreUsuario);
                HttpContext.Session.SetString("Rol", rol);

                return rol == "Admin"
                    ? RedirectToAction("Index", "Usuario")
                    : RedirectToAction("Index", "Home");
            }

            ViewBag.Mensaje = "Usuario o contraseña incorrectos";
            return View();
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(string nombreUsuario, string nombres, string apellidos, string email, string password, string telefono)
        {
            var usuariosExistentes = await _usuarioRepo.ObtenerUsuariosSP();
            if (usuariosExistentes.Any(u => u.NombreUsuario == nombreUsuario))
            {
                ViewBag.Error = "Ese nombre de usuario ya existe.";
                return View();
            }

            var roles = await _usuarioRepo.ObtenerRolesActivosAsync();
            int rolPacienteId = roles.FirstOrDefault(r => r.Nombre == "Paciente")?.Id ?? 4;

            var nuevo = new Usuario
            {
                NombreUsuario = nombreUsuario,
                Nombres = nombres,
                Apellidos = apellidos,
                Email = email,
                PasswordHash = password,
                Telefono = telefono ?? ""
            };

            await _usuarioRepo.CrearUsuarioSP(nuevo, rolPacienteId);
            return RedirectToAction("Index");
        }

        public IActionResult Salir()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}
