using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class AntecedenteMedicosController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Antecedentes Médicos";
            ViewData["Modulo"] = "Antecedentes Médicos";
            ViewData["Icono"] = "bi-heart-pulse";
            ViewData["Descripcion"] = "Registro de alergias, enfermedades y antecedentes médicos de los pacientes.";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
