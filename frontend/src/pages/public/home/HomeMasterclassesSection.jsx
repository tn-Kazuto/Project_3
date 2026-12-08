import React from 'react';

const MASTERCLASS_ROWS = [
  {
    index: 'I.',
    title: 'Weekend Schedule & Tasting Sessions',
    description: 'Curriculum tasting sessions (10:00 AM – 3:00 PM) with 5-course tasting menu preparation',
    badge: '10 AM - 3 PM',
  },
  {
    index: 'II.',
    title: 'Four Fundamental Culinary Pillars',
    description: 'Focus on Italian Pastas, Gourmet Meats & Fresh Juice Blends, and Seasonal Plant-Forward Gastronomy',
    badge: 'CURRICULUM',
  },
  {
    index: 'III.',
    title: 'Intimate Atelier Setting',
    description: 'Small groups (max 12 seats) for personalized mentorship directly from Chef James Thew',
    badge: 'MAX 12 SEATS',
  },
];

export const HomeMasterclassesSection = ({ fallbackImage }) => {
  return (
    <section className="hp-section hp-section--taupe hp-section--compact-bottom field-taupe" aria-labelledby="home-masterclasses">
      <div className="container">
        <div className="hp-masterclasses__grid">
          <div className="hp-masterclasses__intro" data-reveal>
            <div className="roman-numeral mb-2">II &middot; MASTERCLASSES</div>
            <h2 id="home-masterclasses" className="hp-title hp-section__title">
              Masterclasses &amp; Tasting Atelier
            </h2>
            <p className="hp-lead" style={{ marginTop: '1rem' }}>
              Intensive in-person workshops curated for epicurean enthusiasts, aspiring chefs, and
              passionate home cooks.
            </p>

            <div className="hp-masterclasses__note">
              <span className="hp-masterclasses__note-label">Exclusive Member Privilege</span>
              <p>
                Free booking inquiries and prioritized registration available for registered members!
              </p>
            </div>

          </div>

          <div className="hp-masterclasses__rows" data-reveal>
            {MASTERCLASS_ROWS.map((row) => (
              <div className="ruled-row hp-ruled-row" key={row.title}>
                <div className="d-flex align-items-start gap-3">
                  <span className="hp-ruled-row__index">{row.index}</span>
                  <div>
                    <h3 className="hp-ruled-row__title">{row.title}</h3>
                    <p className="hp-ruled-row__desc">{row.description}</p>
                  </div>
                </div>
                <span className="badge bg-light text-dark font-monospace">{row.badge}</span>
              </div>
            ))}

            <div className="hp-masterclasses__visual">
              <img
                src="https://images.unsplash.com/photo-1556910103-1c02745aae4d?auto=format&fit=crop&w=800&q=80"
                alt="Live culinary masterclass at the Grand Palace studio kitchen"
                loading="lazy"
                width="800"
                height="200"
                onError={(event) => {
                  event.currentTarget.onerror = null;
                  if (fallbackImage) event.currentTarget.src = fallbackImage;
                }}
              />
              <div className="hp-masterclasses__visual-caption">
                The Grand Palace &middot; Studio Kitchen
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>
  );
};

export default HomeMasterclassesSection;
