namespace ExploraCostaRica.Models.DTOs
{
    // Clima ya normalizado de un destino.
    // Es lo que ve el ViewModel; no depende del formato de Open-Meteo.
    public class ClimaDestinoDto
    {
        public string Destino { get; set; } = "";
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public ClimaActualDto? Actual { get; set; }
        public List<PronosticoDiaDto> Pronostico { get; set; } = new();

        // Atribución: Open-Meteo pide citar la fuente.
        public string Fuente { get; set; } = "Open-Meteo";
        public string UrlFuente { get; set; } = "https://open-meteo.com/";
    }

    public class ClimaActualDto
    {
        public double TemperaturaC { get; set; }
        public double? SensacionC { get; set; }
        public double? HumedadPorcentaje { get; set; }
        public double? PrecipitacionMm { get; set; }
        public double? VientoKmh { get; set; }
        public string Descripcion { get; set; } = "";
        public string Icono { get; set; } = "";

        public DateTime? FechaHora { get; set; }
    }

    public class PronosticoDiaDto
    {
        public DateTime Fecha { get; set; }
        public double? MaximaC { get; set; }
        public double? MinimaC { get; set; }
        public int? ProbabilidadLluviaPorcentaje { get; set; }
        public string Descripcion { get; set; } = "";
        public string Icono { get; set; } = "";
    }
}