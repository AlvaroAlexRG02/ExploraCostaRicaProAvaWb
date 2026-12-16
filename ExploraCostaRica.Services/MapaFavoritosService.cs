using ExploraCostaRica.Data;
using ExploraCostaRica.Models.DTOs;
using ExploraCostaRica.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ExploraCostaRica.Services
{
    public class MapaFavoritosService : IMapaFavoritosService
    {
        private readonly ExploraCostaRicaDbContext _context;

        public MapaFavoritosService(ExploraCostaRicaDbContext context)
        {
            _context = context;
        }

        public async Task<MapaFavoritosViewModel> ObtenerAsync(int userId)
        {
            // Todos los favoritos del usuario con su destino
            var filas = await _context.Favorites
                .AsNoTracking()
                .Where(f => f.UserId == userId && f.Media.IsActive)
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new
                {
                    f.MediaId,
                    Titulo = f.Media.Title,
                    Tipo = f.Media.ContentType.Name,
                    f.Media.Url,
                    DestinoId = f.Media.DestinationId,
                    Nombre = f.Media.Destination != null
                        ? f.Media.Destination.Name : null,
                    Provincia = f.Media.Destination != null
                        ? f.Media.Destination.Province : null,
                    Latitud = f.Media.Destination != null
                        ? f.Media.Destination.Latitude : null,
                    Longitud = f.Media.Destination != null
                        ? f.Media.Destination.Longitude : null,
                    Imagen = f.Media.Destination != null
                        ? f.Media.Destination.ImageUrl : null,
                    Activo = f.Media.Destination != null
                        && f.Media.Destination.IsActive
                })
                .ToListAsync();

            var modelo = new MapaFavoritosViewModel
            {
                TotalFavoritos = filas.Count
            };

            // Solo se dibujan los que tienen destino activo con coordenadas
            var ubicables = filas
                .Where(f => f.DestinoId != null
                         && f.Activo
                         && f.Latitud != null
                         && f.Longitud != null)
                .ToList();

            modelo.SinUbicacion = filas.Count - ubicables.Count;

            modelo.Destinos = ubicables
                .GroupBy(f => f.DestinoId!.Value)
                .Select(g =>
                {
                    var primero = g.First();

                    return new FavoritoDestinoMapaDto
                    {
                        DestinationId = g.Key,
                        Nombre = primero.Nombre ?? "",
                        Provincia = primero.Provincia ?? "",
                        Latitud = (double)primero.Latitud!.Value,
                        Longitud = (double)primero.Longitud!.Value,
                        ImageUrl = UrlSegura(primero.Imagen),
                        Favoritos = g.Select(x => new FavoritoDestinoItemDto
                        {
                            MediaId = x.MediaId,
                            Titulo = x.Titulo,
                            Tipo = x.Tipo,
                            Url = UrlSegura(x.Url)
                        }).ToList()
                    };
                })
                .OrderByDescending(d => d.Total)
                .ThenBy(d => d.Nombre)
                .ToList();

            return modelo;
        }

        
        private static string? UrlSegura(string? url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttps
                    || uri.Scheme == Uri.UriSchemeHttp)
                    ? uri.ToString()
                    : null;
        }
    }
}
