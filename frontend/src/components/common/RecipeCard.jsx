import React from 'react';
import { Link } from 'react-router-dom';
import { PreviewRecipeImage } from './PreviewRecipeImage';
import { CULINARY_SVG_PLACEHOLDER } from '../../pages/public/home/homeData';
import './recipe-card.css';

const FORMAT_LABELS = {
  VIDEO: 'Video',
  TALKSHOW: 'Talkshow',
  LIVESHOW: 'Live',
};

const buildExcerpt = (recipe, teaser) => {
  if (teaser) {
    return 'Members-exclusive recipe — open to view this dish, then register to unlock the full recipe.';
  }
  if (recipe.ingredients) {
    const text = String(recipe.ingredients).replace(/\s+/g, ' ').trim();
    return text.length > 110 ? `${text.slice(0, 110)}…` : text;
  }
  return 'Open the recipe to see its ingredients and cooking method.';
};

/**
 * Shared luxury recipe card used across the homepage and catalog.
 * Keeps a single visual contract: media, category/format/access badges, title, excerpt, footer.
 */
export const RecipeCard = ({
  recipe,
  fallbackImage,
  teaser = false,
  gated = false,
  gateState,
  overlayLabel = 'MEMBERS EXCLUSIVE',
  reveal = true,
}) => {
  const href = gated ? '/register' : `/recipes/${recipe.recipeId}`;
  const linkState = gated ? gateState : undefined;
  const imageSrc = recipe.imageUrl || recipe.thumbnailUrl || fallbackImage || CULINARY_SVG_PLACEHOLDER;
  const formatLabel = FORMAT_LABELS[recipe.contentType];

  return (
    <article className="hp-card" {...(reveal ? { 'data-reveal': '' } : {})}>
      <Link to={href} state={linkState} className="hp-card__media" aria-label={`View recipe ${recipe.title}`}>
        <PreviewRecipeImage
          src={imageSrc}
          alt={recipe.title}
          fallbackSrc={CULINARY_SVG_PLACEHOLDER}
          blurred={teaser}
          overlayLabel={overlayLabel}
          containerClassName="hp-card__media-inner"
        />
      </Link>

      <div className="hp-card__body">
        <div className="hp-card__badges">
          <span className="hp-badge hp-badge--category">{recipe.categoryName || 'Repertoire'}</span>
          {formatLabel && (
            <span className={`hp-badge hp-badge--format hp-badge--${recipe.contentType.toLowerCase()}`}>
              {formatLabel}
            </span>
          )}
          <span
            className={`hp-badge hp-badge--access ${recipe.isFree ? 'hp-badge--free' : 'hp-badge--member'}`}
          >
            {recipe.isFree ? 'Free Access' : 'Members Only'}
          </span>
        </div>

        <h4 className="hp-card__title brand-font">
          <Link to={href} state={linkState} className="hp-card__title-link brand-font">
            {recipe.title}
          </Link>
        </h4>
        <p className="hp-card__excerpt">{buildExcerpt(recipe, teaser)}</p>

        <div className="hp-card__footer">
          <span className="hp-card__author">By {recipe.authorName || 'Chef James Thew'}</span>
          <Link to={href} state={linkState} className="hp-card__cta">View Recipe &rarr;</Link>
        </div>
      </div>
    </article>
  );
};

export default RecipeCard;
