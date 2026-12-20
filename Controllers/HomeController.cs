
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmileTech.Models;
using SmileTech.Repository;
using System.Diagnostics;

namespace SmileTech.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HomeRepository _homeRepository;

        public HomeController(
            ILogger<HomeController> logger,
            HomeRepository homeRepository)
        {
            _logger = logger;
            _homeRepository = homeRepository;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var dashboard =
                    await _homeRepository.ObtenerDashboardAsync();

                return View(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar el Dashboard.");

                TempData["ErrorDashboard"] =
                    "No se pudo cargar la información del Dashboard.";

                return View(new SmileTech.ViewModels.HomeViewModel());
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}
