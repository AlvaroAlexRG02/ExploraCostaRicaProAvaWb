using System.Text.Json;
using ExploraCostaRica.Models.DTOs;
using ExploraCostaRica.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExploraCostaRica.Controllers
{
    public class ClimaController : Controller
    {
        private readonly IClimaApiService _climaService;
        private readonly IDestinationService _destinationService;

        public ClimaController(
            IClimaApiService climaService,
            IDestinationService destinationService)
        {
            _climaService = climaService;
            _destinationService = destinationService;
        }

        // GET /api/clima?destinoId=1
        [HttpGet("/api/clima")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(List<MediaItemDto>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(502)]
        [ProducesResponseType(504)]
        public async Task<IActionResult> ObtenerJson([FromQuery] int destinoId)
        {
            if (destinoId <= 0)
            {
                return BadRequest(new
                {
                    mensaje = "Debes indicar un destino válido."
                });
            }

            var ubicacion = await _destinationService.GetLocationAsync(destinoId);

            if (ubicacion == null)
            {
                return NotFound(new
                {
                    mensaje = "El destino no existe o está inactivo."
                });
            }

            if (!ubicacion.TieneCoordenadas)
            {
                return BadRequest(new
                {
                    mensaje = "El destino no tiene coordenadas registradas."
                });
            }

            try
            {
                var resultados = await _climaService.BuscarContenidoAsync(
                    ubicacion.Latitud!.Value,
                    ubicacion.Longitud!.Value,
                    ubicacion.Nombre);

                return Ok(resultados);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, new
                {
                    mensaje = "No fue posible consultar Open-Meteo."
                });
            }
            catch (JsonException)
            {
                return StatusCode(502, new
                {
                    mensaje = "Open-Meteo devolvió una respuesta inválida."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new
                {
                    mensaje = "Open-Meteo tardó demasiado en responder."
                });
            }
        }
    }
}