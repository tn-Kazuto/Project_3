import React from 'react';
import { Link } from 'react-router-dom';

export const HomeWeekendAcademySection = ({ fallbackImage }) => {
  return (
    <section className="hp-section hp-academy" aria-labelledby="weekend-academy-cta">
      <div className="container">
        <div className="hp-academy__grid">
          <div data-reveal>
            <h2 id="weekend-academy-cta" className="hp-title hp-section__title">
              Weekend Culinary Academy
            </h2>
            <p className="hp-lead" style={{ marginTop: '1rem' }}>
              Weekend classes, member recipes, technique videos, talk shows and live masterclasses.
            </p>

            <div className="hp-academy__facts">
              <div>
                <div className="hp-academy__fact-label">Classes</div>
                <div className="hp-academy__fact-value">Every Saturday &amp; Sunday</div>
              </div>
              <div>
                <div className="hp-academy__fact-label">Membership</div>
                <div className="hp-academy__fact-value">$10 monthly or $100 yearly</div>
              </div>
            </div>

            <Link to="/register" className="btn btn-primary px-4">
              Join the membership
            </Link>
          </div>

          <div data-reveal>
            <div className="hp-academy__visual">
              <img
                src="https://images.unsplash.com/photo-1556911220-e15b29be8c8f?auto=format&fit=crop&w=1300&q=85"
                alt="Weekend Culinary Academy masterclass with Chef James Thew"
                loading="lazy"
                width="1300"
                height="900"
                onError={(event) => {
                  event.currentTarget.onerror = null;
                  if (fallbackImage) event.currentTarget.src = fallbackImage;
                }}
              />
            </div>
          </div>
        </div>
      </div>
    </section>
  );
};

export default HomeWeekendAcademySection;
