/* ============================================================
    LUGARES DE INTERÉS EN SQL SERVER
   Proyecto: Explora Costa Rica
   ------------------------------------------------------------
   Qué hace:
     1. Crea la tabla PlacesOfInterest (si no existe).
     2. Pone coordenadas a Guanacaste (zona Tamarindo / Conchal).
     3. Inserta lugares curados para los 10 destinos.
     4. Calcula la distancia de cada lugar al centro del destino.
   Se puede ejecutar varias veces: no duplica datos.
   Nota: las coordenadas de los lugares son aproximadas.
   ============================================================ */

USE ExploraCostaRicaDB;
GO

/* ---------- 1. TABLA ---------- */
IF OBJECT_ID('dbo.PlacesOfInterest', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.PlacesOfInterest (
        PlaceId        INT IDENTITY(1,1) PRIMARY KEY,
        DestinationId  INT NOT NULL
            REFERENCES dbo.Destinations(DestinationId),
        ExternalId     NVARCHAR(60)  NULL,
        Name           NVARCHAR(200) NOT NULL,
        Category       NVARCHAR(50)  NOT NULL,
        Description    NVARCHAR(500) NULL,
        Latitude       DECIMAL(9,6)  NOT NULL,
        Longitude      DECIMAL(9,6)  NOT NULL,
        DistanceMeters INT           NULL,
        Url            NVARCHAR(500) NULL,
        Source         NVARCHAR(50)  NOT NULL DEFAULT 'OpenStreetMap',
        IsActive       BIT           NOT NULL DEFAULT 1,
        SavedAt        DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
    );

    CREATE UNIQUE INDEX UX_Places_Destino_Externo
        ON dbo.PlacesOfInterest (DestinationId, ExternalId)
        WHERE ExternalId IS NOT NULL;
END
GO

/* ---------- 2. COORDENADAS DE GUANACASTE ---------- */
-- Antes estaba sin coordenadas (NULL). Se centra en la costa para que
-- no se repita con Rincón de la Vieja, que ya es otro destino.
UPDATE dbo.Destinations
SET Latitude = 10.3500, Longitude = -85.8200
WHERE Name LIKE 'Guanacaste%';
GO

/* ---------- 3. LUGARES CURADOS ---------- */
-- Patron: se busca el destino con LIKE para ignorar acentos y espacios.
INSERT INTO dbo.PlacesOfInterest
    (DestinationId, ExternalId, Name, Category, Description, Latitude, Longitude, Url, Source)
SELECT d.DestinationId, v.ExternalId, v.Name, v.Category, NULL, v.Lat, v.Lng,
       'https://www.openstreetmap.org/?mlat=' + CONVERT(varchar(20), v.Lat)
         + '&mlon=' + CONVERT(varchar(20), v.Lng)
         + '#map=15/' + CONVERT(varchar(20), v.Lat) + '/' + CONVERT(varchar(20), v.Lng),
       'Datos curados'
FROM (VALUES
 -- Volcán Arenal
 ('%Arenal%','seed:are-1','Volcán Arenal','Volcán',10.4626,-84.7032),
 ('%Arenal%','seed:are-2','Parque Nacional Volcán Arenal','Parque nacional',10.4630,-84.7330),
 ('%Arenal%','seed:are-3','Catarata La Fortuna','Cascada',10.4423,-84.6695),
 ('%Arenal%','seed:are-4','Aguas termales Tabacón','Aguas termales',10.4950,-84.7260),

 -- Monteverde
 ('%Monteverde%','seed:mon-1','Reserva Biológica Bosque Nuboso Monteverde','Reserva natural',10.3010,-84.7950),
 ('%Monteverde%','seed:mon-2','Reserva Santa Elena','Reserva natural',10.3190,-84.7840),
 ('%Monteverde%','seed:mon-3','Puentes colgantes Selvatura','Atractivo',10.3180,-84.8000),

 -- Manuel Antonio
 ('%Manuel Antonio%','seed:man-1','Parque Nacional Manuel Antonio','Parque nacional',9.3920,-84.1370),
 ('%Manuel Antonio%','seed:man-2','Playa Espadilla','Playa',9.3960,-84.1530),
 ('%Manuel Antonio%','seed:man-3','Playa Manuel Antonio','Playa',9.3830,-84.1450),
 ('%Manuel Antonio%','seed:man-4','Mirador Punta Catedral','Mirador',9.3850,-84.1400),

 -- Tortuguero
 ('%Tortuguero%','seed:tor-1','Parque Nacional Tortuguero','Parque nacional',10.5400,-83.5000),
 ('%Tortuguero%','seed:tor-2','Playa Tortuguero','Playa',10.5450,-83.4950),
 ('%Tortuguero%','seed:tor-3','Cerro Tortuguero','Cima',10.5833,-83.5167),

 -- Corcovado
 ('%Corcovado%','seed:cor-1','Parque Nacional Corcovado','Parque nacional',8.5000,-83.5800),
 ('%Corcovado%','seed:cor-2','Estación Sirena','Atractivo',8.4800,-83.5900),
 ('%Corcovado%','seed:cor-3','Playa Carate','Playa',8.4365,-83.4580),

 -- Puerto Viejo
 ('%Puerto Viejo%','seed:pvi-1','Playa Cocles','Playa',9.6410,-82.7330),
 ('%Puerto Viejo%','seed:pvi-2','Playa Negra','Playa',9.6550,-82.7600),
 ('%Puerto Viejo%','seed:pvi-3','Punta Uva','Playa',9.6350,-82.6930),
 ('%Puerto Viejo%','seed:pvi-4','Refugio Gandoca-Manzanillo','Reserva natural',9.6350,-82.6560),

 -- Volcán Poás
 ('%Po_s%','seed:poa-1','Cráter del Volcán Poás','Volcán',10.1980,-84.2330),
 ('%Po_s%','seed:poa-2','Laguna Botos','Atractivo',10.1930,-84.2310),
 ('%Po_s%','seed:poa-3','La Paz Waterfall Gardens','Cascada',10.2060,-84.1670),

 -- Volcán Irazú
 ('%Iraz%','seed:ira-1','Volcán Irazú','Volcán',9.9790,-83.8520),
 ('%Iraz%','seed:ira-2','Ruinas de Cartago','Atractivo',9.8643,-83.9193),
 ('%Iraz%','seed:ira-3','Basílica de Nuestra Señora de los Ángeles','Atractivo',9.8573,-83.9165),
 ('%Iraz%','seed:ira-4','Jardín Botánico Lankester','Atractivo',9.8350,-83.8870),

 -- Rincón de la Vieja
 ('%Rinc_n%','seed:rin-1','Volcán Rincón de la Vieja','Volcán',10.8300,-85.3240),
 ('%Rinc_n%','seed:rin-2','Parque Nacional Rincón de la Vieja','Parque nacional',10.8000,-85.3500),
 ('%Rinc_n%','seed:rin-3','Sendero Las Pailas','Atractivo',10.7830,-85.3460),

 -- Guanacaste
 ('Guanacaste%','seed:gua-1','Playa Tamarindo','Playa',10.2990,-85.8410),
 ('Guanacaste%','seed:gua-2','Playa Grande','Playa',10.3300,-85.8530),
 ('Guanacaste%','seed:gua-3','Parque Nacional Marino Las Baulas','Parque nacional',10.3300,-85.8560),
 ('Guanacaste%','seed:gua-4','Playa Conchal','Playa',10.3920,-85.7960)
) AS v(Patron, ExternalId, Name, Category, Lat, Lng)
CROSS APPLY (
    SELECT TOP 1 DestinationId
    FROM dbo.Destinations
    WHERE Name LIKE v.Patron
    ORDER BY DestinationId
) d
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.PlacesOfInterest p
    WHERE p.DestinationId = d.DestinationId AND p.ExternalId = v.ExternalId);
GO

/* ---------- 4. DISTANCIAS (metros desde el centro del destino) ---------- */
UPDATE p
SET DistanceMeters = CONVERT(int, ROUND(
        geography::Point(CONVERT(float, d.Latitude), CONVERT(float, d.Longitude), 4326)
        .STDistance(geography::Point(CONVERT(float, p.Latitude), CONVERT(float, p.Longitude), 4326)), 0))
FROM dbo.PlacesOfInterest p
JOIN dbo.Destinations d ON d.DestinationId = p.DestinationId
WHERE p.Source = 'Datos curados'
  AND d.Latitude IS NOT NULL AND d.Longitude IS NOT NULL;
GO

/* ---------- 5. VERIFICACIÓN ---------- */
-- Cada destino debe tener 3 o 4 lugares. Si alguno sale en 0,
-- su nombre no coincide con el patrón de arriba.
SELECT d.DestinationId, d.Name, COUNT(p.PlaceId) AS Lugares
FROM dbo.Destinations d
LEFT JOIN dbo.PlacesOfInterest p ON p.DestinationId = d.DestinationId
GROUP BY d.DestinationId, d.Name
ORDER BY d.DestinationId;
GO