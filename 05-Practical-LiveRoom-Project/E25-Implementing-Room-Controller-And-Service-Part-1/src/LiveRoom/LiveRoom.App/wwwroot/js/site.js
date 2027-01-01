(function () {
    'use strict';

    var prefersReducedMotion = window.matchMedia &&
        window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    var CDN = {
        gsap: 'https://cdn.jsdelivr.net/npm/gsap@3.12.5/dist/gsap.min.js',
        scrollTrigger: 'https://cdn.jsdelivr.net/npm/gsap@3.12.5/dist/ScrollTrigger.min.js',
        lenis: 'https://cdn.jsdelivr.net/npm/lenis@1.1.20/dist/lenis.min.js'
    };

    function loadScript(src) {
        return new Promise(function (resolve, reject) {
            var script = document.createElement('script');
            script.src = src;
            script.async = true;
            script.onload = resolve;
            script.onerror = reject;
            document.head.appendChild(script);
        });
    }

    function initNavbarScroll() {
        var header = document.querySelector('.site-header');
        if (!header) return;

        var ticking = false;

        function update() {
            ticking = false;
            if (window.scrollY > 8) header.classList.add('is-scrolled');
            else header.classList.remove('is-scrolled');
        }

        function onScroll() {
            if (!ticking) {
                ticking = true;
                requestAnimationFrame(update);
            }
        }

        update();
        window.addEventListener('scroll', onScroll, { passive: true });
    }

    function initScrollProgress() {
        var bar = document.querySelector('.scroll-progress');
        if (!bar) return;

        var scrollRange = 0;
        var ticking = false;

        function measure() {
            var doc = document.documentElement;
            scrollRange = doc.scrollHeight - doc.clientHeight;
        }

        function update() {
            ticking = false;
            var scrollTop = window.scrollY || document.documentElement.scrollTop;
            var progress = scrollRange > 0 ? scrollTop / scrollRange : 0;

            bar.style.transform = 'scaleX(' + progress + ')';
            bar.classList.toggle('is-visible', progress > 0.01);
        }

        function onScroll() {
            if (!ticking) {
                ticking = true;
                requestAnimationFrame(update);
            }
        }

        measure();
        update();

        window.addEventListener('scroll', onScroll, { passive: true });
        window.addEventListener('resize', function () {
            measure();
            onScroll();
        }, { passive: true });
    }

    function initSmoothScrollAndAnimations() {
        if (prefersReducedMotion) return;

        Promise.allSettled([
            loadScript(CDN.gsap),
            loadScript(CDN.scrollTrigger),
            loadScript(CDN.lenis)
        ]).then(function () {
            var gsap = window.gsap;
            var ScrollTrigger = window.ScrollTrigger;
            var Lenis = window.Lenis || window.lenis;

            if (gsap && ScrollTrigger) gsap.registerPlugin(ScrollTrigger);

            if (Lenis) {
                var lenis = new Lenis({
                    duration: 1.2,
                    easing: function (t) {
                        return Math.min(1, 1.001 - Math.pow(2, -10 * t));
                    },
                    smoothWheel: true,
                    wheelMultiplier: 1,
                    touchMultiplier: 1.5
                });

                if (ScrollTrigger) lenis.on('scroll', ScrollTrigger.update);

                if (gsap) {
                    gsap.ticker.add(function (time) {
                        lenis.raf(time * 1000);
                    });
                    gsap.ticker.lagSmoothing(0);
                } else {
                    function raf(time) {
                        lenis.raf(time);
                        requestAnimationFrame(raf);
                    }
                    requestAnimationFrame(raf);
                }
            }

            if (!gsap) return;

            var header = document.querySelector('.site-header');
            if (header) {
                gsap.fromTo(header,
                    { y: -60, opacity: 0 },
                    { y: 0, opacity: 1, duration: 1, ease: 'expo.out', clearProps: 'all' }
                );
            }

            var authCard = document.querySelector('.auth-card');
            if (authCard) {
                gsap.fromTo(authCard,
                    { opacity: 0, y: 30, scale: 0.97 },
                    {
                        opacity: 1, y: 0, scale: 1,
                        duration: 1, ease: 'expo.out',
                        delay: 0.15, clearProps: 'transform,opacity'
                    }
                );

                var authParts = authCard.querySelectorAll(
                    '.auth-icon, .auth-eyebrow, .auth-title, .auth-subtitle, ' +
                    '.form-field, .form-check, .auth-form > .btn, .auth-footer'
                );

                if (authParts.length) {
                    gsap.fromTo(authParts,
                        { opacity: 0, y: 16 },
                        {
                            opacity: 1, y: 0,
                            duration: 0.7,
                            ease: 'expo.out',
                            stagger: 0.06,
                            delay: 0.35,
                            clearProps: 'transform,opacity'
                        }
                    );
                }
            }

            var pageHeader = document.querySelector('.page-header');
            if (pageHeader) {
                gsap.fromTo(pageHeader,
                    { opacity: 0, y: 20 },
                    {
                        opacity: 1, y: 0, duration: 0.8, ease: 'expo.out',
                        delay: 0.05, clearProps: 'transform,opacity'
                    }
                );
            }

            var roomCards = document.querySelectorAll('.room-card');
            if (roomCards.length) {
                gsap.fromTo(roomCards,
                    { opacity: 0, y: 30 },
                    {
                        opacity: 1, y: 0, duration: 0.9, ease: 'expo.out',
                        stagger: 0.07, delay: 0.15, clearProps: 'transform,opacity'
                    }
                );
            }

            var emptyState = document.querySelector('.empty-state');
            if (emptyState) {
                gsap.fromTo(emptyState,
                    { opacity: 0, y: 30, scale: 0.97 },
                    {
                        opacity: 1, y: 0, scale: 1, duration: 1, ease: 'expo.out',
                        delay: 0.15, clearProps: 'transform,opacity'
                    }
                );
            }

            var pageCard = document.querySelector('.page-card');
            if (pageCard) {
                gsap.fromTo(pageCard,
                    { opacity: 0, y: 30, scale: 0.97 },
                    {
                        opacity: 1, y: 0, scale: 1,
                        duration: 1, ease: 'expo.out',
                        delay: 0.15, clearProps: 'transform,opacity'
                    }
                );

                var pageCardParts = pageCard.querySelectorAll(
                    '.page-card-head, .auth-icon, .page-card-title, .page-card-subtitle, ' +
                    '.form-field, .form-check, .form-actions, .details-list, ' +
                    '.details-actions, .link-input-row, .created-icon, .danger-icon, ' +
                    '.workspace-icon, .workspace-note, .alert, .join-notice'
                );

                if (pageCardParts.length) {
                    gsap.fromTo(pageCardParts,
                        { opacity: 0, y: 16 },
                        {
                            opacity: 1, y: 0,
                            duration: 0.7,
                            ease: 'expo.out',
                            stagger: 0.05,
                            delay: 0.35,
                            clearProps: 'transform,opacity'
                        }
                    );
                }
            }

            var errorCode = document.querySelector('.error-code');
            if (errorCode) {
                gsap.fromTo(errorCode,
                    { opacity: 0, y: 40, scale: 0.9 },
                    {
                        opacity: 1, y: 0, scale: 1, duration: 1.2, ease: 'expo.out',
                        clearProps: 'transform,opacity'
                    }
                );

                var errorRest = document.querySelectorAll(
                    '.error-title, .error-message, .error-shell .btn'
                );
                gsap.fromTo(errorRest,
                    { opacity: 0, y: 20 },
                    {
                        opacity: 1, y: 0,
                        duration: 0.8,
                        ease: 'expo.out',
                        stagger: 0.1,
                        delay: 0.25,
                        clearProps: 'transform,opacity'
                    }
                );
            }

            var footer = document.querySelector('.site-footer');
            if (footer && ScrollTrigger) {
                gsap.fromTo(footer,
                    { opacity: 0, y: 30 },
                    {
                        scrollTrigger: { trigger: footer, start: 'top 92%', once: true },
                        opacity: 1, y: 0,
                        duration: 0.9,
                        ease: 'expo.out',
                        clearProps: 'transform,opacity'
                    }
                );
            }

            if (ScrollTrigger) ScrollTrigger.refresh();
        }).catch(function (err) {
            console.warn('Animation libraries failed to load:', err);
        });
    }

    function init() {
        initNavbarScroll();
        initScrollProgress();
        initSmoothScrollAndAnimations();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }
})();