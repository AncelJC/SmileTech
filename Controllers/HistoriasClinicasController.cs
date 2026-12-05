using Microsoft.AspNetCore.Mvc;

namespace SmileTech.Controllers
{
    // Módulo en construcción: evita el error 404 al abrirlo desde el
    // panel principal. Las funciones completas se implementarán después.
    public class HistoriasClinicasController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Historias Clínicas";
            ViewData["Modulo"] = "Historias Clínicas";
            ViewData["Icono"] = "bi-folder2-open";
            ViewData["Descripcion"] = "Aquí podrás consultar y administrar las historias clínicas de cada paciente.";
            return View("~/Views/Modulos/EnConstruccion.cshtml");
        }
    }
}
