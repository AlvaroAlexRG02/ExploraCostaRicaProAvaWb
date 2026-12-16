# Arquitectura de Explora Costa Rica

Proyecto final de **SC-701 Programación Avanzada en Web**. Esta guía explica cómo está organizada la solución, cómo viajan los datos y qué reglas sigue el código.

![Diagrama de arquitectura](diagrama-arquitectura.png)

---

## 1. Proyectos de la solución

| Proyecto | Qué contiene | Ejemplos |
|---|---|---|
| **ExploraCostaRica** (Web MVC) | Controllers, Views y archivos estáticos. Es lo que ve la persona usuaria. | `HomeController`, `ExplorarController`, `Views/Shared/_Layout.cshtml`, `wwwroot/css/site.css` |
| **ExploraCostaRica.API** | API REST con Swagger para probar cada integración por separado. | `/api/videos`, `/api/gbif`, `/api/libros`, `/api/papers` |
| **ExploraCostaRica.Services** | Toda la lógica del negocio y las llamadas a APIs externas. | `HomeService`, `ExplorarService`, `YouTubeApiService`, `GbifApiService` |
| **ExploraCostaRica.Data** | Acceso a datos con Entity Framework Core. | `ExploraCostaRicaDbContext` |
| **ExploraCostaRica.Models** | Clases compartidas: entidades, DTOs y ViewModels. | `MediaItemDto`, `ExplorarViewModel`, `VwMediaCatalog` |

Base de datos: **SQL Server**, base `ExploraCostaRicaDB` (script `ExploraCostaRica_DB_Desde_0.sql` + `ScriptSQLAPIS_Update.sql`).

---

## 2. Flujo de una petición

```
Navegador → Controller → Service → Data (EF Core) → SQL Server
                            └────→ HttpClient → API externa → DTO → MediaItemDto
```

**Regla del proyecto:** los Controllers **no** usan el `DbContext` directamente. Siempre llaman a un servicio por medio de su interfaz (inyección de dependencias en `Program.cs`).

> En el cierre se corrigió el último caso que rompía la regla: `HomeController` consultaba el `DbContext` directo. Ahora usa `IHomeService` → `HomeService`.

---

## 3. Patrón para las APIs externas

Todas las integraciones siguen el mismo camino:

```
API externa (JSON propio) → DTO propio → Servicio → MediaItemDto (formato común) → Endpoint / Vista
```

- Cada API tiene su **DTO** (ej. `VideoYouTubeDto`, `OcurrenciaGbifDto`) con solo los campos que usa la app.
- El **servicio** convierte ese DTO a **`MediaItemDto`** (título, descripción, autor, URL, imagen, tipo, fuente, fecha).
- Las vistas solo conocen `MediaItemDto` o un ViewModel. **Ninguna vista lee el JSON de YouTube, GBIF, Crossref, etc.** Por eso se pueden agregar APIs sin rehacer pantallas.

### APIs del proyecto

| # | API | Tipo de contenido | Clave | Caché | Estado |
|---|---|---|---|---|---|
| 1 | Unsplash | Foto | Sí (User Secrets) | — | ✅ Integrada |
| 2 | GNews | Noticia | Sí (User Secrets) | — | ✅ Integrada |
| 3 | iNaturalist | Biodiversidad | No | 30 min | ✅ Integrada |
| 4 | YouTube Data API v3 | Video | Sí (User Secrets) | 6 h | ✅ Integrada |
| 5 | Open-Meteo | Clima | No | — | ⏳ Pendiente (Persona 3) |
| 6 | Open Library | Libro | No | 1 día | ✅ Integrada |
| 7 | Crossref | Paper | No | 1 día | ✅ Integrada |
| 8 | Wikimedia Commons | Cultura / fotos de respaldo | No | 1 día (fotos de Explorar) | ✅ Integrada |
| 9 | OpenStreetMap (Overpass/Nominatim) | Mapa / puntos de interés | No | — | ⏳ Pendiente (Persona 3). El mapa de favoritos ya usa los mapas de OSM con Leaflet. |
| 10 | GBIF | Biodiversidad científica | No | 60 min | ✅ Integrada |

Todas las llamadas usan **HttpClient tipado** con **timeout de 20 segundos**. Si una API falla, Explorar muestra un aviso amable y sigue mostrando el resto de resultados.

---

## 4. Seguridad

- **Login real con cookies** (`AccountController` + `AuthService`). Contraseñas guardadas con `PasswordHasher` (hash, nunca texto plano).
- Favoritos, Descargas e historial de búsqueda usan el **UserId del usuario autenticado** (`User.GetUserId()`).
- **Todos los formularios POST** tienen `[ValidateAntiForgeryToken]`.
- **Ninguna API key está en el repositorio.** Las claves van en *User Secrets* (`dotnet user-secrets`), compartidos entre Web y API.
- `appsettings.json` solo trae la cadena de conexión local, sin contraseñas.

---

## 5. Diseño común (identidad visual)

| Archivo | Qué hace |
|---|---|
| `wwwroot/css/site.css` | Paleta (`--ecr-*`), botones, badges por tipo de contenido, **encabezado común con foto** para todas las pantallas, estados vacíos y páginas de error. |
| `wwwroot/css/layout.css` | Menú superior (opción activa, buscador global, Sorpréndeme) y pie de página con las fuentes de datos. |
| `wwwroot/css/home.css`, `descargas.css`, `explorar.css`, ... | Estilos propios de cada pantalla. Se sacaron de los `<style>` de las vistas. |

- Mismos colores y badges en Inicio, Explorar, Favoritos y Descargas.
- Las imágenes externas tienen **respaldo**: si una foto no carga, se quita y queda un fondo de color. En Explorar se buscan fotos locales o de Wikimedia Commons (con crédito).
- **Responsive**: el menú se vuelve desplegable (☰) en pantallas de menos de 1200 px.

---

## 6. Manejo de errores

- `UseExceptionHandler("/Home/Error")`: error general amigable (fuera de Development).
- `UseStatusCodePagesWithReExecute("/Home/Estado/{0}")`: páginas amigables para **404**, **403**, etc. (`Views/Home/Estado.cshtml`).
- Las llamadas a APIs capturan `HttpRequestException`, `TaskCanceledException` (timeout) y errores de JSON.
