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

export const ContestCard = ({ contest, isFeatured = false, onOpenVoting, onOpenSubmit }) => {
  const isEnded = isContestEnded(contest);
  const isRecipe = contest.contestType === 'RECIPE';
  const coverImage = getSafeMediaUrl(contest.imageUrl) || DEFAULT_COVER_BY_TYPE[isRecipe ? 'RECIPE' : 'TIP'];
  const countdownLabel = getCountdownLabel(contest.endDate, isEnded);
  const prizeText = contest.prize || extractPrizeHighlight(contest.description);
  const stages = getContestStages(contest.startDate, isEnded);
  const arenaSerial = `ARENA #${String(contest.contestId || 1).padStart(3, '0')}`;

  const mediaSection = (
    <div className={`ca-media ${isFeatured ? 'ca-media--featured' : ''}`}>
      <img
        src={coverImage}
        alt={contest.title}
        loading="lazy"
        style={{
          filter: isEnded ? 'grayscale(30%) brightness(0.76)' : 'brightness(0.86)',
        }}
      />
      <div
        className="position-absolute top-0 start-0 w-100 h-100"
        style={{
          background:
            'linear-gradient(180deg, rgba(20,18,16,0.62) 0%, rgba(20,18,16,0.16) 50%, rgba(20,18,16,0.82) 100%)',
        }}
      />

      {/* Top Badges */}
      <div className="position-absolute top-0 start-0 end-0 p-3 d-flex justify-content-between align-items-center flex-wrap gap-2">
        <div className="d-flex align-items-center gap-2">
          {isFeatured && (
            <span className="ca-featured-ribbon font-monospace">
              Spotlight Arena
            </span>
          )}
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
        </div>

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

      {/* Bottom Countdown & Entry Count */}
      <div className="position-absolute bottom-0 start-0 end-0 px-3 py-2 d-flex justify-content-between align-items-center text-white small">
        <span className="font-monospace" style={{ fontSize: '0.75rem', letterSpacing: '0.06em' }}>
          {countdownLabel}
        </span>
        <span
          className="font-monospace px-2 py-1"
          style={{
            backgroundColor: 'rgba(20, 18, 16, 0.82)',
            border: '1px solid var(--dp-color-accent-hairline)',
            fontSize: '0.75rem',
          }}
        >
          {contest.entryCount || 0} Submissions
        </span>
      </div>
    </div>
  );

  const bodySection = (
    <div className={`p-4 ${isFeatured ? 'p-lg-5' : ''} d-flex flex-column flex-grow-1`}>
      <div className="d-flex justify-content-between align-items-center mb-2">
        <span
          className="font-monospace text-uppercase"
          style={{ fontSize: '0.7rem', letterSpacing: '0.14em', color: 'var(--dp-color-accent-text)' }}
        >
          {arenaSerial} &middot; {isRecipe ? 'GASTRONOMY TRIAL' : 'TECHNIQUE TRIAL'}
        </span>
        <Link
          to={`/contests/${contest.contestId}`}
          className="font-monospace text-uppercase text-decoration-none"
          style={{ color: 'var(--dp-color-accent-text)', fontSize: '0.72rem', letterSpacing: '0.1em' }}
        >
          Brief &amp; Rules &rarr;
        </Link>
      </div>

      <h3
        className="brand-font mb-2 text-dark"
        style={{ fontSize: isFeatured ? 'clamp(1.55rem, 2.3vw, 2rem)' : '1.45rem', lineHeight: 1.2 }}
      >
        <Link to={`/contests/${contest.contestId}`} className="ca-card-title-link">
          {contest.title}
        </Link>
      </h3>

      <p
        className="text-muted small mb-3"
        style={{ whiteSpace: 'pre-line', lineHeight: '1.65', maxWidth: '68ch' }}
      >
        {contest.description}
      </p>

      {/* Prize Pool or Official Atelier Recognition */}
      <div
        className="p-3 mb-3 small"
        style={{
          backgroundColor: 'var(--dp-color-accent-wash)',
          border: '1px solid var(--dp-color-accent-hairline)',
        }}
      >
        <div
          className="font-monospace text-uppercase fw-semibold mb-1"
          style={{
            color: 'var(--dp-color-accent-text)',
            fontSize: '0.69rem',
            letterSpacing: '0.13em',
          }}
        >
          {prizeText ? 'Prize Pool & Accolades' : 'Atelier Recognition'}
        </div>
        <div style={{ color: 'var(--dp-color-ink)', lineHeight: '1.5' }}>
          {prizeText ||
            'Official Chef James Thew Laureate Citation, permanent Hall of Fame archival, and platform spotlight.'}
        </div>
      </div>

      {/* Winner Spotlight on Card if Declared */}
      {contest.winnerName && (
        <div
          className="p-2 px-3 mb-3 small d-flex flex-wrap justify-content-between align-items-center gap-2"
          style={{
            backgroundColor: 'var(--dp-color-success-soft)',
            border: '1px solid var(--dp-color-success)',
          }}
        >
          <div>
            <span
              className="font-monospace text-uppercase fw-semibold me-2"
              style={{ color: 'var(--dp-color-success)', fontSize: '0.7rem', letterSpacing: '0.08em' }}
            >
              Winner Declared:
            </span>
            <span className="fw-semibold text-dark">{contest.winnerName}</span>
            {contest.winnerTitle && (
              <span className="text-muted ms-1">({contest.winnerTitle})</span>
            )}
          </div>
          {contest.winnerAnnouncementId && (
            <Link
              to={`/announcements#dispatch-${contest.winnerAnnouncementId}`}
              className="font-monospace text-uppercase text-decoration-none fw-semibold"
              style={{ color: 'var(--dp-color-success)', fontSize: '0.68rem', letterSpacing: '0.1em' }}
            >
              Citation &rarr;
            </Link>
          )}
        </div>
      )}

      {/* 3-Stage Competition Timeline */}
      <div
        className="d-flex align-items-center justify-content-between gap-2 mb-3 py-2 px-2 border-top border-bottom"
        style={{ borderColor: 'var(--dp-color-rule)' }}
      >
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
              <strong>Jury &amp; Curated by:</strong> {contest.creatorName || 'Chef James Thew'}
            </span>
            <span className="font-monospace fw-semibold" style={{ color: 'var(--dp-color-accent-text)' }}>
              {isEnded ? 'Results Ready' : 'Open Entry'}
            </span>
          </div>
        </div>
      </div>

      {/* Action Buttons */}
      <div className={`mt-auto pt-1 d-flex ${isFeatured ? 'flex-column flex-md-row' : 'flex-column'} gap-2`}>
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
          <span>View Entries &amp; Vote ({contest.entryCount || 0})</span>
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
  );

  if (isFeatured) {
    return (
      <div className="col-12">
        <div className="card ca-card ca-card--featured overflow-hidden">
          <div className="row g-0 align-items-stretch">
            <div className="col-lg-5">{mediaSection}</div>
            <div className="col-lg-7 d-flex">{bodySection}</div>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="col-lg-6">
      <div className="card h-100 d-flex flex-column ca-card overflow-hidden">
        {mediaSection}
        {bodySection}
      </div>
    </div>
  );
};
