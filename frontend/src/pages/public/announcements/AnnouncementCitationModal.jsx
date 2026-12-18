import React, { useEffect, useRef, useState } from 'react';
import { Link } from 'react-router-dom';

const formatCertificateDate = (dateValue) => {
  if (!dateValue) return '';
  const parsed = new Date(dateValue);
  if (Number.isNaN(parsed.getTime())) return String(dateValue);
  return parsed.toLocaleDateString(undefined, {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
  });
};

export const AnnouncementCitationModal = ({ announcement, onClose }) => {
  const closeButtonRef = useRef(null);
  const [copied, setCopied] = useState(false);

  useEffect(() => {
    if (!announcement) return undefined;

    const previouslyFocused = document.activeElement;
    closeButtonRef.current?.focus();

    const handleKeyDown = (event) => {
      if (event.key === 'Escape') {
        onClose();
      }
    };

    document.addEventListener('keydown', handleKeyDown);
    return () => {
      document.removeEventListener('keydown', handleKeyDown);
      if (previouslyFocused && typeof previouslyFocused.focus === 'function') {
        previouslyFocused.focus();
      }
    };
  }, [announcement, onClose]);

  if (!announcement) return null;

  const hasWinner = Boolean(announcement.winnerName);
  const serialCode = `JT-${String(announcement.announcementId || 1).padStart(4, '0')}`;

  const handleCopyLink = async () => {
    const shareUrl = `${window.location.origin}/announcements#dispatch-${announcement.announcementId}`;
    try {
      if (navigator.clipboard?.writeText) {
        await navigator.clipboard.writeText(shareUrl);
      }
      setCopied(true);
      window.setTimeout(() => setCopied(false), 2200);
    } catch {
      setCopied(false);
    }
  };

  return (
    <div
      className="ann-modal-backdrop"
      role="presentation"
      onClick={(e) => {
        if (e.target === e.currentTarget) onClose();
      }}
    >
      <div
        className="ann-certificate"
        role="dialog"
        aria-modal="true"
        aria-labelledby="ann-citation-heading"
      >
        <div className="ann-certificate__inner">
          <div className="d-flex justify-content-between align-items-center flex-wrap gap-2 pb-3 mb-4 border-bottom" style={{ borderColor: 'var(--dp-color-rule)' }}>
            <span className="ann-serial font-monospace text-uppercase">
              REGISTRY {serialCode} &middot; {formatCertificateDate(announcement.publishedAt)}
            </span>
            <button
              ref={closeButtonRef}
              type="button"
              className="ann-action-btn font-monospace"
              onClick={onClose}
            >
              Close [Esc]
            </button>
          </div>

          <div className="text-center mb-4">
            <div className="ann-certificate__seal-stamp font-monospace text-uppercase mb-3">
              {hasWinner ? 'Atelier Culinary Citation of Excellence' : 'Official Atelier Dispatch'}
            </div>
            <h2 id="ann-citation-heading" className="brand-font h2 text-dark mb-2">
              {announcement.title}
            </h2>
          </div>

          {hasWinner && (
            <div className="ann-plaque p-4 mb-4 text-center">
              <div className="ann-plaque__kicker font-monospace text-uppercase mb-1">
                FIRST PLACE LAUREATE
              </div>
              <div className="brand-font display-6 fw-bold text-dark mb-1">
                {announcement.winnerName}
              </div>
              {announcement.winnerTitle && (
                <div className="text-dark mt-2">
                  <span className="font-monospace small text-uppercase text-muted me-2">Signature Entry:</span>
                  <strong className="brand-font fs-5">{announcement.winnerTitle}</strong>
                </div>
              )}
              {announcement.contestTitle && (
                <div className="small font-monospace text-muted mt-1">
                  Competition: {announcement.contestTitle}
                </div>
              )}
            </div>
          )}

          <div className="ann-body mb-4 mx-auto">
            {announcement.content}
          </div>

          <div className="pt-3 border-top d-flex flex-wrap justify-content-between align-items-end gap-3" style={{ borderColor: 'var(--dp-color-rule)' }}>
            <div>
              <div className="small font-monospace text-uppercase text-muted">Certified &amp; Signed By</div>
              <div className="brand-font h4 mb-0 text-dark">
                {announcement.authorName || 'Chef James Thew'}
              </div>
              <div className="small text-muted">Executive Chef &amp; Culinary Jury Chair</div>
            </div>

            <div className="d-flex flex-wrap gap-2">
              <button
                type="button"
                className="ann-action-btn font-monospace"
                onClick={handleCopyLink}
              >
                {copied ? 'Citation Link Copied' : 'Copy Citation Link'}
              </button>
              {announcement.contestId && (
                <Link
                  to={`/contests/${announcement.contestId}`}
                  className="ann-btn-gold font-monospace text-decoration-none d-inline-block"
                  onClick={onClose}
                >
                  Explore Competition
                </Link>
              )}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
