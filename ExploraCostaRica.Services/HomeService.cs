using ExploraCostaRica.Data;
using ExploraCostaRica.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExploraCostaRica.Services
{
    // ============================================================
    // LÓGICA DE LA PÁGINA DE INICIO
    // ------------------------------------------------------------
    // Antes, HomeController consultaba el DbContext directamente.
    // Ahora esa consulta vive aquí, igual que en Explorar,
    // Destinos, Favoritos y Descargas.
    // ============================================================
    public class HomeService : IHomeService
    {
        private readonly ExploraCostaRicaDbContext _context;

        // El DbContext llega por inyección de dependencias (Program.cs)
        public HomeService(ExploraCostaRicaDbContext context)
        {
            _context = context;
        }

        public async Task<List<VwMediaCatalog>> ObtenerContenidoDestacadoAsync()
        {
            // AsNoTracking: solo vamos a mostrar los datos, no a
            // modificarlos, así EF Core trabaja más rápido.
            // Lo más reciente primero.
            return await _context.VwMediaCatalogs
                .AsNoTracking()
                .OrderByDescending(m => m.SavedAt)
                .ToListAsync();
        }
    }
}
