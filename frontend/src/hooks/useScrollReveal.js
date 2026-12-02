import { useEffect } from 'react';

/**
 * Reveals elements marked with [data-reveal] as they enter the viewport.
 * Re-runs when `revision` changes so asynchronously loaded cards are observed.
 * Degrades gracefully: without IntersectionObserver nothing is hidden.
 */
export const useScrollReveal = (revision = 0) => {
  useEffect(() => {
    if (typeof window === 'undefined' || typeof IntersectionObserver === 'undefined') {
      return undefined;
    }

    const root = document.documentElement;
    const pending = Array.from(document.querySelectorAll('[data-reveal]:not(.is-revealed)'));
    if (pending.length === 0) {
      return undefined;
    }

    root.classList.add('hp-reveal-ready');

    const reduceMotion = typeof window.matchMedia === 'function'
      && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    if (reduceMotion) {
      pending.forEach((node) => node.classList.add('is-revealed'));
      return undefined;
    }

    const observer = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            entry.target.classList.add('is-revealed');
            observer.unobserve(entry.target);
          }
        });
      },
      { threshold: 0.12, rootMargin: '0px 0px -40px 0px' },
    );

    pending.forEach((node) => observer.observe(node));
    return () => observer.disconnect();
  }, [revision]);
};

export default useScrollReveal;
