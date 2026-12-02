import React from 'react';
import { Link } from 'react-router-dom';
import { PreviewRecipeImage } from '../../../components/common/PreviewRecipeImage';
import { FALLBACK_RECIPE_IMAGE, CULINARY_SVG_PLACEHOLDER } from '../home/homeData';
import { RecipeVideoPlayer } from './RecipeVideoPlayer';
import { RecipeLockedStream } from './RecipeLockedStream';

const tierBadgeStyle = (isFree) => ({
  backgroundColor: isFree ? 'var(--dp-color-success)' : 'var(--dp-color-field)',
  color: 'var(--dp-color-on-field)',
  borderRadius: 0,
});

export const RecipeHeroPanel = ({ recipe, isPreview, returnTo }) => {
  const showLockedStream = isPreview && (
    recipe.contentType === 'VIDEO'
    || recipe.contentType === 'TALKSHOW'
    || recipe.contentType === 'LIVESHOW'
    || Boolean(recipe.videoUrl)
  );

  const headerContent = (
    <>
      <div className="d-flex flex-wrap justify-content-between align-items-start gap-2 mb-3">
        <div className="d-flex flex-wrap align-items-center gap-2">
          <span className="badge bg-light text-dark border font-monospace">
            {recipe.categoryName}
          </span>
          <span className="badge font-monospace" style={tierBadgeStyle(recipe.isFree)}>
            {recipe.isFree ? 'Free Access' : 'Members Only'}
          </span>
          {recipe.contentType === 'VIDEO' && (
            <span
              className="badge font-monospace text-uppercase"
              style={{ backgroundColor: 'var(--dp-color-accent)', color: 'var(--dp-color-on-field)', borderRadius: 0 }}
            >
              Video Masterclass
            </span>
          )}
          {recipe.contentType === 'TALKSHOW' && (
            <span
              className="badge font-monospace text-uppercase"
              style={{ backgroundColor: 'var(--dp-color-info)', color: 'var(--dp-color-on-field)', borderRadius: 0 }}
            >
              Culinary Talkshow
            </span>
          )}
          {recipe.contentType === 'LIVESHOW' && (
            <span
              className="badge font-monospace text-uppercase"
              style={{ backgroundColor: 'var(--dp-color-live)', color: 'var(--dp-color-on-field)', borderRadius: 0 }}
            >
              Live Show
            </span>
          )}
        </div>
        <div className="small d-flex flex-wrap align-items-center gap-3 text-muted font-monospace">
          <span>By {recipe.authorName}</span>
          <span>{new Date(recipe.createdAt).toLocaleDateString()}</span>
          <span>{recipe.shareCount || 0} Shares</span>
        </div>
      </div>

      <h1 className="brand-font display-6 mb-3 text-dark" style={{ letterSpacing: '-0.015em' }}>
        {recipe.title}
      </h1>

      {isPreview && (
        <div
          className="p-3 mb-3 d-flex align-items-center justify-content-between flex-wrap gap-2"
          role="status"
          style={{ backgroundColor: 'var(--dp-color-ground-2)', borderLeft: '3px solid var(--dp-color-accent)' }}
        >
          <div>
            <strong className="d-block text-dark mb-1">Exclusive Member Recipe</strong>
            <span className="small text-muted">Complimentary culinary preview. Subscribe to Chef James Thew Atelier to unlock the entire methodology and video masterclass.</span>
          </div>
          <Link
            to="/register"
            state={{ from: returnTo }}
            className="btn btn-sm btn-primary font-monospace text-uppercase"
            style={{ letterSpacing: '0.08em', fontSize: '0.75rem' }}
          >
            Subscribe &amp; Unlock
          </Link>
        </div>
      )}

      <div
        className="d-flex flex-wrap align-items-center gap-3 py-2 px-3 small"
        style={{ backgroundColor: 'var(--dp-color-ground-2)', border: '1px solid var(--dp-color-panel-line)' }}
      >
        <div>
          <span className="text-muted font-monospace me-1">CATEGORY:</span>
          <strong className="text-dark font-monospace">{recipe.categoryName}</strong>
        </div>
        <span className="text-muted opacity-50">&bull;</span>
        <div>
          <span className="text-muted font-monospace me-1">TIER:</span>
          <span className="badge font-monospace" style={tierBadgeStyle(recipe.isFree)}>
            {recipe.isFree ? 'Free Access' : 'Members Only'}
          </span>
        </div>
        <span className="text-muted opacity-50">&bull;</span>
        <div>
          <span className="text-muted font-monospace me-1">FORMAT:</span>
          <strong className="text-dark font-monospace">{recipe.contentType || 'ARTICLE'}</strong>
        </div>
        <span className="text-muted opacity-50">&bull;</span>
        <div>
          <span className="text-muted font-monospace me-1">AUTHOR:</span>
          <strong className="text-dark font-monospace">{recipe.authorName || 'Chef James Thew'}</strong>
        </div>
      </div>
    </>
  );

  return (
    <>
      {(!recipe.videoUrl || isPreview) ? (
        <div className="row g-4 align-items-center mb-4">
          <div className="col-lg-4">
            <PreviewRecipeImage
              src={recipe.imageUrl || FALLBACK_RECIPE_IMAGE}
              alt={recipe.title}
              fallbackSrc={CULINARY_SVG_PLACEHOLDER}
              blurred={isPreview}
              actionHref={isPreview ? '/register' : null}
              actionState={isPreview
                ? { from: returnTo, message: 'Register for a membership ($10/mo or $100/yr) to unlock complete recipes and masterclass videos.' }
                : undefined}
              actionLabel="Want to Continue? Register to Unlock →"
              containerClassName="w-100"
              containerStyle={{ aspectRatio: '4 / 3', border: '1px solid var(--dp-color-panel-line)', backgroundColor: 'var(--dp-color-ground-2)' }}
              imgClassName="w-100 h-100"
              imgStyle={{ objectFit: 'cover', objectPosition: 'center' }}
            />
          </div>
          <div className="col-lg-8">
            {headerContent}
          </div>
        </div>
      ) : (
        <div className="mb-4">
          {headerContent}
        </div>
      )}

      {!isPreview && recipe.videoUrl && <RecipeVideoPlayer recipe={recipe} />}
      {showLockedStream && <RecipeLockedStream returnTo={returnTo} />}
    </>
  );
};

export default RecipeHeroPanel;
