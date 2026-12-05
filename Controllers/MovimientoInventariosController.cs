using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class MovimientoInventariosController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Movimientos de Inventario";
            ViewData["Modulo"] = "Movimientos de Inventario";
            ViewData["Icono"] = "bi-arrow-left-right";
            ViewData["Descripcion"] = "Entradas y salidas de materiales del inventario.";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
