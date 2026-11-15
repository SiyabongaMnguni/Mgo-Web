(function () {
    'use strict';

    // ---------- Hero slider (auto-plays, pauses on hover / hidden tab) ----------
    var hero = document.getElementById('hero');
    if (hero) {
        var slides = hero.querySelectorAll('.hero-slide');
        var dotsEl = document.getElementById('heroDots');
        var current = 0, timer = null, DELAY = 6500;

        if (slides.length > 1 && dotsEl) {
            for (var i = 0; i < slides.length; i++) {
                (function (n) {
                    var b = document.createElement('button');
                    b.type = 'button';
                    b.className = 'hero-dot' + (n === 0 ? ' active' : '');
                    b.setAttribute('aria-label', 'Show slide ' + (n + 1));
                    b.addEventListener('click', function () { go(n); restart(); });
                    dotsEl.appendChild(b);
                })(i);
            }

            var go = function (n) {
                var dots = dotsEl.children;
                slides[current].classList.remove('active');
                dots[current].classList.remove('active');
                current = (n + slides.length) % slides.length;
                slides[current].classList.add('active');
                dots[current].classList.add('active');
            };
            var start = function () { timer = setInterval(function () { go(current + 1); }, DELAY); };
            var restart = function () { clearInterval(timer); start(); };

            hero.addEventListener('mouseenter', function () { clearInterval(timer); });
            hero.addEventListener('mouseleave', start);
            document.addEventListener('visibilitychange', function () {
                if (document.hidden) clearInterval(timer); else restart();
            });
            start();
        }
    }

    // ---------- Scroll reveal ----------
    var targets = document.querySelectorAll(
        '.service-card, .policy-card, .trust-item, .dashboard-card, .policies-header, .services > h2');
    if (!('IntersectionObserver' in window) || !targets.length) return;

    var io = new IntersectionObserver(function (entries) {
        entries.forEach(function (e) {
            if (e.isIntersecting) { e.target.classList.add('in'); io.unobserve(e.target); }
        });
    }, { threshold: 0.12 });

    targets.forEach(function (el) { el.classList.add('reveal'); io.observe(el); });
})();
