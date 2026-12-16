using ExploraCostaRica.Models.DTOs;

namespace ExploraCostaRica.Services
{
    public interface IPuntosInteresApiService
    {
        // Lugares de interés cerca de unas coordenadas, ya normalizados
        // y ordenados por cercanía. Lanza HttpRequestException si Overpass
        // falla o está saturado; quien llama decide el fallback.
        Task<PuntosInteresDestinoDto> ObtenerPuntosAsync(
            double latitud, double longitud, string destino, int radioMetros = 10000);

        // Lo mismo en el formato común de intercambio (MediaItemDto).
        // Lo usa el endpoint /api/puntos-interes.
        Task<List<MediaItemDto>> BuscarContenidoAsync(
            double latitud, double longitud, string destino, int radioMetros = 10000);
    }
}