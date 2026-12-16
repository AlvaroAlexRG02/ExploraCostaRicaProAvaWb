using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using ExploraCostaRica.Models.DTOs;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http.Json;

namespace ExploraCostaRica.Services
{
    public class PuntosInteresApiService : IPuntosInteresApiService
    {
        // Overpass tiene límites estrictos: se cachea más tiempo que el clima.
        private static readonly TimeSpan DuracionCache = TimeSpan.FromHours(1);

        // Límites de seguridad para no pedir consultas enormes.
        private const int RadioMinimo = 500;
        private const int RadioMaximo = 30000;
        private const int MaxResultados = 12;
        // Si Overpass falla, no se reintenta durante este tiempo.
        // Así el detalle no espera 30 s en cada visita mientras está caído.
        private const string ClaveFallo = "osm:fallo";
        private static readonly TimeSpan DuracionFallo = TimeSpan.FromMinutes(2);

        private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;

        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;

        // BaseAddress, timeout y User-Agent se configuran en Program.cs.
        public PuntosInteresApiService(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;

            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        // ------------------------------------------------------------
        // Consulta Overpass y devuelve los lugares normalizados.
        // ------------------------------------------------------------
        public async Task<PuntosInteresDestinoDto> ObtenerPuntosAsync(
            double latitud, double longitud, string destino, int radioMetros = 10000)
        {
            radioMetros = Math.Clamp(radioMetros, RadioMinimo, RadioMaximo);

            string clave = string.Format(Cultura,
                "osm:{0:F3}:{1:F3}:{2}:{3}", latitud, longitud, radioMetros, destino);

            if (_cache.TryGetValue(clave, out PuntosInteresDestinoDto? enCache)
                && enCache != null)
            {
                return enCache;
            }

            // Overpass falló hace poco: fallar al instante, sin esperar el timeout.
            if (_cache.TryGetValue(ClaveFallo, out _))
            {
                throw new HttpRequestException(
                    "Overpass falló hace poco; se reintentará en unos minutos.");
            }

            OverpassRespuestaDto datos;

            try
            {
                datos = await ConsultarOverpassAsync(
                    ArmarConsulta(latitud, longitud, radioMetros));
            }
            catch (Exception ex) when (
                ex is HttpRequestException || ex is TaskCanceledException)
            {
                _cache.Set(ClaveFallo, true, DuracionFallo);
                throw;
            }

            var resultado = new PuntosInteresDestinoDto
            {
                Destino = destino,
                Latitud = latitud,
                Longitud = longitud,
                RadioMetros = radioMetros,
                Puntos = Normalizar(datos, latitud, longitud)
            };

            // Una lista vacía legítima también se cachea: es información real.
            // Los fallos lanzan excepción antes de llegar aquí y no se cachean.
            _cache.Set(clave, resultado, DuracionCache);

            return resultado;
        }

        // ------------------------------------------------------------
        // Convierte los lugares al DTO común del proyecto.
        // ------------------------------------------------------------
        public async Task<List<MediaItemDto>> BuscarContenidoAsync(
            double latitud, double longitud, string destino, int radioMetros = 10000)
        {
            var resultado = await ObtenerPuntosAsync(
                latitud, longitud, destino, radioMetros);

            return resultado.Puntos.Select(p =>
            {
                string descripcion = $"{p.Categoria} a {FormatearDistancia(p.DistanciaMetros)}.";

                if (!string.IsNullOrWhiteSpace(p.Descripcion))
                {
                    descripcion += $" {p.Descripcion}";
                }

                return new MediaItemDto
                {
                    SchemaVersion = "1.0",
                    ExternalId = $"osm:{p.Id}",
                    Title = p.Nombre,
                    Description = descripcion,
                    Url = p.SitioWeb ?? p.UrlOsm,
                    Category = p.Categoria,
                    Destination = destino,
                    ContentType = "Mapa",
                    Source = resultado.Fuente
                };
            }).ToList();
        }

        // ------------------------------------------------------------
        // Llamada HTTP a Overpass (POST con el parámetro "data").
        // Cualquier fallo se convierte en HttpRequestException para que
        // el fallback sea el mismo que en las demás APIs.
        // ------------------------------------------------------------
        private async Task<OverpassRespuestaDto> ConsultarOverpassAsync(string consulta)
        {
            using var cuerpo = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("data", consulta)
            });

            using var respuesta = await _httpClient.PostAsync("interpreter", cuerpo);

            respuesta.EnsureSuccessStatusCode();

            OverpassRespuestaDto? datos;

            try
            {
                datos = await respuesta.Content.ReadFromJsonAsync<OverpassRespuestaDto>();
            }
            catch (JsonException ex)
            {
                // A veces Overpass devuelve una página de error en vez de JSON.
                throw new HttpRequestException(
                    "Overpass devolvió una respuesta que no es JSON.", ex);
            }

            if (datos == null)
            {
                throw new HttpRequestException("Overpass devolvió una respuesta vacía.");
            }

            // Saturado o con timeout: responde 200, sin elementos y con "remark".
            // No es "no hay lugares cerca": es un fallo y no debe cachearse.
            if (datos.Elements.Count == 0 && !string.IsNullOrWhiteSpace(datos.Remark))
            {
                throw new HttpRequestException(
                    $"Overpass no pudo completar la consulta: {datos.Remark}");
            }

            return datos;
        }

        // ------------------------------------------------------------
        // Consulta Overpass QL: lugares con nombre, dentro del radio.
        // "nwr" busca en nodos, áreas y relaciones a la vez.
        // ------------------------------------------------------------
        private static string ArmarConsulta(double latitud, double longitud, int radio)
        {
            string zona = $"{radio},{latitud.ToString("F5", Cultura)},{longitud.ToString("F5", Cultura)}";

            return "[out:json][timeout:15];("
                + $"nw[\"tourism\"~\"^(viewpoint|attraction|museum|zoo)$\"][\"name\"](around:{zona});"
                + $"nw[\"natural\"~\"^(waterfall|volcano|peak|hot_spring|beach)$\"][\"name\"](around:{zona});"
                + $"nw[\"leisure\"=\"nature_reserve\"][\"name\"](around:{zona});"
                + $"nw[\"boundary\"=\"national_park\"][\"name\"](around:{zona});"
                + ");out center 40;";
        }

        // ------------------------------------------------------------
        // JSON de Overpass -> lista de PuntoInteresDto
        // ------------------------------------------------------------
        private static List<PuntoInteresDto> Normalizar(
            OverpassRespuestaDto datos, double latitudBase, double longitudBase)
        {
            var puntos = new List<PuntoInteresDto>();

            foreach (var elemento in datos.Elements)
            {
                if (elemento.Tags == null)
                    continue;

                string nombre = Etiqueta(elemento.Tags, "name:es")
                    ?? Etiqueta(elemento.Tags, "name")
                    ?? "";

                if (nombre == "")
                    continue;

                // Los nodos traen lat/lon; las áreas traen el centro.
                double? lat = elemento.Lat ?? elemento.Center?.Lat;
                double? lon = elemento.Lon ?? elemento.Center?.Lon;

                if (lat == null || lon == null)
                    continue;

                var tipo = Clasificar(elemento.Tags);

                if (tipo == null)
                    continue;

                string id = $"{elemento.Type}/{elemento.Id}";

                puntos.Add(new PuntoInteresDto
                {
                    Id = id,
                    Nombre = nombre,
                    Categoria = tipo.Value.Categoria,
                    Icono = tipo.Value.Icono,
                    Latitud = lat.Value,
                    Longitud = lon.Value,
                    DistanciaMetros = DistanciaMetros(
                        latitudBase, longitudBase, lat.Value, lon.Value),
                    Descripcion = Etiqueta(elemento.Tags, "description:es")
                        ?? Etiqueta(elemento.Tags, "description"),
                    SitioWeb = UrlSegura(
                        Etiqueta(elemento.Tags, "website")
                        ?? Etiqueta(elemento.Tags, "contact:website")),
                    UrlOsm = $"https://www.openstreetmap.org/{id}"
                });
            }

            // OSM repite un mismo lugar (por ejemplo, el nodo y el área de un
            // parque): dejamos el más cercano de cada nombre + categoría.
            return puntos
                .OrderBy(p => p.DistanciaMetros)
                .GroupBy(p => (p.Nombre.ToLowerInvariant(), p.Categoria))
                .Select(g => g.First())
                .Take(MaxResultados)
                .ToList();
        }

        // ------------------------------------------------------------
        // Etiquetas de OSM -> categoría en español + emoji.
        // Devuelve null si no es un tipo de lugar que nos interese.
        // ------------------------------------------------------------
        private static (string Categoria, string Icono)? Clasificar(
            Dictionary<string, string> tags)
        {
            if (tags.TryGetValue("natural", out var natural))
            {
                switch (natural)
                {
                    case "waterfall": return ("Cascada", "💧");
                    case "volcano": return ("Volcán", "🌋");
                    case "peak": return ("Cima", "⛰️");
                    case "hot_spring": return ("Aguas termales", "♨️");
                    case "beach": return ("Playa", "🏖️");
                }
            }

            if (tags.TryGetValue("tourism", out var turismo))
            {
                switch (turismo)
                {
                    case "viewpoint": return ("Mirador", "🔭");
                    case "attraction": return ("Atractivo", "🎯");
                    case "museum": return ("Museo", "🏛️");
                    case "zoo": return ("Zoológico", "🦜");
                }
            }

            if (tags.TryGetValue("boundary", out var limite) && limite == "national_park")
                return ("Parque nacional", "🌳");

            if (tags.TryGetValue("leisure", out var ocio) && ocio == "nature_reserve")
                return ("Reserva natural", "🌿");

            return null;
        }

        // Lee una etiqueta; null si no existe o está vacía.
        private static string? Etiqueta(Dictionary<string, string> tags, string clave)
        {
            return tags.TryGetValue(clave, out var valor) && !string.IsNullOrWhiteSpace(valor)
                ? valor.Trim()
                : null;
        }

        // Los datos de OSM los edita cualquiera: solo aceptamos http/https
        // para no poner un "javascript:..." dentro de un href.
        private static string? UrlSegura(string? texto)
        {
            return Uri.TryCreate(texto, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                    ? uri.AbsoluteUri
                    : null;
        }

        // Distancia entre dos puntos sobre la Tierra (fórmula de Haversine).
        private static double DistanciaMetros(
            double lat1, double lon1, double lat2, double lon2)
        {
            const double RadioTierra = 6371000;

            double dLat = Radianes(lat2 - lat1);
            double dLon = Radianes(lon2 - lon1);

            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                + Math.Cos(Radianes(lat1)) * Math.Cos(Radianes(lat2))
                * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            return 2 * RadioTierra * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }

        private static double Radianes(double grados) => grados * Math.PI / 180;

        // 850 -> "850 m"; 2430 -> "2.4 km"
        private static string FormatearDistancia(double metros)
        {
            return metros < 1000
                ? string.Format(Cultura, "{0:0} m", metros)
                : string.Format(Cultura, "{0:0.0} km", metros / 1000);
        }
    }
}