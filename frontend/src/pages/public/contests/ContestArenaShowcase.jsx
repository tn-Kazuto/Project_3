import React, { useState } from 'react';
import { Link } from 'react-router-dom';

const JURY_PILLARS = [
  { label: 'Technique & Culinary Precision', weight: 40 },
  { label: 'Flavor Balance & Seasoning Architecture', weight: 30 },
  { label: 'Originality & Atelier Presentation', weight: 20 },
  { label: 'Live Community Vote Resonance', weight: 10 },
];

const ARENA_STEPS = [
  {
    step: 'STEP I',
    title: 'Choose Your Arena',
    detail: 'Pick an open Recipe or Kitchen Tip challenge. Both VIP Members and Guests compete free of charge.',
  },
  {
    step: 'STEP II',
    title: 'Submit Dossier',
    detail: 'Detail your mise-en-place, method, or pro kitchen technique directly to the review atelier.',
  },
  {
    step: 'STEP III',
    title: 'Live Vote & Coronation',
    detail: 'Rally live community votes while Chef James Thew conducts blind jury evaluation to crown the champion.',
  },
];

export const ContestArenaShowcase = ({ arenaStats, crownedCount = 0 }) => {
  const [activeTab, setActiveTab] = useState('CHARTER');

  return (
    <section className="ca-showcase p-4 p-lg-5 mb-4" aria-label="Competitive Arena Command Deck">
      <div className="row g-4 align-items-stretch">
        {/* Left: Interactive Competition Charter / Rubric / Steps */}
        <div className="col-lg-7 d-flex flex-column">
          <div className="ca-tab-strip mb-3" role="tablist" aria-label="Arena guidelines">
            <button
              type="button"
              role="tab"
              aria-selected={activeTab === 'CHARTER'}
              className={`ca-tab-btn font-monospace ${activeTab === 'CHARTER' ? 'is-active' : ''}`}
              onClick={() => setActiveTab('CHARTER')}
            >
              Arena Charter
            </button>
            <button
              type="button"
              role="tab"
              aria-selected={activeTab === 'SCORING'}
              className={`ca-tab-btn font-monospace ${activeTab === 'SCORING' ? 'is-active' : ''}`}
              onClick={() => setActiveTab('SCORING')}
            >
              Jury Scoring (100%)
            </button>
            <button
              type="button"
              role="tab"
              aria-selected={activeTab === 'PROTOCOL'}
              className={`ca-tab-btn font-monospace ${activeTab === 'PROTOCOL' ? 'is-active' : ''}`}
              onClick={() => setActiveTab('PROTOCOL')}
            >
              How to Compete
            </button>
          </div>

          {activeTab === 'CHARTER' && (
            <div className="d-flex flex-column justify-content-between flex-grow-1">
              <div>
                <h2 className="brand-font h3 text-white mb-2">
                  Open Gastronomy Trials &amp; Live Community Judging
                </h2>
                <p className="small mb-3" style={{ color: 'var(--dp-color-on-field-2)', lineHeight: 1.7, maxWidth: '62ch' }}>
                  Chef James Thew opens the Atelier floor to home cooks, pastry artisans, and culinary students alike.
                  No membership fee is required to enter an active trial or cast verified votes for standout community creations.
                </p>
              </div>
              <div className="d-flex flex-wrap align-items-center gap-3 pt-2">
                <span
                  className="font-monospace small text-uppercase px-3 py-2"
                  style={{
                    border: '1px solid var(--dp-color-accent-hairline)',
                    backgroundColor: 'rgba(182, 147, 85, 0.12)',
                    color: 'var(--dp-color-accent-light)',
                    fontSize: '0.72rem',
                    letterSpacing: '0.1em',
                  }}
                >
                  Open to Guests &amp; Members
                </span>
                <Link
                  to="/announcements"
                  className="font-monospace small text-uppercase text-decoration-none"
                  style={{ color: 'var(--dp-color-on-field)', letterSpacing: '0.12em', fontSize: '0.74rem' }}
                >
                  Explore Hall of Fame Laureates &rarr;
                </Link>
              </div>
            </div>
          )}

          {activeTab === 'SCORING' && (
            <div className="py-1 flex-grow-1 d-flex flex-column justify-content-center">
              {JURY_PILLARS.map((pillar) => (
                <div key={pillar.label} className="ca-rubric-row">
                  <div className="d-flex justify-content-between align-items-center small mb-1">
                    <span className="text-white">{pillar.label}</span>
                    <span className="font-monospace fw-semibold" style={{ color: 'var(--dp-color-accent-light)' }}>
                      {pillar.weight}%
                    </span>
                  </div>
                  <div className="ca-rubric-track">
                    <div className="ca-rubric-fill" style={{ width: `${pillar.weight * 2.2}%` }} />
                  </div>
                </div>
              ))}
            </div>
          )}

          {activeTab === 'PROTOCOL' && (
            <div className="ca-step-grid flex-grow-1 align-items-stretch">
              {ARENA_STEPS.map((item) => (
                <div key={item.step} className="ca-step-box d-flex flex-column">
                  <div className="ca-step-num font-monospace fw-bold mb-1">{item.step}</div>
                  <div className="brand-font h5 text-white mb-1">{item.title}</div>
                  <p className="small mb-0" style={{ color: 'var(--dp-color-on-field-2)', lineHeight: 1.55 }}>
                    {item.detail}
                  </p>
                </div>
              ))}
            </div>
          )}
        </div>

        {/* Right: 2x2 Engraved Telemetry Matrix */}
        <div className="col-lg-5">
          <div className="ca-matrix">
            <div className="ca-matrix__cell">
              <span className="ca-matrix__label font-monospace text-uppercase">Total Contests</span>
              <div className="brand-font ca-matrix__value my-1">{arenaStats.total}</div>
              <span className="ca-matrix__sub font-monospace text-uppercase">Curated Seasons</span>
            </div>

            <div className="ca-matrix__cell">
              <span className="ca-matrix__label font-monospace text-uppercase">Active Challenges</span>
              <div
                className={`brand-font ca-matrix__value my-1 ${
                  arenaStats.active > 0 ? 'ca-matrix__value--live' : ''
                }`}
              >
                {arenaStats.active}
              </div>
              <span className="ca-matrix__sub font-monospace text-uppercase">
                {arenaStats.active > 0 ? 'Accepting Entries' : 'Archive Review'}
              </span>
            </div>

            <div className="ca-matrix__cell">
              <span className="ca-matrix__label font-monospace text-uppercase">Total Submissions</span>
              <div className="brand-font ca-matrix__value ca-matrix__value--gold my-1">
                {arenaStats.submissions}
              </div>
              <span className="ca-matrix__sub font-monospace text-uppercase">Community Entries</span>
            </div>

            <div className="ca-matrix__cell">
              <span className="ca-matrix__label font-monospace text-uppercase">Laureates Crowned</span>
              <div className="brand-font ca-matrix__value ca-matrix__value--gold my-1">
                {crownedCount}
              </div>
              <span className="ca-matrix__sub font-monospace text-uppercase">Certified Winners</span>
            </div>
          </div>
        </div>
      </div>
    </section>
  );
};
