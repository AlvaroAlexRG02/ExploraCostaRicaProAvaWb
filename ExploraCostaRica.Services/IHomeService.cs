using ExploraCostaRica.Models.Entities;

namespace ExploraCostaRica.Services
{
    // ============================================================
    // CONTRATO DEL SERVICIO DE LA PÁGINA DE INICIO
    // ------------------------------------------------------------
    // HomeController solo conoce esta interfaz. Así el controller
    // ya no habla directo con la base de datos y se respeta el
    // flujo del proyecto: Controller → Service → Data.
    // ============================================================
    public interface IHomeService
    {
        // Contenido que se muestra en "Contenido destacado" de Inicio
        // (sale de la vista vw_MediaCatalog de SQL Server).
        Task<List<VwMediaCatalog>> ObtenerContenidoDestacadoAsync();
    }
}
