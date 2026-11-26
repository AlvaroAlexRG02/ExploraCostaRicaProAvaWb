using ExploraCostaRica.Models.DTOs;

namespace ExploraCostaRica.Models.ViewModels
{
    public class MapaFavoritosViewModel
    {
        // Destinos que se dibujan en el mapa.
        public List<FavoritoDestinoMapaDto> Destinos { get; set; } = new();

        // Favoritos totales del usuario.
        public int TotalFavoritos { get; set; }

        // Favoritos que no se pueden ubicar (sin destino o sin coordenadas).
        public int SinUbicacion { get; set; }
    }
}
