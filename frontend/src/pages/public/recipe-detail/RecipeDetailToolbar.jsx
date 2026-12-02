import React from 'react';
import { Link } from 'react-router-dom';

const actionButtonStyle = {
  borderColor: 'var(--dp-color-rule)',
  color: 'var(--dp-color-ink)',
  borderRadius: 0,
  fontSize: '0.75rem',
  letterSpacing: '0.12em',
};

export const RecipeDetailToolbar = ({
  isPreview = false,
  copiedLink = false,
  onShareFacebook,
  onCopyLink,
  returnTo,
}) => {
  return (
    <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-4 print-hide">
      <Link
        to="/recipes"
        className="text-decoration-none small d-inline-flex align-items-center gap-2 gold-underline text-uppercase fw-semibold"
        style={{ letterSpacing: '0.14em', color: 'var(--dp-color-ink-2)' }}
      >
        <span>&larr; Back to Culinary Library</span>
      </Link>
      <div className="d-flex flex-wrap align-items-center gap-2">
        <button
          type="button"
          onClick={onShareFacebook}
          className="btn btn-sm d-inline-flex align-items-center gap-2 font-monospace text-uppercase"
          style={{
            backgroundColor: 'var(--dp-color-facebook)',
            color: 'var(--dp-color-on-field)',
            border: 'none',
            borderRadius: 0,
            fontSize: '0.75rem',
            letterSpacing: '0.12em',
          }}
          title="Share this recipe to Facebook"
        >
          <span>Share on Facebook</span>
        </button>

        <button
          type="button"
          onClick={onCopyLink}
          className="btn btn-sm btn-outline-secondary d-inline-flex align-items-center gap-2 font-monospace text-uppercase"
          style={actionButtonStyle}
          title="Copy recipe link to clipboard"
        >
          <span>{copiedLink ? 'Link Copied!' : 'Copy Link'}</span>
        </button>

        {!isPreview ? (
          <button
            type="button"
            onClick={() => window.print()}
            className="btn btn-sm btn-outline-secondary d-inline-flex align-items-center gap-2 font-monospace text-uppercase"
            style={actionButtonStyle}
          >
            <span>Print Culinary Card</span>
          </button>
        ) : (
          <Link
            to="/register"
            state={{ from: returnTo }}
            className="btn btn-sm btn-outline-dark d-inline-flex align-items-center gap-2 font-monospace text-uppercase"
            style={{ ...actionButtonStyle, borderColor: 'var(--dp-color-accent)' }}
          >
            <span>Register to Print Full Card</span>
          </Link>
        )}
      </div>
    </div>
  );
};

export default RecipeDetailToolbar;
