using ExploraCostaRica.Models.DTOs;

namespace ExploraCostaRica.Services
{
    public interface IClimaApiService
    {
        // Clima actual + pronóstico corto, ya normalizado para la Web.
        // Devuelve null si Open-Meteo respondió sin datos útiles.
        // Lanza HttpRequestException / TaskCanceledException si la API falla;
        // quien llama decide el fallback (igual que Biodiversidad).
        Task<ClimaDestinoDto?> ObtenerClimaAsync(
            double latitud, double longitud, string destino);
        Task<List<MediaItemDto>> BuscarContenidoAsync(
            double latitud, double longitud, string destino);
    }
}