import React from 'react';
import { Link } from 'react-router-dom';
import { RecipeCard } from '../../../components/common/RecipeCard';

const CardSkeleton = () => (
  <div className="hp-skeleton-card" aria-hidden="true">
    <div className="culinary-skeleton-block" style={{ aspectRatio: '16 / 10' }} />
    <div className="culinary-skeleton-block hp-skeleton-line" style={{ width: '70%' }} />
    <div className="culinary-skeleton-block hp-skeleton-line" style={{ width: '45%' }} />
    <div className="culinary-skeleton-block hp-skeleton-line" style={{ width: '88%' }} />
  </div>
);

export const HomeRepertoireSection = ({
  recipes,
  memberPreviews = [],
  isAuthenticated = false,
  fallbackImage,
  loading = false,
}) => {
  return (
    <section className="hp-section hp-section--compact-top" style={{ backgroundColor: 'var(--dp-color-ground)' }} aria-labelledby="home-free-recipes">
      <div className="container">
        <div className="hp-section__head" data-reveal>
          <div>
            <div className="roman-numeral mb-1">III &middot; REPERTOIRE</div>
            <h2 id="home-free-recipes" className="hp-title hp-section__title">Latest Free Recipes</h2>
          </div>
          <Link to="/recipes" className="hp-link">Explore All Recipes</Link>
        </div>

        {loading ? (
          <div className="hp-card-grid">
            {[0, 1, 2, 3].map((key) => <CardSkeleton key={key} />)}
          </div>
        ) : recipes.length > 0 ? (
          <div className="hp-card-grid">
            {recipes.map((recipe) => (
              <RecipeCard key={recipe.recipeId} recipe={recipe} fallbackImage={fallbackImage} />
            ))}
          </div>
        ) : (
          <div className="hp-empty" role="status">
            <p>No recipes posted yet. Be the first to share your culinary creation!</p>
            <Link to="/recipes" className="hp-link">Browse the library</Link>
          </div>
        )}

        {memberPreviews.length > 0 && (
          <div style={{ marginTop: 'clamp(2.5rem, 6vw, 4.5rem)' }}>
            <div className="hp-section__head" data-reveal>
              <div>
                <div className="roman-numeral mb-1" style={{ color: 'var(--dp-color-accent)' }}>
                  MEMBERS ATELIER &middot; EXCLUSIVE VAULT
                </div>
                <h3 className="hp-title hp-section__title" style={{ fontSize: 'clamp(1.8rem, 3.6vw, 2.6rem)' }}>
                  Exclusive Member Recipes
                </h3>
              </div>
              <Link to="/recipes" className="hp-link">Explore Member Recipes</Link>
            </div>

            <div className="hp-card-grid">
              {memberPreviews.map((recipe) => (
                <RecipeCard
                  key={recipe.recipeId}
                  recipe={recipe}
                  fallbackImage={fallbackImage}
                  teaser={!isAuthenticated || recipe.accessLevel === 'PREVIEW'}
                />
              ))}
            </div>
          </div>
        )}
      </div>
    </section>
  );
};

export default HomeRepertoireSection;
