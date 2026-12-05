using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class PresupuestosController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Presupuestos";
            ViewData["Modulo"] = "Presupuestos";
            ViewData["Icono"] = "bi-cash-coin";
            ViewData["Descripcion"] = "Elaboración y seguimiento de presupuestos por paciente.";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
