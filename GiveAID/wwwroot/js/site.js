/* ==========================================================================
   GIVE-AID · interaction & animation layer
   Works on every layout (public, admin, member). Respects reduced-motion.
   ========================================================================== */
(function () {
    'use strict';

    var root = document.documentElement;
    root.classList.add('js');

    var reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    var canHover = window.matchMedia('(hover: hover) and (pointer: fine)').matches;

    /* ------------------------------------------------------------------
       1. Auto-dismiss TempData alerts after 5 seconds (original behaviour)
       ------------------------------------------------------------------ */
    function initAutoDismiss() {
        document.querySelectorAll('.ga-auto-dismiss').forEach(function (el) {
            setTimeout(function () {
                if (window.bootstrap && bootstrap.Alert) {
                    bootstrap.Alert.getOrCreateInstance(el).close();
                }
            }, 5000);
        });
    }

    /* ------------------------------------------------------------------
       2. Loading state on submit (original behaviour, kept intact)
       ------------------------------------------------------------------ */
    function initLoadingForms() {
        document.querySelectorAll('form.ga-loading-form').forEach(function (form) {
            form.addEventListener('submit', function () {
                if (window.jQuery && typeof jQuery(form).valid === 'function' && !jQuery(form).valid()) {
                    return;
                }
                var btn = form.querySelector('button[type="submit"]');
                if (btn && !btn.classList.contains('btn-loading')) {
                    btn.classList.add('btn-loading');
                    var text = btn.getAttribute('data-loading-text') || 'Processing...';
                    btn.innerHTML = '<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>' + text;
                }
            });
        });
    }

    /* ------------------------------------------------------------------
       3. Count-up numbers  <span data-count="1200" data-prefix="$" data-decimals="2">
       ------------------------------------------------------------------ */
    function formatNumber(value, decimals) {
        return value.toLocaleString('en-US', {
            minimumFractionDigits: decimals,
            maximumFractionDigits: decimals
        });
    }

    function animateCount(el) {
        var end = parseFloat(el.getAttribute('data-count')) || 0;
        var prefix = el.getAttribute('data-prefix') || '';
        var suffix = el.getAttribute('data-suffix') || '';
        var decimals = parseInt(el.getAttribute('data-decimals') || '0', 10);

        if (reduceMotion) {
            el.textContent = prefix + formatNumber(end, decimals) + suffix;
            return;
        }

        var duration = 1400;
        var startTime = null;

        function step(ts) {
            if (startTime === null) { startTime = ts; }
            var p = Math.min((ts - startTime) / duration, 1);
            var eased = 1 - Math.pow(1 - p, 3);
            el.textContent = prefix + formatNumber(end * eased, decimals) + suffix;
            if (p < 1) { requestAnimationFrame(step); }
        }
        requestAnimationFrame(step);
    }

    /* ------------------------------------------------------------------
       4. Progress bars fill when they scroll into view
       ------------------------------------------------------------------ */
    function prepareProgress(el) {
        if (reduceMotion) { return; }
        el.setAttribute('data-target', el.style.width || '0%');
        el.style.width = '0%';
    }

    function fillProgress(el) {
        var target = el.getAttribute('data-target');
        if (target) {
            requestAnimationFrame(function () { el.style.width = target; });
        }
    }

    /* ------------------------------------------------------------------
       5. Scroll reveal + the two observers above share one IntersectionObserver
       ------------------------------------------------------------------ */
    function onVisible(el) {
        el.classList.add('is-visible');
        if (el.hasAttribute('data-count')) { animateCount(el); }
        if (el.classList.contains('ga-progress-bar')) { fillProgress(el); }
    }

    function initReveal() {
        var targets = document.querySelectorAll('.reveal, [data-count], .ga-progress-bar');

        document.querySelectorAll('.ga-progress-bar').forEach(prepareProgress);

        if (reduceMotion || !('IntersectionObserver' in window)) {
            targets.forEach(function (el) { onVisible(el); });
            return;
        }

        var io = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    onVisible(entry.target);
                    io.unobserve(entry.target);
                }
            });
        }, { threshold: 0.15, rootMargin: '0px 0px -40px 0px' });

        targets.forEach(function (el) { io.observe(el); });
    }

    /* ------------------------------------------------------------------
       6. Ripple on every button press
       ------------------------------------------------------------------ */
    function initRipple() {
        if (reduceMotion) { return; }
        document.addEventListener('pointerdown', function (e) {
            var btn = e.target.closest && e.target.closest('.btn');
            if (!btn || btn.disabled || btn.classList.contains('btn-loading')) { return; }
            var rect = btn.getBoundingClientRect();
            var ripple = document.createElement('span');
            ripple.className = 'ga-ripple';
            ripple.style.left = (e.clientX - rect.left) + 'px';
            ripple.style.top = (e.clientY - rect.top) + 'px';
            btn.appendChild(ripple);
            setTimeout(function () { ripple.remove(); }, 700);
        });
    }

    /* ------------------------------------------------------------------
       7. Cursor spotlight on cards (desktop only)
       ------------------------------------------------------------------ */
    function initSpotlight() {
        if (!canHover || reduceMotion) { return; }
        document.addEventListener('pointermove', function (e) {
            var card = e.target.closest && e.target.closest('.ga-card, .ga-kpi');
            if (!card) { return; }
            var rect = card.getBoundingClientRect();
            card.style.setProperty('--mx', (e.clientX - rect.left) + 'px');
            card.style.setProperty('--my', (e.clientY - rect.top) + 'px');
        }, { passive: true });
    }

    /* ------------------------------------------------------------------
       8. Magnetic buttons (desktop only): add class .ga-magnetic
       ------------------------------------------------------------------ */
    function initMagnetic() {
        if (!canHover || reduceMotion) { return; }
        document.querySelectorAll('.ga-magnetic').forEach(function (el) {
            el.addEventListener('pointermove', function (e) {
                var rect = el.getBoundingClientRect();
                var x = (e.clientX - rect.left - rect.width / 2) * 0.18;
                var y = (e.clientY - rect.top - rect.height / 2) * 0.18;
                el.style.transform = 'translate(' + x + 'px,' + y + 'px)';
            });
            el.addEventListener('pointerleave', function () {
                el.style.transform = '';
            });
        });
    }

    /* ------------------------------------------------------------------
       9. Scroll: navbar shadow, scroll progress bar, back-to-top button
       ------------------------------------------------------------------ */
    function initScrollUI() {
        var header = document.querySelector('.ga-header');
        var progress = document.querySelector('.ga-scroll-progress');
        var toTop = document.querySelector('.ga-to-top');

        function update() {
            var y = window.scrollY || window.pageYOffset;
            var max = document.documentElement.scrollHeight - window.innerHeight;
            if (header) { header.classList.toggle('is-scrolled', y > 12); }
            if (progress) { progress.style.transform = 'scaleX(' + (max > 0 ? y / max : 0) + ')'; }
            if (toTop) { toTop.classList.toggle('is-visible', y > 600); }
        }

        window.addEventListener('scroll', update, { passive: true });
        update();

        if (toTop) {
            toTop.addEventListener('click', function () {
                window.scrollTo({ top: 0, behavior: reduceMotion ? 'auto' : 'smooth' });
            });
        }
    }

    /* ------------------------------------------------------------------
       10. Member / admin sidebar drawer (mobile)
       ------------------------------------------------------------------ */
    function initSidebar() {
        var sidebar = document.querySelector('.app-sidebar');
        var backdrop = document.querySelector('.app-backdrop');
        if (!sidebar) { return; }

        function setOpen(open) {
            sidebar.classList.toggle('is-open', open);
            if (backdrop) { backdrop.classList.toggle('is-open', open); }
        }

        document.querySelectorAll('[data-sidebar-open]').forEach(function (btn) {
            btn.addEventListener('click', function () { setOpen(true); });
        });
        document.querySelectorAll('[data-sidebar-close]').forEach(function (btn) {
            btn.addEventListener('click', function () { setOpen(false); });
        });
        sidebar.addEventListener('click', function (e) {
            if (e.target.closest('a')) { setOpen(false); }
        });
        document.addEventListener('keydown', function (e) {
            if (e.key === 'Escape') { setOpen(false); }
        });
    }

    /* ------------------------------------------------------------------
       11. Show / hide password  <button data-toggle-password="inputId">
       ------------------------------------------------------------------ */
    function initPasswordToggle() {
        document.querySelectorAll('[data-toggle-password]').forEach(function (btn) {
            btn.addEventListener('click', function () {
                var input = document.getElementById(btn.getAttribute('data-toggle-password'));
                if (!input) { return; }
                var show = input.type === 'password';
                input.type = show ? 'text' : 'password';
                var icon = btn.querySelector('i');
                if (icon) {
                    icon.classList.toggle('fa-eye', !show);
                    icon.classList.toggle('fa-eye-slash', show);
                }
            });
        });
    }

    /* ------------------------------------------------------------------
       Boot
       ------------------------------------------------------------------ */
    function init() {
        initAutoDismiss();
        initLoadingForms();
        initReveal();
        initRipple();
        initSpotlight();
        initMagnetic();
        initScrollUI();
        initSidebar();
        initPasswordToggle();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();
