import React from 'react';
import { Link } from 'react-router-dom';

export const ContestChampionsPodium = ({ recentWinners = [] }) => {
  if (recentWinners.length === 0) return null;

  return (
    <section
      className="mt-5 pt-4 border-top"
      style={{ borderColor: 'var(--dp-color-rule)' }}
      aria-label="Recent Contest Champions"
    >
      <div className="d-flex justify-content-between align-items-end flex-wrap gap-2 mb-4">
        <div>
          <span
            className="font-monospace small text-uppercase d-block mb-1"
            style={{ color: 'var(--dp-color-accent-text)', letterSpacing: '0.14em' }}
          >
            Hall of Fame Podium
          </span>
          <h2 className="brand-font h3 m-0 text-dark">Recent Contest Champions</h2>
        </div>
        <Link
          to="/announcements"
          className="font-monospace small text-uppercase text-decoration-none fw-semibold"
          style={{ color: 'var(--dp-color-accent-text)', letterSpacing: '0.12em' }}
        >
          View All Winners &rarr;
        </Link>
      </div>

      <div className="row g-3">
        {recentWinners.map((winner, idx) => (
          <div key={winner.announcementId} className="col-md-4">
            <div className="ca-podium-card p-4 h-100 d-flex flex-column">
              <div className="d-flex justify-content-between align-items-center mb-3">
                <span className="ca-podium-rank font-monospace text-uppercase fw-bold">
                  LAUREATE 0{idx + 1}
                </span>
                {winner.publishedAt && (
                  <span className="small font-monospace text-muted" style={{ fontSize: '0.72rem' }}>
                    {new Date(winner.publishedAt).toLocaleDateString()}
                  </span>
                )}
              </div>

              <div
                className="font-monospace text-uppercase small mb-1"
                style={{ color: 'var(--dp-color-accent-text)', fontSize: '0.7rem', letterSpacing: '0.12em' }}
              >
                Honored Winner
              </div>
              <div className="brand-font h4 fw-bold text-dark mb-1">
                {winner.winnerName || 'Champion'}
              </div>

              {winner.winnerTitle && (
                <div className="small text-dark mb-2">
                  <span className="text-muted">Dish: </span>
                  <strong>{winner.winnerTitle}</strong>
                </div>
              )}

              <div className="small text-muted mb-3 flex-grow-1">
                {winner.contestTitle || winner.title}
              </div>

              <div className="pt-2 border-top" style={{ borderColor: 'var(--dp-color-rule)' }}>
                <Link
                  to={`/announcements#dispatch-${winner.announcementId}`}
                  className="font-monospace small text-uppercase text-decoration-none"
                  style={{ color: 'var(--dp-color-accent-text)', fontSize: '0.72rem', letterSpacing: '0.1em' }}
                >
                  Read Official Citation &rarr;
                </Link>
              </div>
            </div>
          </div>
        ))}
      </div>
    </section>
  );
};
