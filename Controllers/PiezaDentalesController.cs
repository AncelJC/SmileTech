using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class PiezaDentalesController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Piezas Dentales";
            ViewData["Modulo"] = "Piezas Dentales";
            ViewData["Icono"] = "bi-gem";
            ViewData["Descripcion"] = "Catálogo de piezas dentales y su numeración (FDI).";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
