using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class RolesController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Roles";
            ViewData["Modulo"] = "Roles";
            ViewData["Icono"] = "bi-person-gear";
            ViewData["Descripcion"] = "Administración de roles y permisos de los usuarios del sistema.";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
