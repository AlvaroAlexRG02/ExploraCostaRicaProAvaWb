using System.Text.Json.Serialization;

namespace ExploraCostaRica.Models.DTOs
{
    // JSON real que devuelve Overpass (formato [out:json]).
    // Solo lo usa PuntosInteresApiService; la Web nunca lo ve.
    public class OverpassRespuestaDto
    {
        [JsonPropertyName("elements")]
        public List<OverpassElementoDto> Elements { get; set; } = new();

        // Overpass responde 200 aunque falle por saturación o tiempo
        // y explica el motivo aquí. Sirve para activar el fallback.
        [JsonPropertyName("remark")]
        public string? Remark { get; set; }
    }

    public class OverpassElementoDto
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "";

        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("lat")]
        public double? Lat { get; set; }

        [JsonPropertyName("lon")]
        public double? Lon { get; set; }
        [JsonPropertyName("center")]
        public OverpassCentroDto? Center { get; set; }
        [JsonPropertyName("tags")]
        public Dictionary<string, string>? Tags { get; set; }
    }

    public class OverpassCentroDto
    {
        [JsonPropertyName("lat")]
        public double Lat { get; set; }

        [JsonPropertyName("lon")]
        public double Lon { get; set; }
    }
}