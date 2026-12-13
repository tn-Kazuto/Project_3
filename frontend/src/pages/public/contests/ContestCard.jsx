import React from 'react';
import { Link } from 'react-router-dom';
import { getSafeMediaUrl } from '../../../utils/safeUrl';
import {
  DEFAULT_COVER_BY_TYPE,
  extractPrizeHighlight,
  getContestStages,
  getCountdownLabel,
  isContestEnded,
} from './contestUtils';

export const ContestCard = ({ contest, onOpenVoting, onOpenSubmit }) => {
  const isEnded = isContestEnded(contest);
  const isRecipe = contest.contestType === 'RECIPE';
  const coverImage = getSafeMediaUrl(contest.imageUrl) || DEFAULT_COVER_BY_TYPE[isRecipe ? 'RECIPE' : 'TIP'];
  const countdownLabel = getCountdownLabel(contest.endDate, isEnded);
  const prizeText = contest.prize || extractPrizeHighlight(contest.description);
  const stages = getContestStages(contest.startDate, isEnded);

  return (
    <div className="col-lg-6">
      <div
        className="card h-100 d-flex flex-column atelier-card-hover overflow-hidden"
        style={{
          backgroundColor: 'var(--dp-color-surface)',
          border: '1px solid var(--dp-color-rule)',
          borderTop: '3px solid var(--dp-color-accent)',
          borderRadius: 0,
        }}
      >
        {/* Cover Image Header */}
        <div
          className="position-relative"
          style={{
            height: '190px',
            backgroundColor: 'var(--dp-color-field)',
            overflow: 'hidden',
          }}
        >
          <img
            src={coverImage}
            alt={contest.title}
            loading="lazy"
            className="w-100 h-100"
            style={{
              objectFit: 'cover',
              filter: isEnded ? 'grayscale(35%) brightness(0.75)' : 'brightness(0.85)',
            }}
          />
          <div
            className="position-absolute top-0 start-0 w-100 h-100"
            style={{
              background:
                'linear-gradient(180deg, rgba(20,18,16,0.55) 0%, rgba(20,18,16,0.15) 50%, rgba(20,18,16,0.72) 100%)',
            }}
          />

          {/* Top Badges */}
          <div className="position-absolute top-0 start-0 end-0 p-3 d-flex justify-content-between align-items-center gap-2">
            <span
              className="badge font-monospace text-uppercase"
              style={{
                backgroundColor: 'var(--dp-color-field)',
                color: 'var(--dp-color-on-field)',
                border: '1px solid var(--dp-color-accent-hairline)',
                borderRadius: 0,
                letterSpacing: '0.08em',
              }}
            >
              {isRecipe ? 'Recipe Contest' : 'Tip Contest'}
            </span>
            <span
              className="badge font-monospace text-uppercase"
              style={{
                backgroundColor: isEnded ? 'var(--dp-color-ink-2)' : 'var(--dp-color-success)',
                color: '#ffffff',
                borderRadius: 0,
                letterSpacing: '0.08em',
              }}
            >
              {isEnded ? 'Closed' : 'Active & Open'}
            </span>
          </div>

          {/* Bottom-left Countdown & Bottom-right Entry Count */}
          <div className="position-absolute bottom-0 start-0 end-0 px-3 py-2 d-flex justify-content-between align-items-center text-white small">
            <span className="font-monospace" style={{ fontSize: '0.75rem', letterSpacing: '0.06em' }}>
              {countdownLabel}
            </span>
            <span
              className="font-monospace px-2 py-1"
              style={{
                backgroundColor: 'rgba(20, 18, 16, 0.78)',
                border: '1px solid var(--dp-color-accent-hairline)',
                fontSize: '0.75rem',
              }}
            >
              {contest.entryCount || 0} Submissions
            </span>
          </div>
        </div>

        {/* Card Body */}
        <div className="p-4 d-flex flex-column flex-grow-1">
          <h3 className="brand-font mb-2 text-dark" style={{ fontSize: '1.45rem' }}>
            <Link
              to={`/contests/${contest.contestId}`}
              className="text-decoration-none text-dark"
            >
              {contest.title}
            </Link>
          </h3>

          <p
            className="text-muted small mb-3"
            style={{ whiteSpace: 'pre-line', lineHeight: '1.65' }}
          >
            {contest.description}
          </p>

          {/* Prize Highlight Block */}
          {prizeText && (
            <div
              className="p-3 mb-3 small"
              style={{
                backgroundColor: 'var(--dp-color-accent-wash)',
                border: '1px solid var(--dp-color-accent-hairline)',
                borderLeft: '3px solid var(--dp-color-accent)',
              }}
            >
              <div
                className="font-monospace text-uppercase fw-semibold mb-1"
                style={{
                  color: 'var(--dp-color-accent-text)',
                  fontSize: '0.7rem',
                  letterSpacing: '0.12em',
                }}
              >
                Prize Pool
              </div>
              <div style={{ color: 'var(--dp-color-ink)', lineHeight: '1.5' }}>{prizeText}</div>
            </div>
          )}

          {/* Winner Spotlight on Card if Declared */}
          {contest.winnerName && (
            <div
              className="p-2 px-3 mb-3 small"
              style={{
                backgroundColor: 'var(--dp-color-success-soft)',
                border: '1px solid var(--dp-color-success)',
              }}
            >
              <span
                className="font-monospace text-uppercase fw-semibold me-2"
                style={{ color: 'var(--dp-color-success)', fontSize: '0.7rem', letterSpacing: '0.08em' }}
              >
                Winner Declared:
              </span>
              <span className="fw-semibold text-dark">{contest.winnerName}</span>
            </div>
          )}

          {/* 3-Stage Competition Timeline */}
          <div className="d-flex align-items-center justify-content-between gap-2 mb-3 py-2 px-2 border-top border-bottom" style={{ borderColor: 'var(--dp-color-rule)' }}>
            {stages.map((stage, index) => {
              const isStageActive = stage.state === 'active';
              const isStageDone = stage.state === 'done';
              return (
                <div key={stage.label} className="d-flex align-items-center gap-2 flex-grow-1">
                  <span
                    className="d-inline-flex align-items-center justify-content-center font-monospace fw-semibold"
                    style={{
                      width: '20px',
                      height: '20px',
                      fontSize: '0.7rem',
                      backgroundColor: isStageActive
                        ? 'var(--dp-color-accent)'
                        : isStageDone
                        ? 'var(--dp-color-success)'
                        : 'var(--dp-color-ground-2)',
                      color: isStageActive || isStageDone ? '#ffffff' : 'var(--dp-color-ink-2)',
                    }}
                  >
                    {index + 1}
                  </span>
                  <span
                    className="font-monospace text-uppercase"
                    style={{
                      fontSize: '0.7rem',
                      letterSpacing: '0.06em',
                      color: isStageActive ? 'var(--dp-color-ink)' : 'var(--dp-color-ink-2)',
                      fontWeight: isStageActive ? 600 : 400,
                    }}
                  >
                    {stage.label}
                  </span>
                </div>
              );
            })}
          </div>

          {/* Schedule & Jury Meta */}
          <div
            className="p-3 mb-4 small"
            style={{
              backgroundColor: 'var(--dp-color-ground-2)',
              border: '1px solid var(--dp-color-panel-line)',
            }}
          >
            <div className="row g-2">
              <div className="col-sm-6">
                <span>
                  <strong>Starts:</strong> {new Date(contest.startDate).toLocaleDateString()}
                </span>
              </div>
              <div className="col-sm-6">
                <span>
                  <strong>Ends:</strong> {new Date(contest.endDate).toLocaleDateString()}
                </span>
              </div>
              <div
                className="col-12 mt-2 pt-2 border-top d-flex justify-content-between align-items-center"
                style={{ borderColor: 'var(--dp-color-panel-line)' }}
              >
                <span>
                  <strong>Jury & Curated by:</strong> {contest.creatorName || 'Chef James Thew'}
                </span>
                <span
                  className="font-monospace fw-semibold"
                  style={{ color: 'var(--dp-color-accent-text)' }}
                >
                  {isEnded ? 'Results Ready' : 'Open Entry'}
                </span>
              </div>
            </div>
          </div>

          {/* Action Buttons */}
          <div className="mt-auto pt-1 d-flex flex-column gap-2">
            <Link
              to={`/contests/${contest.contestId}`}
              className="btn btn-sm btn-link text-decoration-none font-monospace text-uppercase px-0 text-start"
              style={{
                color: 'var(--dp-color-accent-text)',
                fontSize: '0.75rem',
                letterSpacing: '0.1em',
              }}
            >
              View Contest Brief &amp; Rules &rarr;
            </Link>

            <button
              type="button"
              className="btn btn-outline-secondary w-100 font-monospace text-uppercase"
              style={{
                borderColor: 'var(--dp-color-rule)',
                color: 'var(--dp-color-ink)',
                borderRadius: 0,
                fontSize: '0.8rem',
                letterSpacing: '0.12em',
              }}
              onClick={() => onOpenVoting(contest)}
            >
              <span>View Entries & Vote ({contest.entryCount || 0})</span>
            </button>

            {isEnded ? (
              <button className="btn btn-outline-secondary w-100" disabled style={{ borderRadius: 0 }}>
                Contest has Closed
              </button>
            ) : (
              <button
                className="btn btn-primary w-100 fw-semibold"
                style={{
                  backgroundColor: 'var(--dp-color-field)',
                  color: 'var(--dp-color-on-field)',
                  letterSpacing: '0.14em',
                  borderRadius: 0,
                }}
                onClick={() => onOpenSubmit(contest)}
              >
                Submit Your Entry Now
              </button>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};
