using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class OdontogramasController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Odontograma";
            ViewData["Modulo"] = "Odontograma";
            ViewData["Icono"] = "bi-diagram-3";
            ViewData["Descripcion"] = "Diagrama dental interactivo por paciente con el estado de cada pieza.";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
