using System.Globalization;
using System.Net.Http.Headers;
using ExploraCostaRica.Models.DTOs;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http.Json;
namespace ExploraCostaRica.Services
{
    public class ClimaApiService : IClimaApiService
    {
        private static readonly TimeSpan DuracionCache = TimeSpan.FromMinutes(20);

        private const int DiasPronostico = 4;

        private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;

        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;

        public ClimaApiService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;

            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // ------------------------------------------------------------
        // Consulta Open-Meteo y devuelve el clima normalizado.
        // ------------------------------------------------------------
        public async Task<ClimaDestinoDto?> ObtenerClimaAsync(
            double latitud, double longitud, string destino)
        {
            string clave = string.Format(Cultura,
                "clima:{0:F3}:{1:F3}:{2}", latitud, longitud, destino);

            if (_cache.TryGetValue(clave, out ClimaDestinoDto? enCache)
                && enCache != null)
            {
                return enCache;
            }

            string url = "forecast"
                + $"?latitude={latitud.ToString("F4", Cultura)}"
                + $"&longitude={longitud.ToString("F4", Cultura)}"
                + "&current=temperature_2m,apparent_temperature,"
                + "relative_humidity_2m,precipitation,weather_code,wind_speed_10m"
                + "&daily=weather_code,temperature_2m_max,"
                + "temperature_2m_min,precipitation_probability_max"
                + "&timezone=America%2FCosta_Rica"
                + $"&forecast_days={DiasPronostico}";

            using var respuesta = await _httpClient.GetAsync(url);

            respuesta.EnsureSuccessStatusCode();

            var datos = await respuesta.Content
                .ReadFromJsonAsync<OpenMeteoRespuestaDto>();

        
            if (datos == null || (datos.Current == null && datos.Daily == null))
            {
                return null;
            }

            var clima = Normalizar(datos, latitud, longitud, destino);
            _cache.Set(clave, clima, DuracionCache);

            return clima;
        }

        // ------------------------------------------------------------
        // Convierte el clima al DTO común del proyecto.
        // ------------------------------------------------------------
        public async Task<List<MediaItemDto>> BuscarContenidoAsync(
            double latitud, double longitud, string destino)
        {
            var clima = await ObtenerClimaAsync(latitud, longitud, destino);

            if (clima?.Actual == null)
            {
                return new List<MediaItemDto>();
            }

            var actual = clima.Actual;
            var hoy = clima.Pronostico.FirstOrDefault();

            var partes = new List<string>();

            if (actual.HumedadPorcentaje.HasValue)
                partes.Add($"Humedad {Math.Round(actual.HumedadPorcentaje.Value):0} %");

            if (hoy != null)
            {
                partes.Add($"Hoy: máx {Grados(hoy.MaximaC)}, mín {Grados(hoy.MinimaC)}");

                if (hoy.ProbabilidadLluviaPorcentaje.HasValue)
                    partes.Add($"Probabilidad de lluvia {hoy.ProbabilidadLluviaPorcentaje} %");
            }

            return new List<MediaItemDto>
            {
                new MediaItemDto
                {
                    SchemaVersion = "1.0",
                    ExternalId = string.Format(Cultura,
                        "openmeteo:{0:F3},{1:F3}", latitud, longitud),
                    Title = $"Clima en {destino}: {Grados(actual.TemperaturaC)}, "
                            + actual.Descripcion,
                    Description = string.Join(" · ", partes),
                    Url = clima.UrlFuente,
                    Category = "Clima",
                    Destination = destino,
                    ContentType = "Clima",
                    Source = clima.Fuente,
                    PublishedAt = actual.FechaHora
                }
            };
        }

        // ------------------------------------------------------------
        // JSON de Open-Meteo -> ClimaDestinoDto
        // ------------------------------------------------------------
        private static ClimaDestinoDto Normalizar(
            OpenMeteoRespuestaDto datos, double latitud, double longitud, string destino)
        {
            var clima = new ClimaDestinoDto
            {
                Destino = destino,
                Latitud = latitud,
                Longitud = longitud
            };

          
            var actual = datos.Current;

            if (actual?.Temperature != null)
            {
                var (descripcion, icono) = TraducirCodigo(actual.WeatherCode);

                clima.Actual = new ClimaActualDto
                {
                    TemperaturaC = actual.Temperature.Value,
                    SensacionC = actual.ApparentTemperature,
                    HumedadPorcentaje = actual.RelativeHumidity,
                    PrecipitacionMm = actual.Precipitation,
                    VientoKmh = actual.WindSpeed,
                    Descripcion = descripcion,
                    Icono = icono,
                    FechaHora = LeerFecha(actual.Time)
                };
            }
            var diario = datos.Daily;

            if (diario != null)
            {
                for (int i = 0; i < diario.Time.Count; i++)
                {
                    var fecha = LeerFecha(diario.Time[i]);

                    if (fecha == null)
                        continue;

                    var (descripcion, icono) = TraducirCodigo(
                        Valor(diario.WeatherCode, i));

                    clima.Pronostico.Add(new PronosticoDiaDto
                    {
                        Fecha = fecha.Value,
                        MaximaC = Valor(diario.TemperatureMax, i),
                        MinimaC = Valor(diario.TemperatureMin, i),
                        ProbabilidadLluviaPorcentaje =
                            Valor(diario.PrecipitationProbability, i),
                        Descripcion = descripcion,
                        Icono = icono
                    });
                }
            }

            return clima;
        }

        // ------------------------------------------------------------
        // Código WMO -> texto en español + emoji.
        // Tabla oficial de Open-Meteo (weather_code).
        // ------------------------------------------------------------
        private static (string Descripcion, string Icono) TraducirCodigo(int? codigo)
        {
            return codigo switch
            {
                0 => ("Despejado", "☀️"),
                1 => ("Mayormente despejado", "🌤️"),
                2 => ("Parcialmente nublado", "⛅"),
                3 => ("Nublado", "☁️"),
                45 or 48 => ("Niebla", "🌫️"),
                51 or 53 or 55 => ("Llovizna", "🌦️"),
                56 or 57 => ("Llovizna helada", "🌦️"),
                61 => ("Lluvia ligera", "🌦️"),
                63 => ("Lluvia moderada", "🌧️"),
                65 => ("Lluvia fuerte", "🌧️"),
                66 or 67 => ("Lluvia helada", "🌧️"),
                71 or 73 or 75 or 77 => ("Nieve", "❄️"),
                80 => ("Chubascos ligeros", "🌦️"),
                81 => ("Chubascos moderados", "🌧️"),
                82 => ("Chubascos fuertes", "🌧️"),
                85 or 86 => ("Chubascos de nieve", "❄️"),
                95 => ("Tormenta eléctrica", "⛈️"),
                96 or 99 => ("Tormenta con granizo", "⛈️"),
                _ => ("Sin datos", "❔")
            };
        }

        // Lee el elemento i de una lista paralela sin salirse del rango.
        private static T? Valor<T>(List<T?> lista, int indice) where T : struct
        {
            return indice < lista.Count ? lista[indice] : null;
        }

        // "2026-11-25T14:30" o "2026-11-25" -> DateTime (null si no se puede).
        private static DateTime? LeerFecha(string? texto)
        {
            return DateTime.TryParse(texto, Cultura, DateTimeStyles.None, out var fecha)
                ? fecha
                : null;
        }

        // 24.3 -> "24 °C"
        private static string Grados(double? valor)
        {
            return valor.HasValue ? $"{Math.Round(valor.Value):0} °C" : "—";
        }
    }
}