/* SIGH · Ficha del paciente: vista previa y validación de la foto antes de subirla. */
(function () {
    'use strict';
    var MAX = 2 * 1024 * 1024;
    var TIPOS = ['image/jpeg', 'image/png'];

    function $(sel, ctx) { return (ctx || document).querySelector(sel); }

    function reiniciar(form) {
        var input = $('.pac-file-input', form);
        var marco = $('.pac-foto-marco', form);
        var ayuda = $('.pac-foto-ayuda', form);
        if (input) { input.value = ''; }
        if (marco) { marco.classList.remove('pac-con-preview'); }
        if (ayuda) { ayuda.textContent = ayuda.getAttribute('data-texto'); ayuda.className = 'pac-foto-ayuda'; }
        form.querySelectorAll('.pac-solo-preview').forEach(function (b) { b.classList.add('pac-oculto'); });
        form.querySelectorAll('.pac-sin-preview').forEach(function (b) { b.classList.remove('pac-oculto'); });
    }

    document.addEventListener('change', function (e) {
        if (!e.target.classList || !e.target.classList.contains('pac-file-input')) { return; }
        var input = e.target;
        var form = input.form;
        var archivo = input.files && input.files[0];
        var ayuda = $('.pac-foto-ayuda', form);
        if (!archivo) { reiniciar(form); return; }

        if (TIPOS.indexOf(archivo.type) < 0 || archivo.size > MAX) {
            var msg = TIPOS.indexOf(archivo.type) < 0
                ? 'Solo se permiten imágenes JPG o PNG.'
                : 'La imagen supera los 2 MB.';
            reiniciar(form);
            ayuda.textContent = msg;
            ayuda.className = 'pac-foto-ayuda pac-error';
            return;
        }

        var preview = $('.pac-foto-preview', form);
        if (preview.dataset.url) { URL.revokeObjectURL(preview.dataset.url); }
        preview.dataset.url = URL.createObjectURL(archivo);
        preview.src = preview.dataset.url;
        $('.pac-foto-marco', form).classList.add('pac-con-preview');

        var kb = Math.max(1, Math.round(archivo.size / 1024));
        ayuda.textContent = archivo.name + ' · ' + kb + ' KB';
        ayuda.className = 'pac-foto-ayuda pac-ok';
        form.querySelectorAll('.pac-solo-preview').forEach(function (b) { b.classList.remove('pac-oculto'); });
        form.querySelectorAll('.pac-sin-preview').forEach(function (b) { b.classList.add('pac-oculto'); });
    });

    function modalQuitar(abrir) {
        var m = document.querySelector('.pac-modal-quitar');
        if (!m) { return; }
        m.classList.toggle('pac-oculto', !abrir);
        if (abrir) { var c = m.querySelector('.pac-cerrar-quitar'); if (c) { c.focus(); } }
    }

    document.addEventListener('click', function (e) {
        if (!e.target.closest) { return; }
        var btn = e.target.closest('.pac-cancelar-foto');
        if (btn) { e.preventDefault(); reiniciar(btn.form || btn.closest('form')); return; }
        if (e.target.closest('.pac-abrir-quitar')) { e.preventDefault(); modalQuitar(true); return; }
        if (e.target.closest('.pac-cerrar-quitar')) { e.preventDefault(); modalQuitar(false); return; }
        // clic fuera del cuadro de diálogo
        if (e.target.classList && e.target.classList.contains('pac-modal-quitar')) { modalQuitar(false); }
    });

    document.addEventListener('keydown', function (e) {
        if (e.key === 'Escape') { modalQuitar(false); }
    });
})();
