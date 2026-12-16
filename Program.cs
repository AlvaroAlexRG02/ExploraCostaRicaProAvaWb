using ExploraCostaRica.Data;
using ExploraCostaRica.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// SERVICIOS MVC
// ============================================================

builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// ============================================================
// CONEXIÓN A SQL SERVER
// ============================================================

builder.Services.AddDbContext<ExploraCostaRicaDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "ExploraCostaRicaConnection"
        )
    )
);


// ============================================================
// SERVICIOS DE LA APLICACIÓN
// ============================================================

// Servicio de la página de Inicio
// HomeController ya no usa el DbContext directo: pasa por aquí.
builder.Services.AddScoped<IHomeService, HomeService>();

// Servicio de Explorar y Búsqueda
builder.Services.AddScoped<IExplorarService, ExplorarService>();

// Servicio de Descargas
// Consultas, generación de JSON, registro de descargas
// y administración del historial.
builder.Services.AddScoped<IDescargasService, DescargasService>();

// Servicio de Destinos y Sorpréndeme
// Lista de destinos, detalle y selección aleatoria real.
builder.Services.AddScoped<IDestinationService, DestinationService>();

// Servicio de Favoritos
// Agrega, elimina, consulta y administra los favoritos del usuario.
builder.Services.AddScoped<IFavoritosService, FavoritosService>();


builder.Services.AddScoped<IAuthService, AuthService>();

// Elemento sorpresa: mapa con los destinos de los favoritos.
builder.Services.AddScoped<IMapaFavoritosService, MapaFavoritosService>();

// Servicios del Dashboard (formato JSON común v1.0)
// Dashboard: consulta, importa y exporta Sources / SourceItems.
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Sincronizar: convierte GNews, Unsplash e iNaturalist al formato común.
builder.Services.AddScoped<IDashboardSyncService, DashboardSyncService>();


// ============================================================
// AUTENTICACIÓN POR COOKIE (tabla Users)
// ============================================================

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "ExploraCostaRica.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;


        options.Events.OnRedirectToLogin = context =>
        {
            var ruta = context.Request.Path;

            bool esAjax =
                ruta.StartsWithSegments("/Favoritos/Ids") ||
                (HttpMethods.IsPost(context.Request.Method) &&
                 ruta.StartsWithSegments("/Favoritos"));

            if (esAjax)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
    });


// ============================================================
// API EXTERNA: GNEWS
// ============================================================

builder.Services.AddHttpClient<INoticiasApiService, NoticiasApiService>(
    client =>
    {
        client.Timeout = TimeSpan.FromSeconds(20);

        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "ExploraCostaRica/1.0"
        );
    }
);


// ============================================================
// API EXTERNA: UNSPLASH (FOTOGRAFÍAS)
// ============================================================

builder.Services.AddHttpClient<IFotografiasApiService, FotografiasApiService>(
    client =>
    {
        client.Timeout = TimeSpan.FromSeconds(20);
    }
);


// ============================================================
// API EXTERNA: INATURALIST (BIODIVERSIDAD)
// ============================================================

builder.Services.AddMemoryCache();

builder.Services.AddHttpClient<IBiodiversidadApiService, BiodiversidadApiService>(
    client =>
    {
        client.Timeout = TimeSpan.FromSeconds(20);

        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "ExploraCostaRica/1.0"
        );
    }
);


// ============================================================
// API EXTERNA: WIKIMEDIA COMMONS (CULTURA)
// ============================================================

builder.Services.AddHttpClient<IWikimediaApiService, WikimediaApiService>(
    client =>
    {
        client.Timeout = TimeSpan.FromSeconds(20);

        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "ExploraCostaRica/1.0 (proyecto academico SC-701)"
        );
    }
);


// ============================================================
// API EXTERNA: YOUTUBE (VIDEOS) - API 4
// ============================================================

// La API Key se lee de User Secrets ("YouTube:ApiKey").
// Usa la caché en memoria (AddMemoryCache) para no gastar cuota.
builder.Services.AddHttpClient<IYouTubeApiService, YouTubeApiService>(
    client =>
    {
        client.Timeout = TimeSpan.FromSeconds(20);
    }
);


// ============================================================
// API EXTERNA: GBIF (BIODIVERSIDAD CIENTÍFICA) - API 10
// ============================================================

// No requiere API Key.
builder.Services.AddHttpClient<IGbifApiService, GbifApiService>(
    client =>
    {
        client.Timeout = TimeSpan.FromSeconds(20);

        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "ExploraCostaRica/1.0 (proyecto academico SC-701)"
        );
    }
);


// ============================================================
// API EXTERNA: OPEN LIBRARY (LIBROS) - API 6
// ============================================================

// No requiere API Key. Open Library pide un User-Agent que
// identifique la aplicación y uso de bajo volumen (hay caché).
builder.Services.AddHttpClient<IOpenLibraryApiService, OpenLibraryApiService>(
    client =>
    {
        client.Timeout = TimeSpan.FromSeconds(20);

        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "ExploraCostaRica/1.0 (proyecto academico SC-701)"
        );
    }
);


// ============================================================
// API EXTERNA: CROSSREF (PAPERS) - API 7
// ============================================================

// No requiere API Key. Modo "polite": User-Agent + correo
// opcional en User Secrets ("Crossref:Mailto").
builder.Services.AddHttpClient<ICrossrefApiService, CrossrefApiService>(
    client =>
    {
        client.Timeout = TimeSpan.FromSeconds(20);

        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "ExploraCostaRica/1.0 (proyecto academico SC-701)"
        );
    }
);
// ============================================================
// API EXTERNA: OPEN-METEO (CLIMA)
// ============================================================
// Sin API key. La URL y el timeout vienen de appsettings.json.

string urlOpenMeteo = builder.Configuration["OpenMeteo:BaseUrl"]
    ?? throw new InvalidOperationException(
        "Falta OpenMeteo:BaseUrl en appsettings.json");

int timeoutOpenMeteo = builder.Configuration.GetValue("OpenMeteo:TimeoutSeconds", 15);

builder.Services.AddHttpClient<IClimaApiService, ClimaApiService>(
    client =>
    {
        client.BaseAddress = new Uri(urlOpenMeteo);
        client.Timeout = TimeSpan.FromSeconds(timeoutOpenMeteo);
        client.DefaultRequestHeaders.UserAgent.ParseAdd("ExploraCostaRica/1.0");
    }
);


// ============================================================
// API EXTERNA: OPENSTREETMAP / OVERPASS (PUNTOS DE INTERÉS)
// ============================================================
// Sin API key, pero OSM exige un User-Agent que identifique
// el proyecto y cómo contactarlo.

string urlOverpass = builder.Configuration["Overpass:BaseUrl"]
    ?? throw new InvalidOperationException(
        "Falta Overpass:BaseUrl en appsettings.json");

int timeoutOverpass = builder.Configuration.GetValue("Overpass:TimeoutSeconds", 30);

string contactoOsm = builder.Configuration["ApiContacto:Email"] ?? "";

string userAgentOsm = string.IsNullOrWhiteSpace(contactoOsm)
    ? "ExploraCostaRica/1.0"
    : $"ExploraCostaRica/1.0 ({contactoOsm})";

builder.Services.AddHttpClient<IPuntosInteresApiService, PuntosInteresApiService>(
    client =>
    {
        client.BaseAddress = new Uri(urlOverpass);
        client.Timeout = TimeSpan.FromSeconds(timeoutOverpass);
        client.DefaultRequestHeaders.UserAgent.ParseAdd(userAgentOsm);
    }
);

// ============================================================
// CREAR LA APLICACIÓN
// ============================================================

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


// ============================================================
// CONFIGURACIÓN DEL PIPELINE HTTP
// ============================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


// ============================================================
// PÁGINAS DE ERROR AMIGABLES (404, 403...)
// ============================================================
// Si alguien entra a una dirección que no existe, en vez de la
// página en blanco del navegador se muestra Views/Home/Estado.

app.UseStatusCodePagesWithReExecute("/Home/Estado/{0}");


// ============================================================
// HTTPS
// ============================================================

app.UseHttpsRedirection();


// ============================================================
// ARCHIVOS ESTÁTICOS
// ============================================================

app.UseStaticFiles();


// ============================================================
// ENRUTAMIENTO
// ============================================================

app.UseRouting();


// ============================================================
// AUTENTICACIÓN Y AUTORIZACIÓN
// (Authentication siempre antes de Authorization)
// ============================================================

app.UseAuthentication();

app.UseAuthorization();


// ============================================================
// RUTA MVC PRINCIPAL
// ============================================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


// ============================================================
// EJECUTAR LA APLICACIÓN
// ============================================================

app.Run();