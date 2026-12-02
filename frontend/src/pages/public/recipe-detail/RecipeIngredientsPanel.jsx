import React, { useState } from 'react';
import { PreviewGateCard } from '../../../components/common/PreviewGateCard';
import { getPairingNote } from './recipeDetailData';

const teaserMaskStyle = {
  filter: 'blur(3.5px)',
  opacity: 0.35,
  userSelect: 'none',
  maskImage: 'linear-gradient(to bottom, rgba(0,0,0,1) 0%, rgba(0,0,0,0) 100%)',
  WebkitMaskImage: 'linear-gradient(to bottom, rgba(0,0,0,1) 0%, rgba(0,0,0,0) 100%)',
};

export const RecipeIngredientsPanel = ({
  recipe,
  isPreview,
  visibleIngredients,
  hiddenTeaser,
  isAuthenticated,
  returnTo,
}) => {
  const [preppedIngredients, setPreppedIngredients] = useState({});
  const togglePrepped = (idx) => setPreppedIngredients((prev) => ({ ...prev, [idx]: !prev[idx] }));

  return (
    <div className="col-lg-5">
      <div
        className="p-4 h-100"
        style={{
          backgroundColor: 'var(--dp-color-ground-2)',
          border: '1px solid var(--dp-color-panel-line)',
        }}
      >
        <div className="roman-numeral mb-1" style={{ fontSize: '0.9rem' }}>COMPONENT LIST</div>
        <h2 className="brand-font h4 mb-3 pb-2 border-bottom" style={{ borderColor: 'var(--dp-color-panel-line)' }}>
          Ingredients
        </h2>
        <div className="d-flex justify-content-between align-items-center mb-2">
          <span className="small text-muted font-monospace" style={{ fontSize: '0.72rem' }}>
            MISE EN PLACE (CLICK TO CHECK OFF)
          </span>
          {Object.values(preppedIngredients).some(Boolean) && (
            <button
              type="button"
              onClick={() => setPreppedIngredients({})}
              className="btn btn-link btn-sm p-0 text-decoration-none font-monospace"
              style={{ fontSize: '0.7rem', color: 'var(--dp-color-ink-2)' }}
            >
              [Reset]
            </button>
          )}
        </div>
        <ul className="list-unstyled d-flex flex-column gap-0 mb-0">
          {visibleIngredients.map((item, idx) => {
            const isPrepped = Boolean(preppedIngredients[idx]);
            return (
              <li
                key={idx}
                onClick={() => togglePrepped(idx)}
                role="checkbox"
                aria-checked={isPrepped}
                tabIndex={0}
                onKeyDown={(e) => {
                  if (e.key === ' ' || e.key === 'Enter') {
                    e.preventDefault();
                    togglePrepped(idx);
                  }
                }}
                className={`mise-en-place-item d-flex align-items-start gap-2 py-2 ${isPrepped ? 'is-prepped' : ''}`}
                style={{
                  borderBottom: '1px solid var(--dp-color-panel-line)',
                  color: 'var(--dp-color-ink)',
                  fontSize: '0.92rem',
                  cursor: 'pointer',
                }}
              >
                <span className="font-monospace mt-1" style={{ color: isPrepped ? 'var(--dp-color-accent)' : 'var(--dp-color-ink-2)' }}>
                  {isPrepped ? '✓' : '•'}
                </span>
                <span>{item}</span>
              </li>
            );
          })}

          {isPreview && (
            <li
              className="d-flex align-items-start gap-2 py-2"
              style={teaserMaskStyle}
              aria-hidden="true"
            >
              <span className="font-monospace mt-1" style={{ color: 'var(--dp-color-ink-2)' }}>•</span>
              <span>
                {hiddenTeaser || 'Remaining reserve ingredients and precise atelier measurements...'}
              </span>
            </li>
          )}
        </ul>

        {isPreview && (
          <PreviewGateCard
            compact
            returnTo={returnTo}
            isAuthenticated={isAuthenticated}
            compactMessage="Want to see all ingredients? Register to unlock the full list."
          />
        )}

        <div className="sommelier-note-card mt-4">
          <div className="small font-monospace text-uppercase fw-bold mb-1" style={{ color: 'var(--dp-color-accent-text)', fontSize: '0.72rem', letterSpacing: '0.12em' }}>
            🍷 Cellar &amp; Pairing Recommendation
          </div>
          <p className="small mb-0" style={{ color: 'var(--dp-color-ink)', lineHeight: '1.55', fontStyle: 'italic' }}>
            {getPairingNote(recipe.categoryName)}
          </p>
        </div>
      </div>
    </div>
  );
};

export default RecipeIngredientsPanel;
