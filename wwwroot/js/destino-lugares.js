// Detalle de destino: mapa (Leaflet + OpenStreetMap) y lugares cercanos.
// Los lugares se piden a /api/puntos-interes, que responde MediaItemDto[].
(function () {
    'use strict';

    var TIMEOUT_MS = 45000;

    var ICONOS = {
        'Cascada': '💧', 'Volcán': '🌋', 'Cima': '⛰️', 'Aguas termales': '♨️',
        'Playa': '🏖️', 'Mirador': '🔭', 'Atractivo': '🎯', 'Museo': '🏛️',
        'Zoológico': '🦜', 'Parque nacional': '🌳', 'Reserva natural': '🌿'
    };

    // ------------------------------------------------------------
    // Mapa del destino
    // ------------------------------------------------------------
    function iniciarMapa() {
        var el = document.getElementById('dest-leaflet');

        if (!el || typeof L === 'undefined') {
            return;
        }

        var lat = parseFloat(el.dataset.lat);
        var lng = parseFloat(el.dataset.lng);

        if (isNaN(lat) || isNaN(lng)) {
            return;
        }

        var mapa = L.map(el, { scrollWheelZoom: false }).setView([lat, lng], 11);

        L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 18,
            attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
        }).addTo(mapa);

        // textContent: el nombre se muestra como texto, nunca como HTML.
        var popup = document.createElement('strong');
        popup.textContent = el.dataset.nombre || 'Destino';

        L.marker([lat, lng]).addTo(mapa).bindPopup(popup);
    }

    // ------------------------------------------------------------
    // Lugares cercanos
    // ------------------------------------------------------------
    function urlSegura(texto) {
        try {
            var url = new URL(texto);
            return (url.protocol === 'http:' || url.protocol === 'https:') ? url.href : null;
        } catch (e) {
            return null;
        }
    }

    function crearLugar(item) {
        var li = document.createElement('li');
        li.className = 'dest-lugar';

        var icono = document.createElement('span');
        icono.className = 'dest-lugar-icono';
        icono.textContent = ICONOS[item.category] || '📍';

        var cuerpo = document.createElement('div');
        cuerpo.className = 'dest-lugar-cuerpo';

        var titulo = document.createElement('strong');
        titulo.textContent = item.title || 'Lugar sin nombre';

        var descripcion = document.createElement('small');
        descripcion.textContent = item.description || '';

        cuerpo.appendChild(titulo);
        cuerpo.appendChild(descripcion);

        var href = urlSegura(item.url);

        if (href) {
            var enlace = document.createElement('a');
            enlace.className = 'dest-link';
            enlace.href = href;
            enlace.target = '_blank';
            enlace.rel = 'noopener';
            enlace.textContent = 'Ver ↗';
            cuerpo.appendChild(enlace);
        }

        li.appendChild(icono);
        li.appendChild(cuerpo);

        return li;
    }

    function iniciarLugares() {
        var seccion = document.getElementById('dest-lugares');

        if (!seccion) {
            return;
        }

        var estado = document.getElementById('dest-lugares-estado');
        var spinner = document.getElementById('dest-lugares-spinner');
        var texto = document.getElementById('dest-lugares-texto');
        var boton = document.getElementById('dest-lugares-reintentar');
        var lista = document.getElementById('dest-lugares-lista');

        function mostrar(mensaje, cargando, conReintento) {
            estado.hidden = false;
            spinner.hidden = !cargando;
            boton.hidden = !conReintento;
            texto.textContent = mensaje;
        }

        async function cargar() {
            lista.replaceChildren();
            mostrar('Buscando lugares cercanos…', true, false);

            var url = seccion.dataset.url
                + '?destinoId=' + encodeURIComponent(seccion.dataset.destinoId)
                + '&radioKm=' + encodeURIComponent(seccion.dataset.radioKm);

            var control = new AbortController();
            var reloj = setTimeout(function () { control.abort(); }, TIMEOUT_MS);

            try {
                var respuesta = await fetch(url, {
                    headers: { 'Accept': 'application/json' },
                    signal: control.signal
                });

                if (!respuesta.ok) {
                    throw new Error('HTTP ' + respuesta.status);
                }

                var datos = await respuesta.json();

                if (!Array.isArray(datos) || datos.length === 0) {
                    mostrar('No encontramos lugares de interés registrados cerca de este destino.',
                        false, false);
                    return;
                }

                datos.forEach(function (item) {
                    lista.appendChild(crearLugar(item));
                });

                estado.hidden = true;
            } catch (error) {
                mostrar('Los lugares cercanos no están disponibles por ahora. '
                    + 'El servicio de mapas no respondió.', false, true);
            } finally {
                clearTimeout(reloj);
            }
        }

        boton.addEventListener('click', cargar);
        cargar();
    }

    iniciarMapa();
    iniciarLugares();
})();