using ExploraCostaRica.Data;
using ExploraCostaRica.Models.DTOs;
using ExploraCostaRica.Models.Entities;
using ExploraCostaRica.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace ExploraCostaRica.Controllers
{
    public class PuntosInteresController : Controller
    {
        private const int RadioMinimoKm = 1;
        private const int RadioMaximoKm = 30;

        private readonly IPuntosInteresApiService _puntosService;
        private readonly IDestinationService _destinationService;
        private readonly ExploraCostaRicaDbContext _context;

        public PuntosInteresController(
            IPuntosInteresApiService puntosService,
            IDestinationService destinationService,
            ExploraCostaRicaDbContext context)
        {
            _puntosService = puntosService;
            _destinationService = destinationService;
            _context = context;
        }

        // GET /api/puntos-interes?destinoId=1&radioKm=10
        [HttpGet("/api/puntos-interes")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(List<MediaItemDto>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(502)]
        [ProducesResponseType(504)]
        public async Task<IActionResult> ObtenerJson(
            [FromQuery] int destinoId,
            [FromQuery] int radioKm = 10)
        {
            if (destinoId <= 0)
                return BadRequest(new { mensaje = "Debes indicar un destino válido." });

            if (radioKm < RadioMinimoKm || radioKm > RadioMaximoKm)
                return BadRequest(new
                {
                    mensaje = $"El radio debe estar entre {RadioMinimoKm} y {RadioMaximoKm} km."
                });

            var ubicacion = await _destinationService.GetLocationAsync(destinoId);

            if (ubicacion == null)
                return NotFound(new { mensaje = "El destino no existe o está inactivo." });

            if (!ubicacion.TieneCoordenadas)
                return BadRequest(new { mensaje = "El destino no tiene coordenadas registradas." });

            // 1) Primero SQL Server: rápido y no depende de Overpass.
            var guardados = await _context.PlacesOfInterest
                .AsNoTracking()
                .Where(p => p.DestinationId == destinoId && p.IsActive)
                .OrderBy(p => p.DistanceMeters ?? int.MaxValue)
                .ThenBy(p => p.Name)
                .ToListAsync();

            if (guardados.Count > 0)
                return Ok(guardados.Select(p => ADto(p, ubicacion.Nombre)).ToList());

            // 2) Si no hay nada guardado, se intenta Overpass y se guarda.
            try
            {
                double lat = ubicacion.Latitud!.Value;
                double lng = ubicacion.Longitud!.Value;
                int radioM = radioKm * 1000;

                var resultado = await _puntosService.ObtenerPuntosAsync(
                    lat, lng, ubicacion.Nombre, radioM);

                await GuardarAsync(destinoId, resultado.Puntos);

                var contenido = await _puntosService.BuscarContenidoAsync(
                    lat, lng, ubicacion.Nombre, radioM);

                return Ok(contenido);
            }
            catch (HttpRequestException)
            {
                return StatusCode(502, new { mensaje = "No fue posible consultar OpenStreetMap." });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new { mensaje = "OpenStreetMap tardó demasiado en responder." });
            }
        }

        private async Task GuardarAsync(int destinoId, List<PuntoInteresDto> puntos)
        {
            if (puntos.Count == 0) return;

            foreach (var p in puntos)
            {
                _context.PlacesOfInterest.Add(new PlaceOfInterest
                {
                    DestinationId = destinoId,
                    ExternalId = $"osm:{p.Id}",
                    Name = Recortar(p.Nombre, 200),
                    Category = Recortar(p.Categoria, 50),
                    Description = p.Descripcion == null ? null : Recortar(p.Descripcion, 500),
                    Latitude = (decimal)p.Latitud,
                    Longitude = (decimal)p.Longitud,
                    DistanceMeters = (int)Math.Round(p.DistanciaMetros),
                    Url = p.SitioWeb ?? p.UrlOsm,
                    Source = "OpenStreetMap",
                    IsActive = true,
                    SavedAt = DateTime.UtcNow
                });
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Dos visitas guardando a la vez: el índice único evita duplicados.
                // Los datos ya quedaron guardados por la otra petición; se ignora.
                _context.ChangeTracker.Clear();
            }
        }

        private static MediaItemDto ADto(PlaceOfInterest p, string destino)
        {
            string descripcion = p.DistanceMeters.HasValue
                ? $"{p.Category} a {Distancia(p.DistanceMeters.Value)}."
                : $"{p.Category}.";

            if (!string.IsNullOrWhiteSpace(p.Description))
                descripcion += $" {p.Description}";

            return new MediaItemDto
            {
                SchemaVersion = "1.0",
                ExternalId = p.ExternalId ?? $"place:{p.PlaceId}",
                Title = p.Name,
                Description = descripcion,
                Url = p.Url,
                Category = p.Category,
                Destination = destino,
                ContentType = "Mapa",
                Source = p.Source
            };
        }

        private static string Distancia(int metros) =>
            metros < 1000
                ? string.Format(CultureInfo.InvariantCulture, "{0} m", metros)
                : string.Format(CultureInfo.InvariantCulture, "{0:0.0} km", metros / 1000.0);

        private static string Recortar(string texto, int max) =>
            texto.Length > max ? texto.Substring(0, max) : texto;
    }
}