// =============================================================
//  Kahve Durağı — site.js
//  Küçük yardımcılar. Sayfaların çalışması JavaScript'e bağlı değildir;
//  her işlem sunucu tarafında (form POST) da çalışır.
// =============================================================

(function () {
    'use strict';

    // ---- 1) Silme işlemlerinde onay isteme -------------------------------
    document.querySelectorAll('[data-confirm]').forEach(function (form) {
        form.addEventListener('submit', function (e) {
            var message = form.getAttribute('data-confirm');
            if (!window.confirm(message)) {
                e.preventDefault();
            }
        });
    });

    // ---- 2) Adet değişince sepeti otomatik güncelle ----------------------
    document.querySelectorAll('[data-autosubmit]').forEach(function (input) {
        input.addEventListener('change', function () {
            var form = input.closest('form');
            if (form) form.submit();
        });
    });

    // ---- 3) Ürün formu: çizim önizlemesi --------------------------------
    var illusSelect = document.getElementById('Illustration');
    var illusPreview = document.getElementById('illusPreview');
    if (illusSelect && illusPreview) {
        illusSelect.addEventListener('change', function () {
            var base = illusSelect.getAttribute('data-illus-base') || '/img/products/';
            illusPreview.src = base + illusSelect.value + '.svg';
        });
    }

    // ---- 4) Mutfak ekranı: otomatik yenileme ----------------------------
    var autoRefresh = document.getElementById('autoRefresh');
    if (autoRefresh) {
        var STORAGE_KEY = 'kd-kitchen-autorefresh';
        var timer = null;

        function start() {
            stop();
            timer = window.setTimeout(function () {
                window.location.reload();
            }, 10000); // 10 saniye
        }

        function stop() {
            if (timer) {
                window.clearTimeout(timer);
                timer = null;
            }
        }

        // Tercihi hatırla (tarayıcı desteklemiyorsa sessizce devam et)
        try {
            if (window.localStorage.getItem(STORAGE_KEY) === '1') {
                autoRefresh.checked = true;
            }
        } catch (err) { /* yoksay */ }

        autoRefresh.addEventListener('change', function () {
            try {
                window.localStorage.setItem(STORAGE_KEY, autoRefresh.checked ? '1' : '0');
            } catch (err) { /* yoksay */ }

            if (autoRefresh.checked) { start(); } else { stop(); }
        });

        if (autoRefresh.checked) start();
    }

    // ---- 5) Bildirimleri bir süre sonra soldur --------------------------
    window.setTimeout(function () {
        document.querySelectorAll('.alert').forEach(function (el) {
            el.style.transition = 'opacity .5s ease';
            el.style.opacity = '0';
            window.setTimeout(function () { el.remove(); }, 500);
        });
    }, 6000);

})();
