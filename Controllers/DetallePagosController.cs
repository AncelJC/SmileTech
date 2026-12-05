using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class DetallePagosController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Detalle de Pagos";
            ViewData["Modulo"] = "Detalle de Pagos";
            ViewData["Icono"] = "bi-receipt-cutoff";
            ViewData["Descripcion"] = "Comprobantes y cuotas de cada pago registrado.";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
