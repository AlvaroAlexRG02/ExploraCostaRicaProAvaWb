using System.Diagnostics;
using ExploraCostaRica.Models;
using ExploraCostaRica.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExploraCostaRica.Controllers
{
    // ============================================================
    // CONTROLLER DE LA PÁGINA DE INICIO
    // ------------------------------------------------------------
    // Ya no usa el DbContext: le pide los datos a IHomeService.
    // Flujo: Controller → Service → Data (igual que el resto).
    // ============================================================
    public class HomeController : Controller
    {
        private readonly IHomeService _homeService;

        // El servicio llega por inyección de dependencias (Program.cs)
        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }


        // ====================================================
        // PÁGINA PRINCIPAL
        // ====================================================
        public async Task<IActionResult> Index()
        {
            var contenido = await _homeService.ObtenerContenidoDestacadoAsync();

            return View(contenido);
        }


        // ====================================================
        // PRIVACY
        // ====================================================
        public IActionResult Privacy()
        {
            return View();
        }


        // ====================================================
        // ERROR GENERAL (excepciones no controladas)
        // ====================================================
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }


        // ====================================================
        // PÁGINAS DE ESTADO (404, 403, etc.)
        // ====================================================
        // Program.cs manda aquí cualquier respuesta de error sin
        // contenido (por ejemplo una dirección que no existe).
        // ====================================================
        [Route("Home/Estado/{codigo:int}")]
        public IActionResult Estado(int codigo)
        {
            Response.StatusCode = codigo;

            return View("Estado", codigo);
        }
    }
}
