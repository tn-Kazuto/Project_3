import React, { useState } from 'react';
import { feedbackApi } from '../../../services/api';
import { getSafeHttpsUrl } from '../../../utils/safeUrl';
import { containsProfanity, PROFANITY_ERROR_MESSAGE } from '../../../utils/profanityFilter';

const STAR_COUNT = [1, 2, 3, 4, 5];

const ratingWord = (rating) => {
  if (rating === 5) return 'Exceptional';
  if (rating === 4) return 'Very Good';
  if (rating === 3) return 'Good';
  return 'Average';
};

export const RecipeFeedbackSection = ({ recipeId, feedbacks = [], isAuthenticated, onPosted }) => {
  const [comment, setComment] = useState('');
  const [senderName, setSenderName] = useState('');
  const [senderEmail, setSenderEmail] = useState('');
  const [mediaUrl, setMediaUrl] = useState('');
  const [rating, setRating] = useState(null);
  const [hoverRating, setHoverRating] = useState(0);
  const [feedbackSuccess, setFeedbackSuccess] = useState('');
  const [feedbackError, setFeedbackError] = useState('');
  const [submittingFeedback, setSubmittingFeedback] = useState(false);

  const handleFeedbackSubmit = async (e) => {
    e.preventDefault();
    setFeedbackError('');
    setFeedbackSuccess('');

    if (!comment.trim()) {
      setFeedbackError('Please enter a comment.');
      return;
    }

    if (containsProfanity(senderName, comment)) {
      setFeedbackError(PROFANITY_ERROR_MESSAGE);
      return;
    }

    if (!isAuthenticated && (!senderName.trim() || !senderEmail.trim())) {
      setFeedbackError('Please provide your name and email to leave feedback.');
      return;
    }

    if (mediaUrl.trim() && !getSafeHttpsUrl(mediaUrl)) {
      setFeedbackError('Please use a valid HTTPS URL for the attached media.');
      return;
    }

    setSubmittingFeedback(true);
    try {
      const payload = {
        recipeId,
        comment: comment.trim(),
        senderName: isAuthenticated ? undefined : senderName.trim(),
        senderEmail: isAuthenticated ? undefined : senderEmail.trim(),
      };
      if (rating) payload.rating = rating;
      if (mediaUrl.trim()) payload.mediaUrl = mediaUrl.trim();

      const res = await feedbackApi.create(payload);
      if (res.data?.success) {
        setFeedbackSuccess('Thank you! Your feedback has been posted.');
        setComment('');
        setMediaUrl('');
        setRating(null);
        if (!isAuthenticated) {
          setSenderName('');
          setSenderEmail('');
        }
        onPosted?.();
      } else {
        setFeedbackError(res.data?.message || 'Failed to submit feedback.');
      }
    } catch (err) {
      setFeedbackError(err.response?.data?.message || 'Error submitting feedback.');
    } finally {
      setSubmittingFeedback(false);
    }
  };

  const ratings = feedbacks.filter((f) => f.rating > 0).map((f) => f.rating);
  const averageRating = ratings.length > 0
    ? (ratings.reduce((a, b) => a + b, 0) / ratings.length).toFixed(1)
    : null;

  return (
    <div
      className="p-4 p-md-5 mb-4"
      style={{
        backgroundColor: 'var(--dp-color-surface)',
        border: '1px solid var(--dp-color-rule)',
      }}
    >
      <div className="roman-numeral mb-1">CRITIQUE &amp; INQUIRIES</div>
      <h3 className="brand-font mb-4 text-dark d-flex align-items-center gap-2">
        Recipe Feedback &amp; Reviews ({feedbacks.length})
      </h3>

      <div
        className="p-4 mb-4"
        style={{
          backgroundColor: 'var(--dp-color-ground-2)',
          border: '1px solid var(--dp-color-panel-line)',
        }}
      >
        <h5 className="brand-font mb-1 text-dark">Leave your feedback</h5>
        <p className="small text-muted mb-3">
          Did you try this recipe? Let Chef James and the community know your thoughts!
        </p>

        {feedbackSuccess && (
          <div className="alert alert-success small py-2 mb-3" style={{ borderRadius: 0 }}>
            {feedbackSuccess}
          </div>
        )}
        {feedbackError && (
          <div className="alert alert-danger small py-2 mb-3" style={{ borderRadius: 0 }}>
            {feedbackError}
          </div>
        )}

        <form onSubmit={handleFeedbackSubmit}>
          {!isAuthenticated && (
            <div className="row g-3 mb-3">
              <div className="col-md-6">
                <input
                  type="text"
                  className="form-control"
                  placeholder="Your Name *"
                  aria-label="Your name"
                  value={senderName}
                  onChange={(e) => setSenderName(e.target.value)}
                  required
                />
              </div>
              <div className="col-md-6">
                <input
                  type="email"
                  className="form-control"
                  placeholder="Your Email *"
                  aria-label="Your email"
                  value={senderEmail}
                  onChange={(e) => setSenderEmail(e.target.value)}
                  required
                />
              </div>
            </div>
          )}

          <div className="mb-3 d-flex flex-wrap align-items-center gap-2">
            <span className="small font-monospace text-uppercase text-muted" style={{ fontSize: '0.75rem' }}>
              Culinary Rating *:
            </span>
            <div className="d-flex align-items-center gap-1" role="radiogroup" aria-label="Culinary Rating">
              {STAR_COUNT.map((star) => (
                <button
                  key={star}
                  type="button"
                  className="btn p-0 border-0 bg-transparent font-monospace"
                  style={{
                    cursor: 'pointer',
                    fontSize: '1.25rem',
                    lineHeight: 1,
                    color: (hoverRating || rating) >= star ? 'var(--dp-color-accent)' : 'var(--dp-color-ink-2)',
                  }}
                  onClick={() => setRating(star)}
                  onMouseEnter={() => setHoverRating(star)}
                  onMouseLeave={() => setHoverRating(0)}
                  aria-label={`${star} star`}
                >
                  ★
                </button>
              ))}
            </div>
            <span className="small text-muted font-monospace ms-1" style={{ fontSize: '0.8rem' }}>
              {rating ? `(${rating} / 5 ${ratingWord(rating)})` : '(Optional Rating)'}
            </span>
          </div>

          <div className="mb-3">
            <textarea
              className="form-control"
              rows="3"
              placeholder="Write your review or questions..."
              aria-label="Your review or questions"
              value={comment}
              onChange={(e) => setComment(e.target.value)}
              required
            ></textarea>
          </div>

          <div className="mb-3">
            <label className="form-label small text-muted font-monospace text-uppercase mb-1" style={{ fontSize: '0.75rem' }} htmlFor="practicedDishMediaUrl">
              Attach Practiced Dish Photo / Video URL (Optional)
            </label>
            <input
              id="practicedDishMediaUrl"
              type="url"
              className="form-control form-control-sm"
              style={{ borderColor: 'var(--dp-color-panel-line)', borderRadius: 0 }}
              placeholder="Attach Practiced Dish Photo / Video URL (https://...)"
              aria-label="Attach Practiced Dish Photo / Video URL"
              value={mediaUrl}
              onChange={(e) => setMediaUrl(e.target.value)}
            />
            {getSafeHttpsUrl(mediaUrl) && (
              <div className="mt-2 p-2 border d-inline-block" style={{ maxWidth: '200px', backgroundColor: 'var(--dp-color-surface)' }}>
                <span className="small font-monospace text-muted d-block mb-1" style={{ fontSize: '0.7rem' }}>Preview Attachment:</span>
                <img
                  src={getSafeHttpsUrl(mediaUrl)}
                  alt="User Dish Preview"
                  className="img-fluid"
                  onError={(e) => { e.currentTarget.style.display = 'none'; }}
                  style={{ maxHeight: '120px', objectFit: 'cover' }}
                />
              </div>
            )}
          </div>

          <button
            type="submit"
            disabled={submittingFeedback}
            className="btn btn-primary btn-sm px-4 fw-semibold d-inline-flex align-items-center gap-2"
            style={{
              backgroundColor: 'var(--dp-color-field)',
              color: 'var(--dp-color-on-field)',
              letterSpacing: '0.14em',
              borderRadius: 0,
            }}
          >
            {submittingFeedback ? 'Submitting...' : 'Post Feedback'}
          </button>
        </form>
      </div>

      {feedbacks.length > 0 && (
        <div
          className="p-3 mb-4 d-flex flex-wrap align-items-center justify-content-between gap-3"
          style={{
            backgroundColor: 'var(--dp-color-ground-2)',
            border: '1px solid var(--dp-color-panel-line)',
          }}
        >
          <div className="d-flex align-items-center gap-3">
            <div className="brand-font display-6 fw-bold text-dark m-0">{averageRating || '5.0'}</div>
            <div>
              <div className="d-flex align-items-center gap-1 font-monospace" style={{ color: 'var(--dp-color-accent)' }}>
                {STAR_COUNT.map((s) => (
                  <span key={s} style={{ opacity: s <= Math.round(Number(averageRating || 5)) ? 1 : 0.3 }}>★</span>
                ))}
              </div>
              <div className="small font-monospace text-muted mt-1" style={{ fontSize: '0.75rem' }}>
                Based on {feedbacks.length} critique{feedbacks.length > 1 ? 's' : ''} &amp; creations
              </div>
            </div>
          </div>
          <span
            className="badge font-monospace text-uppercase px-3 py-2"
            style={{ backgroundColor: 'var(--dp-color-field)', color: 'var(--dp-color-accent)', borderRadius: 0 }}
          >
            Verified Community Atelier
          </span>
        </div>
      )}

      <div className="d-flex flex-column gap-3">
        {feedbacks.length > 0 ? (
          feedbacks.map((f) => (
            <div
              key={f.feedbackId}
              className="p-3"
              style={{
                backgroundColor: 'var(--dp-color-ground)',
                border: '1px solid var(--dp-color-rule)',
              }}
            >
              <div className="d-flex justify-content-between align-items-center mb-1">
                <div className="d-flex align-items-center gap-2">
                  <span className="fw-semibold text-dark small">{f.senderName}</span>
                  {f.rating > 0 && (
                    <div className="d-flex align-items-center gap-1 font-monospace small" style={{ color: 'var(--dp-color-accent)' }}>
                      {STAR_COUNT.map((s) => (
                        <span key={s} style={{ opacity: s <= f.rating ? 1 : 0.3 }}>★</span>
                      ))}
                    </div>
                  )}
                </div>
                <span className="small text-muted font-monospace" style={{ fontSize: '0.75rem' }}>
                  {new Date(f.createdAt).toLocaleDateString()}
                </span>
              </div>
              <p className="small m-0" style={{ color: 'var(--dp-color-ink-2)', lineHeight: '1.6' }}>{f.comment}</p>
              {getSafeHttpsUrl(f.mediaUrl) && (
                <div className="mt-3 pt-2 border-top" style={{ borderColor: 'var(--dp-color-panel-line)' }}>
                  <div className="small font-monospace text-uppercase text-muted mb-1" style={{ fontSize: '0.7rem' }}>
                    Practiced Dish Creation:
                  </div>
                  <div style={{ maxWidth: '280px', border: '1px solid var(--dp-color-accent)', backgroundColor: 'var(--dp-color-field)' }}>
                    <img
                      src={getSafeHttpsUrl(f.mediaUrl)}
                      alt={`Creation by ${f.senderName}`}
                      className="img-fluid"
                      style={{ maxHeight: '180px', width: '100%', objectFit: 'cover' }}
                      onError={(e) => { e.currentTarget.parentElement.style.display = 'none'; }}
                    />
                  </div>
                </div>
              )}
            </div>
          ))
        ) : (
          <div className="text-muted small text-center py-3">
            No feedback left yet. Be the first to review!
          </div>
        )}
      </div>
    </div>
  );
};

export default RecipeFeedbackSection;
