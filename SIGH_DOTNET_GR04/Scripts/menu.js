/* SIGH · Menú dinámico superior: control de despliegue por hover, clic y teclado.
   Mantiene el submenú estable al recorrer las opciones y lo cierra limpiamente al salir. */
(function () {
    'use strict';

    var nav = document.querySelector('.menu-sigh');
    if (!nav) { return; }

    var grupos = Array.prototype.slice.call(nav.querySelectorAll('.menu-grupo'));
    var temporizadores = new WeakMap();
    var RETRASO_CIERRE_MS = 160;

    function cancelarCierre(grupo) {
        var id = temporizadores.get(grupo);
        if (id) {
            clearTimeout(id);
            temporizadores.delete(grupo);
        }
    }

    function abrir(grupo) {
        cancelarCierre(grupo);
        grupos.forEach(function (otro) {
            if (otro !== grupo) { cerrar(otro, true); }
        });
        grupo.classList.add('open');
        var btn = grupo.querySelector('.menu-titulo');
        if (btn) { btn.setAttribute('aria-expanded', 'true'); }
    }

    function cerrar(grupo, inmediato) {
        cancelarCierre(grupo);
        var ejecutar = function () {
            grupo.classList.remove('open');
            delete grupo.dataset.viaClick;
            var btn = grupo.querySelector('.menu-titulo');
            if (btn) { btn.setAttribute('aria-expanded', 'false'); }
        };
        if (inmediato) {
            ejecutar();
        } else {
            temporizadores.set(grupo, setTimeout(ejecutar, RETRASO_CIERRE_MS));
        }
    }

    function cerrarTodos() {
        grupos.forEach(function (g) { cerrar(g, true); });
    }

    grupos.forEach(function (grupo) {
        var btn = grupo.querySelector('.menu-titulo');

        grupo.addEventListener('mouseenter', function () {
            abrir(grupo);
        });

        grupo.addEventListener('mouseleave', function () {
            cerrar(grupo, false);
        });

        if (btn) {
            btn.addEventListener('click', function (e) {
                e.preventDefault();
                e.stopPropagation();
                if (grupo.classList.contains('open') && grupo.dataset.viaClick === 'true') {
                    cerrar(grupo, true);
                    btn.blur();
                } else {
                    abrir(grupo);
                    grupo.dataset.viaClick = 'true';
                }
            });
        }

        // Al elegir una opción (incluidos reportes PDF en pestaña nueva), cerrar el desplegable.
        grupo.querySelectorAll('.menu-opcion').forEach(function (link) {
            link.addEventListener('click', function () {
                cerrarTodos();
            });
        });
    });

    document.addEventListener('click', function (e) {
        if (!nav.contains(e.target)) {
            cerrarTodos();
        }
    });

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') {
            cerrarTodos();
            if (document.activeElement && nav.contains(document.activeElement)) {
                document.activeElement.blur();
            }
        }
    });

    window.addEventListener('blur', cerrarTodos);
})();
