using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class DetalleHistoriasController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Detalle de Historias";
            ViewData["Modulo"] = "Detalle de Historias";
            ViewData["Icono"] = "bi-list-ul";
            ViewData["Descripcion"] = "Consultas, diagnósticos y notas por cada historia clínica.";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
