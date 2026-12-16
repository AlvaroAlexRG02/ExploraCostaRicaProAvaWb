using System.Text.Json.Serialization;

namespace ExploraCostaRica.Models.DTOs
{
    // JSON real que devuelve Open-Meteo (endpoint /v1/forecast).
    // Solo lo usa ClimaApiService; la Web nunca lo ve.
    public class OpenMeteoRespuestaDto
    {
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

      
        [JsonPropertyName("current")]
        public OpenMeteoActualDto? Current { get; set; }

      
        [JsonPropertyName("daily")]
        public OpenMeteoDiarioDto? Daily { get; set; }
    }

    public class OpenMeteoActualDto
    {
        [JsonPropertyName("time")]
        public string? Time { get; set; }

        [JsonPropertyName("temperature_2m")]
        public double? Temperature { get; set; }

        [JsonPropertyName("apparent_temperature")]
        public double? ApparentTemperature { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public double? RelativeHumidity { get; set; }

        [JsonPropertyName("precipitation")]
        public double? Precipitation { get; set; }

        // Código WMO del estado del cielo (0 = despejado, 61 = lluvia...).
        [JsonPropertyName("weather_code")]
        public int? WeatherCode { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public double? WindSpeed { get; set; }
    }

    public class OpenMeteoDiarioDto
    {
        [JsonPropertyName("time")]
        public List<string> Time { get; set; } = new();

        [JsonPropertyName("weather_code")]
        public List<int?> WeatherCode { get; set; } = new();

        [JsonPropertyName("temperature_2m_max")]
        public List<double?> TemperatureMax { get; set; } = new();

        [JsonPropertyName("temperature_2m_min")]
        public List<double?> TemperatureMin { get; set; } = new();

        
        [JsonPropertyName("precipitation_probability_max")]
        public List<int?> PrecipitationProbability { get; set; } = new();
    }
}