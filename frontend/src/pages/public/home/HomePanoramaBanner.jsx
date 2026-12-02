import React from 'react';

export const HomePanoramaBanner = () => {
  return (
    <section className="hp-panorama" aria-label="Chef James Thew signature quote">
      <div className="container" data-reveal>
        <span className="hp-panorama__tag">Haute Cuisine Atelier &middot; Grand Signature</span>
        <blockquote className="hp-panorama__quote">
          &ldquo;Culinary art is the architectural harmony of classical technique, seasonal purity,
          and quiet mastery.&rdquo;
        </blockquote>
        <p className="hp-panorama__author">&mdash; Executive Chef James Thew, The Grand Palace</p>
      </div>
    </section>
  );
};

export default HomePanoramaBanner;
