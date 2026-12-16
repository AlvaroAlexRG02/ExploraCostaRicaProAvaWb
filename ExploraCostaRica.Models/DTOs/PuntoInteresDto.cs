namespace ExploraCostaRica.Models.DTOs
{
    public class PuntoInteresDto
    {
      
        public string Id { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Categoria { get; set; } = "";
        public string Icono { get; set; } = "";

        public double Latitud { get; set; }
        public double Longitud { get; set; }

        public double DistanciaMetros { get; set; }

        public string? Descripcion { get; set; }
        public string? SitioWeb { get; set; }
        public string UrlOsm { get; set; } = "";
    }

    public class PuntosInteresDestinoDto
    {
        public string Destino { get; set; } = "";
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public int RadioMetros { get; set; }

        public List<PuntoInteresDto> Puntos { get; set; } = new();

        // Los datos de OSM exigen atribución (licencia ODbL).
        public string Fuente { get; set; } = "OpenStreetMap";
        public string UrlFuente { get; set; } = "https://www.openstreetmap.org/";
        public string Atribucion { get; set; } = "© colaboradores de OpenStreetMap";
        public string UrlLicencia { get; set; } = "https://www.openstreetmap.org/copyright";
    }
}