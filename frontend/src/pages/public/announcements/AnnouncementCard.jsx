import React from 'react';
import { Link } from 'react-router-dom';

const formatDispatchDate = (value) => {
  if (!value) return '';
  const parsed = new Date(value);
  if (Number.isNaN(parsed.getTime())) return String(value);
  return parsed.toLocaleDateString();
};

export const AnnouncementCard = ({
  announcement,
  isFeatured = false,
  isTimeline = false,
  isApplauded = false,
  onToggleApplause,
  onOpenCitation,
}) => {
  const hasWinner = Boolean(announcement.winnerName);
  const serialNo = String(announcement.announcementId || 1).padStart(4, '0');

  const plaqueBlock = hasWinner ? (
    <div className={`ann-plaque ${isFeatured ? 'ann-plaque--dark p-4 h-100 d-flex flex-column justify-content-center' : 'p-3 mb-3'}`}>
      <div className="d-flex align-items-center gap-3">
        <div className="ann-plaque__seal d-flex align-items-center justify-content-center flex-shrink-0 font-monospace fw-bold">
          [1st]
        </div>
        <div className="min-w-0">
          <div className="ann-plaque__kicker font-monospace text-uppercase mb-0">
            HONORED WINNER
          </div>
          <div className={`brand-font ${isFeatured ? 'h3 text-white' : 'h5 text-dark'} fw-bold mb-0`}>
            {announcement.winnerName}
          </div>
          {announcement.contestTitle && (
            <small className={`font-monospace d-block mt-1 ${isFeatured ? 'text-white-50' : 'text-muted'}`} style={{ fontSize: '0.76rem' }}>
              Competition:{' '}
              {announcement.contestId ? (
                <Link to={`/contests/${announcement.contestId}`} className="ann-contest-link">
                  {announcement.contestTitle}
                </Link>
              ) : (
                announcement.contestTitle
              )}
            </small>
          )}
        </div>
      </div>

      {announcement.winnerTitle && (
        <div className="ann-plaque__dish">
          <span className="font-monospace text-uppercase small opacity-75 me-2">Winning Creation:</span>
          <strong className="brand-font fs-6">{announcement.winnerTitle}</strong>
        </div>
      )}
    </div>
  ) : null;

  const cardBody = (
    <article
      id={`dispatch-${announcement.announcementId}`}
      className={`card h-100 p-4 ${isFeatured ? 'p-lg-5 ann-card--featured' : ''} d-flex flex-column ann-card ${
        hasWinner ? 'ann-card--winner' : ''
      }`}
    >
      <div className="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
        <div className="d-flex align-items-center flex-wrap gap-2">
          {isFeatured && (
            <span className="ann-tag ann-tag--lead font-monospace">
              Lead Dispatch
            </span>
          )}
          <span className={`ann-tag font-monospace ${hasWinner ? 'ann-tag--winner' : 'ann-tag--news'}`}>
            {hasWinner ? 'Contest Winner Announcement' : 'Official News'}
          </span>
        </div>

        <span className="ann-serial font-monospace">
          NO. {serialNo} &middot; {formatDispatchDate(announcement.publishedAt)}
        </span>
      </div>

      {isFeatured && hasWinner ? (
        <div className="row g-4 align-items-stretch mb-4 flex-grow-1">
          <div className="col-lg-7 d-flex flex-column">
            <h3 className="brand-font ann-title ann-title--featured mb-3">
              {announcement.title}
            </h3>
            <div className="ann-body mb-0 flex-grow-1">
              {announcement.content}
            </div>
          </div>
          <div className="col-lg-5">
            {plaqueBlock}
          </div>
        </div>
      ) : (
        <>
          <h3 className={`brand-font ann-title ${isFeatured ? 'ann-title--featured' : 'ann-title--regular'} mb-3`}>
            {announcement.title}
          </h3>
          {plaqueBlock}
          <div className="ann-body mb-4 flex-grow-1">
            {announcement.content}
          </div>
        </>
      )}

      <div
        className="border-top pt-3 mt-auto d-flex flex-wrap align-items-center justify-content-between gap-2 text-muted small"
        style={{ borderColor: 'var(--dp-color-rule)' }}
      >
        <span>
          Published by: <strong className="text-dark">{announcement.authorName || 'Chef James Thew'}</strong>
          <span className="ms-2 font-monospace text-uppercase" style={{ fontSize: '0.7rem', letterSpacing: '0.08em' }}>
            &middot; Verified Announcement
          </span>
        </span>

        <div className="d-flex align-items-center flex-wrap gap-2">
          {onToggleApplause && (
            <button
              type="button"
              className={`ann-action-btn font-monospace ${isApplauded ? 'is-applauded' : ''}`}
              aria-pressed={isApplauded}
              onClick={() => onToggleApplause(announcement.announcementId)}
            >
              {isApplauded ? 'Applauded' : 'Applaud'}
            </button>
          )}
          {onOpenCitation && (
            <button
              type="button"
              className="ann-action-btn font-monospace"
              onClick={() => onOpenCitation(announcement)}
            >
              {hasWinner ? 'View Citation' : 'Read Broadsheet'}
            </button>
          )}
        </div>
      </div>
    </article>
  );

  if (isTimeline) {
    return (
      <div className="ann-timeline__item">
        <span
          className={`ann-timeline__node ${hasWinner ? 'ann-timeline__node--winner' : ''}`}
          aria-hidden="true"
        />
        {cardBody}
      </div>
    );
  }

  return <div className={isFeatured ? 'col-12' : 'col-lg-6'}>{cardBody}</div>;
};
