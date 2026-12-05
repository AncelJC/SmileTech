using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class PagosController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Pagos";
            ViewData["Modulo"] = "Pagos";
            ViewData["Icono"] = "bi-credit-card";
            ViewData["Descripcion"] = "Registro de pagos y saldos pendientes de los pacientes.";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
