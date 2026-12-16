using ExploraCostaRica.Data;
using ExploraCostaRica.Services;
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

// Servicio de Explorar y Búsqueda
builder.Services.AddScoped<IExplorarService, ExplorarService>();

// Servicio de Descargas
// Consultas, generación de JSON, registro de descargas
// y administración del historial.
builder.Services.AddScoped<IDescargasService, DescargasService>();

// Servicio de Destinos y Sorpréndeme
// Lista de destinos, detalle y selección aleatoria real.
builder.Services.AddScoped<IDestinationService, DestinationService>();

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
            "ExploraCostaRica/1.0");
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
// AUTORIZACIÓN
// ============================================================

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