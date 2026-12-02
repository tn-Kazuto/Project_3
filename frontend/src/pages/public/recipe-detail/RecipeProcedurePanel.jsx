import React from 'react';
import { PreviewGateCard } from '../../../components/common/PreviewGateCard';
import { toRoman } from './recipeDetailData';

const teaserMaskStyle = {
  filter: 'blur(3.5px)',
  opacity: 0.35,
  userSelect: 'none',
  maskImage: 'linear-gradient(to bottom, rgba(0,0,0,1) 0%, rgba(0,0,0,0) 100%)',
  WebkitMaskImage: 'linear-gradient(to bottom, rgba(0,0,0,1) 0%, rgba(0,0,0,0) 100%)',
};

const stepIndexStyle = {
  minWidth: '2.5rem',
  fontSize: '1.1rem',
  color: 'var(--dp-color-accent)',
};

export const RecipeProcedurePanel = ({
  isPreview,
  visibleSteps,
  stepListLength,
  hiddenTeaser,
  isAuthenticated,
  returnTo,
}) => {
  return (
    <div className="col-lg-7">
      <div
        className="p-4 h-100"
        style={{
          backgroundColor: 'var(--dp-color-surface)',
          border: '1px solid var(--dp-color-rule)',
        }}
      >
        <div className="roman-numeral mb-1" style={{ fontSize: '0.9rem' }}>METHODOLOGY</div>
        <h2 className="brand-font h4 mb-3 pb-2 border-bottom" style={{ borderColor: 'var(--dp-color-rule)' }}>
          Cooking Procedure
        </h2>
        <div className="d-flex flex-column gap-3">
          {visibleSteps.map((step, idx) => (
            <div
              key={idx}
              className="d-flex gap-3 py-2"
              style={{
                borderBottom: (idx !== visibleSteps.length - 1 || isPreview) ? '1px solid var(--dp-color-rule)' : 'none',
              }}
            >
              <span className="roman-numeral flex-shrink-0 pt-1" style={stepIndexStyle}>
                {toRoman(idx + 1)}.
              </span>
              <p className="m-0 small pt-1" style={{ color: 'var(--dp-color-ink)', lineHeight: '1.75' }}>
                {step}
              </p>
            </div>
          ))}

          {isPreview && (
            <div
              className="d-flex gap-3 py-2 position-relative"
              style={teaserMaskStyle}
              aria-hidden="true"
            >
              <span className="roman-numeral flex-shrink-0 pt-1" style={stepIndexStyle}>
                {stepListLength > 1 ? `${toRoman(visibleSteps.length + 1)}.` : '...'}
              </span>
              <p className="m-0 small pt-1" style={{ color: 'var(--dp-color-ink)', lineHeight: '1.75' }}>
                {hiddenTeaser || 'Refine heat reduction, emulsify the finishing jus, and plate cleanly to 5-star atelier standards...'}
              </p>
            </div>
          )}
        </div>
        {isPreview && (
          <PreviewGateCard returnTo={returnTo} isAuthenticated={isAuthenticated} />
        )}
      </div>
    </div>
  );
};

export default RecipeProcedurePanel;
