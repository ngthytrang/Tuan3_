const storefrontCards = document.querySelectorAll('.movie-card');

if (storefrontCards.length && 'IntersectionObserver' in window &&
    window.matchMedia('(prefers-reduced-motion: no-preference)').matches) {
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
