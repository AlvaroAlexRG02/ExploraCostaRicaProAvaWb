using ExploraCostaRica.Extensions;
using ExploraCostaRica.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExploraCostaRica.Controllers
{
    // Elemento sorpresa: mapa con los destinos de los favoritos del usuario.
    [Authorize]
    public class MapaFavoritosController : Controller
    {
        private readonly IMapaFavoritosService _mapaService;

        public MapaFavoritosController(IMapaFavoritosService mapaService)
        {
            _mapaService = mapaService;
        }

        [HttpGet]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> Index()
        {
            int userId = User.GetUserId()
                ?? throw new InvalidOperationException(
                    "La sesión no tiene un UserId válido.");

            var modelo = await _mapaService.ObtenerAsync(userId);

            return View(modelo);
        }
    }
}
