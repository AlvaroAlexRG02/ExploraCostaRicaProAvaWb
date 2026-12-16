# Demo final — Explora Costa Rica

Recorrido de **3 a 5 minutos** y lista de verificación antes de presentar.

---

## 1. Checklist antes de la demo

**Un día antes**

- [ ] `main` actualizado (`git pull`) y la solución compila con **0 errores** (Ctrl + Shift + B).
- [ ] La base `ExploraCostaRicaDB` existe y tiene datos (scripts `ExploraCostaRica_DB_Desde_0.sql` y `ScriptSQLAPIS_Update.sql`).
- [ ] La cadena de conexión de `appsettings.json` apunta a **tu** instancia de SQL Server.
- [ ] Las API keys están en User Secrets (Unsplash, GNews, YouTube). Revisar con:
      `dotnet user-secrets list --project ExploraCostaRica.API`
- [ ] Hay un usuario creado para la demo (o registrarlo en **Iniciar sesión → Regístrate**).

**Media hora antes**

- [ ] Hay internet (las APIs externas lo necesitan).
- [ ] Abrir la app (F5) y dejar listas estas pestañas:
  1. Inicio
  2. Swagger de la API (`/swagger`)
- [ ] Hacer una búsqueda de prueba en Explorar ("Monteverde"), así queda en caché y la demo carga rápido.
- [ ] Cerrar sesión para mostrar el login en vivo.

---

## 2. Guion de la demo (3–5 min)

| Tiempo | Pantalla | Qué mostrar | Qué decir |
|---|---|---|---|
| 0:00 | **Inicio** | Encabezado con foto, filtros por categoría, tarjetas con colores por tipo. | "Explora Costa Rica reúne naturaleza, cultura y biodiversidad del país en un solo lugar." |
| 0:30 | **Login** | Iniciar sesión con el usuario de la demo. | "Hay registro e inicio de sesión reales con cookies; las contraseñas se guardan con hash." |
| 0:50 | **Explorar** | Buscar **"Monteverde"**. Mostrar tarjetas locales + **en vivo** de YouTube, GBIF, Open Library y Crossref. Filtrar por **Video** y luego por **Biodiversidad**. | "Una búsqueda consulta varias APIs a la vez. Todas se convierten al mismo formato, `MediaItemDto`, por eso se ven igual." |
| 1:50 | **Favoritos** | Marcar ♡ en una tarjeta y abrir **Favoritos**. Mostrar las pestañas y el **mapa** (Sorpréndeme X2). | "Los favoritos son de cada usuario. El mapa usa OpenStreetMap." |
| 2:30 | **Destinos / Sorpréndeme** | Abrir un destino y luego **🎲 Sorpréndeme** desde el menú. | "Cada destino junta su contenido y su biodiversidad. Sorpréndeme elige uno al azar." |
| 3:00 | **Descargas** | Descargar un contenido en JSON. | "Se puede descargar o importar contenido en JSON, y queda el historial del usuario." |
| 3:30 | **Swagger** | Probar `GET /api/videos?busqueda=Arenal` y `GET /api/gbif?busqueda=Arenal`. | "Cada API también tiene su endpoint propio, documentado en Swagger." |
| 4:00 | **Cierre** | Mostrar el diagrama (`docs/diagrama-arquitectura.png`). | "La arquitectura es Controller → Service → Data. Las APIs tienen caché, timeout y manejo de errores, y ninguna clave está en el repositorio." |

**Plan B:** si una API externa no responde, Explorar muestra un aviso y sigue mostrando el resto. Se puede decir: "si una fuente falla, la app no se cae; avisa y continúa".

---

## 3. Definición de terminado (estado actual)

- [x] Las APIs siguen el mismo patrón DTO → Service → MediaItemDto → endpoint → Web.
- [x] Registro, login y logout reales; ya no se usa el usuario demo.
- [x] Favoritos, Descargas e historial de búsqueda pertenecen al usuario autenticado.
- [x] Inicio, Explorar, Destinos, Favoritos, Descargas y Sorpréndeme comparten identidad visual.
- [x] Las imágenes tienen respaldo cuando no cargan.
- [x] Las llamadas externas tienen timeout y manejo de error (la mayoría también caché).
- [x] La interfaz se adapta a computadora y celular.
- [x] No hay API keys ni contraseñas en el repositorio.
- [x] Swagger permite demostrar las integraciones principales.
- [x] La solución compila con 0 errores.
- [x] Existe una demo de 3–5 minutos con recorrido definido.
- [ ] Las 10 APIs integradas: faltan **API 5 Open-Meteo** y **API 9 OpenStreetMap Overpass** (Persona 3).
