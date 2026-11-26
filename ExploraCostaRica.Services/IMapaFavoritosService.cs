using ExploraCostaRica.Models.ViewModels;

namespace ExploraCostaRica.Services
{
    public interface IMapaFavoritosService
    {
        // Destinos donde el usuario tiene favoritos
        Task<MapaFavoritosViewModel> ObtenerAsync(int userId);
    }
}
