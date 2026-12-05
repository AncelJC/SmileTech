using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class MaterialesController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Materiales";
            ViewData["Modulo"] = "Materiales";
            ViewData["Icono"] = "bi-box-seam";
            ViewData["Descripcion"] = "Inventario de insumos y materiales de la clínica.";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
