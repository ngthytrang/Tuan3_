const storefrontCards = document.querySelectorAll('.movie-card');
const allowMotion = window.matchMedia('(prefers-reduced-motion: no-preference)');

if (storefrontCards.length && 'IntersectionObserver' in window &&
    allowMotion.matches) {
    const revealCards = new IntersectionObserver((entries, observer) => {
        for (const entry of entries) {
            if (!entry.isIntersecting) continue;

            entry.target.classList.add('is-arriving');
            entry.target.addEventListener('animationend', () => {
                entry.target.classList.remove('is-arriving');
            }, { once: true });
            observer.unobserve(entry.target);
        }
    }, { threshold: 0.15 });

    storefrontCards.forEach(card => revealCards.observe(card));
}

const hero = document.querySelector('#hero-carousel');

if (hero?.querySelector('.hero-carousel-controls') && window.bootstrap?.Carousel) {
    const carousel = window.bootstrap.Carousel.getOrCreateInstance(hero, { interval: false });
    let rotation;

    function updateRotation() {
        window.clearInterval(rotation);

        if (allowMotion.matches) {
            rotation = window.setInterval(() => {
                if (!hero.matches(':focus-within')) carousel.nextWhenVisible();
            }, 3500);
        }
    }

    allowMotion.addEventListener('change', updateRotation);
    updateRotation();
}
