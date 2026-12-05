using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class PresupuestoDetallesController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Detalle de Presupuestos";
            ViewData["Modulo"] = "Detalle de Presupuestos";
            ViewData["Icono"] = "bi-receipt";
            ViewData["Descripcion"] = "Tratamientos y montos incluidos en cada presupuesto.";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
