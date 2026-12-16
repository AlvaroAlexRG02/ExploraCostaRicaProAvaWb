(function () {
    "use strict";

    var contenedor = document.getElementById("mapfavMap");
    var origen = document.getElementById("mapfavData");

    if (!contenedor || !origen || typeof L === "undefined") return;

    var destinos = [];

    try {
        destinos = JSON.parse(origen.textContent || "[]");
    } catch (e) {
        destinos = [];
    }

    if (!destinos.length) return;

    // Vista inicial todo Costa Rica
    var mapa = L.map(contenedor).setView([9.75, -83.75], 7);

    L.tileLayer("https://tile.openstreetmap.org/{z}/{x}/{y}.png", {
        maxZoom: 18,
        attribution: "&copy; <a href=\"https://www.openstreetmap.org/copyright\">OpenStreetMap</a> contributors"
    }).addTo(mapa);

    function esHttp(url) {
        return typeof url === "string" && /^https?:\/\//i.test(url);
    }

    // El globo se arma con nodos de texto
    function crearGlobo(d) {
        var raiz = document.createElement("div");
        raiz.className = "mapfav-popup";

        var titulo = document.createElement("h3");
        titulo.textContent = d.nombre;
        raiz.appendChild(titulo);

        var prov = document.createElement("p");
        prov.className = "mapfav-prov";
        prov.textContent = d.provincia;
        raiz.appendChild(prov);

        if (esHttp(d.imagen)) {
            var img = document.createElement("img");
            img.src = d.imagen;
            img.alt = d.nombre;
            img.loading = "lazy";
            img.onerror = function () { img.remove(); };
            raiz.appendChild(img);
        }

        var lista = document.createElement("ul");

        d.favoritos.forEach(function (f) {
            var li = document.createElement("li");

            if (esHttp(f.url)) {
                var a = document.createElement("a");
                a.href = f.url;
                a.target = "_blank";
                a.rel = "noopener noreferrer";
                a.textContent = f.titulo;
                li.appendChild(a);
            } else {
                li.appendChild(document.createTextNode(f.titulo));
            }

            var tipo = document.createElement("span");
            tipo.className = "mapfav-tipo";
            tipo.textContent = " · " + f.tipo;
            li.appendChild(tipo);

            lista.appendChild(li);
        });

        raiz.appendChild(lista);
        return raiz;
    }

    var marcadores = [];

    destinos.forEach(function (d) {
        var icono = L.divIcon({
            className: "",
            html: "<div class=\"mapfav-pin\"><span>" + d.favoritos.length + "</span></div>",
            iconSize: [38, 38],
            iconAnchor: [19, 38],
            popupAnchor: [0, -34]
        });

        var m = L.marker([d.lat, d.lng], { icon: icono, title: d.nombre })
            .addTo(mapa)
            .bindPopup(crearGlobo(d), { maxWidth: 260 });

        m.on("popupopen", function () { marcar(m, true); });
        m.on("popupclose", function () { marcar(m, false); });

        marcadores.push(m);
    });

    function marcar(m, activo) {
        var el = m.getElement();
        var pin = el && el.querySelector(".mapfav-pin");
        if (pin) pin.classList.toggle("is-active", activo);
    }

    // Ajusta el mapa para que se vean todos los destinos
    if (marcadores.length === 1) {
        mapa.setView(marcadores[0].getLatLng(), 10);
    } else {
        mapa.fitBounds(L.featureGroup(marcadores).getBounds().pad(0.25));
    }

    // Botón Sorpréndeme X2 vuela a uno de tus destinos random
    var ultimo = -1;
    var boton = document.getElementById("mapfavSurprise");

    if (boton) {
        boton.addEventListener("click", function () {
            var i;

            do {
                i = Math.floor(Math.random() * marcadores.length);
            } while (marcadores.length > 1 && i === ultimo);

            ultimo = i;

            var m = marcadores[i];
            mapa.flyTo(m.getLatLng(), 10, { duration: 1.2 });
            mapa.once("moveend", function () { m.openPopup(); });
        });
    }
})();
