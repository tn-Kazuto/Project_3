import React from 'react';
import { Link } from 'react-router-dom';

export const AnnouncementSpotlightBar = ({
  honoreesCount = 0,
  totalCount = 0,
  latestYear = new Date().getFullYear(),
  latestWinner = null,
  onInspectLatestWinner,
}) => {
  return (
    <section className="ann-spotlight p-4 p-lg-5 mb-4 position-relative overflow-hidden" aria-label="Hall of Fame summary">
      <div className="row align-items-center g-4">
        <div className="col-lg-7">
          <div className="ann-spotlight__eyebrow font-monospace text-uppercase mb-2">
            CHEF JAMES THEW &middot; EXCLUSIVE RECOGNITION
          </div>
          <h2 className="brand-font h3 text-white mb-2">
            Celebrating Masterful Home Cooks &amp; Emerging Culinary Talents
          </h2>
          <p className="ann-spotlight__copy small mb-4">
            Every winning recipe and kitchen technique is permanently archived into our culinary annals, endorsed with
            Chef James Thew&apos;s official citation and competition honors.
          </p>

          <div className="d-flex flex-wrap align-items-center gap-2">
            {latestWinner && onInspectLatestWinner && (
              <button
                type="button"
                className="ann-btn-gold font-monospace"
                onClick={() => onInspectLatestWinner(latestWinner)}
              >
                Inspect Latest Laureate Citation
              </button>
            )}
            <Link to="/contests" className="ann-btn-ghost-light font-monospace d-inline-block">
              Enter Active Contests
            </Link>
          </div>
        </div>

        <div className="col-lg-5">
          <div className="ann-spotlight__ledger">
            <div className="ann-spotlight__stat">
              <div className="ann-spotlight__stat-label font-monospace text-uppercase fw-bold">
                TOTAL HONOREES
              </div>
              <div className="brand-font h3 mb-0 text-white mt-1">{honoreesCount} Winners</div>
              <div className="ann-spotlight__stat-sub font-monospace text-uppercase mt-1">
                CROWNED BY CHEF THEW
              </div>
            </div>

            <div className="ann-spotlight__stat">
              <div className="ann-spotlight__stat-label font-monospace text-uppercase fw-bold">
                PUBLISHED
              </div>
              <div className="brand-font h3 mb-0 text-white mt-1">{totalCount}</div>
              <div className="ann-spotlight__stat-sub font-monospace text-uppercase mt-1">
                OFFICIAL DISPATCHES
              </div>
            </div>

            <div className="ann-spotlight__stat">
              <div className="ann-spotlight__stat-label font-monospace text-uppercase fw-bold">
                CHRONICLE
              </div>
              <div className="brand-font h3 mb-0 text-white mt-1">{latestYear}</div>
              <div className="ann-spotlight__stat-sub font-monospace text-uppercase mt-1">
                ACTIVE EDITION
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>
  );
};
