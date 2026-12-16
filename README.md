# 🍃 Explora Costa Rica

Aplicación web que reúne **naturaleza, cultura, biodiversidad y destinos de Costa Rica** en un solo lugar, combinando una base de datos propia con varias APIs públicas.

Proyecto final del curso **SC-701 Programación Avanzada en Web** — Universidad Fidélitas.

---

## Tecnologías

- ASP.NET Core MVC **.NET 8** + API REST con **Swagger**
- **Entity Framework Core** + **SQL Server**
- Bootstrap 5, CSS propio, Leaflet + OpenStreetMap
- Autenticación con cookies, `IMemoryCache`, `HttpClient` tipado

## Pantallas

| Pantalla | Qué hace |
|---|---|
| **Inicio** | Contenido destacado con filtros por categoría. |
| **Explorar** | Búsqueda en el catálogo + resultados en vivo de YouTube, GBIF, Open Library y Crossref. |
| **Destinos** | Destinos por provincia, detalle de cada destino y **Sorpréndeme** (destino al azar). |
| **Favoritos** | Favoritos por usuario y mapa de favoritos. |
| **Descargas** | Descargar e importar contenido en JSON, con historial. |
| **Dashboard** | Contenido en el formato común v1.0 para compartir con otros grupos. |

## Cómo ejecutarlo

1. **Base de datos:** en SQL Server Management Studio ejecutar
   `ExploraCostaRica_DB_Desde_0.sql` y luego `ScriptSQLAPIS_Update.sql`.
2. **Conexión:** en `appsettings.json` ajustar `ConnectionStrings:ExploraCostaRicaConnection` a la instancia local de SQL Server.
3. **API keys (no se suben a GitHub):**
   ```
   dotnet user-secrets set "Unsplash:AccessKey" "TU_CLAVE" --project ExploraCostaRica.API
   dotnet user-secrets set "GNews:ApiKey" "TU_CLAVE" --project ExploraCostaRica.API
   dotnet user-secrets set "YouTube:ApiKey" "TU_CLAVE" --project ExploraCostaRica.API
   ```
   La Web y la API comparten el mismo `UserSecretsId`, así que basta con guardarlas una vez.
4. Abrir `ExploraCostaRica.sln` en Visual Studio, compilar (Ctrl + Shift + B) y ejecutar (F5).

## Documentación

- [Arquitectura y patrón de APIs](docs/ARQUITECTURA.md)
- [Guion y checklist de la demo](docs/DEMO.md)

![Arquitectura](docs/diagrama-arquitectura.png)
