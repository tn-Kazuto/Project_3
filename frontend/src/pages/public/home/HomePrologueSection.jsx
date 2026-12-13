import React from 'react';
import { Link } from 'react-router-dom';
import { getSafeMediaUrl } from '../../../utils/safeUrl';

const HERO_STATS = [
  { value: '04', label: 'Culinary Pillars' },
  { value: '02', label: 'Weekend Class Days' },
  { value: '$10', label: 'Monthly Club' },
  { value: '$100', label: 'Yearly Club' },
];

export const HomePrologueSection = ({ fallbackImage, featuredRecipe = null, loading = false }) => {
  const imageSrc = getSafeMediaUrl(featuredRecipe?.imageUrl)
    || getSafeMediaUrl(featuredRecipe?.thumbnailUrl)
    || fallbackImage;

  return (
    <section className="hp-hero" aria-labelledby="home-title">
      <div className="container">
        <div className="hp-hero__grid">
          {/* Editorial column */}
          <div className="hp-hero__content" data-reveal>
            <div className="hp-hero__kicker">
              <span className="roman-numeral">I &middot; PROLOGUE</span>
              <span className="hp-hero__role">5-Star Executive Chef &middot; Author &middot; Host</span>
            </div>

            <h1 id="home-title" className="hp-hero__title brand-font">
              Chef James Thew
            </h1>

            <p className="hp-hero__lead drop-cap">
              Explore 5-star culinary techniques, artisanal recipes, and weekend masterclasses hosted by
              Executive Chef James Thew across Juices, Vegetarian, Non-Vegetarian, and Italian cuisines.
            </p>

            <div className="hp-hero__actions">
              <Link to="/recipes" className="btn btn-primary btn-lg px-4">
                Explore Recipes
              </Link>
              <Link to="/register" className="btn btn-outline-secondary btn-lg px-4">
                Join Member Club ($10/mo)
              </Link>
            </div>

            <div className="hp-hero__stats" role="group" aria-label="Atelier highlights">
              {HERO_STATS.map((stat) => (
                <div className="hp-stat" key={stat.label}>
                  <span className="hp-stat__value">{stat.value}</span>
                  <span className="hp-stat__label">{stat.label}</span>
                </div>
              ))}
            </div>
          </div>

          {/* Visual column */}
          <div className="hp-hero__visual" data-reveal>
            {loading ? (
              <div className="hp-featured" aria-hidden="true">
                <div className="culinary-skeleton-block" style={{ aspectRatio: '4 / 3' }} />
                <div className="hp-featured__body">
                  <div className="culinary-skeleton-block" style={{ height: '0.8rem', width: '45%' }} />
                  <div className="culinary-skeleton-block" style={{ height: '1.3rem', width: '80%' }} />
                </div>
              </div>
            ) : (
              <Link
                to={featuredRecipe ? `/recipes/${featuredRecipe.recipeId}` : '/recipes'}
                className="hp-featured"
                aria-label="Open the featured recipe from the repertoire"
              >
                <span className="hp-featured__media">
                  <img
                    src={imageSrc}
                    alt="Featured dish from the Chef James Thew culinary repertoire"
                    width="1200"
                    height="900"
                    fetchPriority="high"
                    onError={(event) => {
                      event.currentTarget.onerror = null;
                      if (fallbackImage) event.currentTarget.src = fallbackImage;
                    }}
                  />
                  <span className="hp-featured__tag">
                    {featuredRecipe ? 'Latest Free Recipe' : 'The Grand Palace Atelier'}
                  </span>
                </span>

                <span className="hp-featured__body">
                  <span className="hp-featured__meta">
                    <span>{featuredRecipe?.categoryName || 'Haute Cuisine'}</span>
                    <span>By Chef James Thew</span>
                  </span>
                  <span className="hp-featured__caption">
                    {featuredRecipe
                      ? 'A signature from the repertoire, ready to be recreated in your kitchen.'
                      : 'Fifth Avenue Atelier Suite \u00b7 Private Chef Residence \u00b7 Est. 2012'}
                  </span>
                  <span className="hp-featured__cta">
                    {featuredRecipe ? 'Open the recipe \u2192' : 'Explore the repertoire \u2192'}
                  </span>
                </span>
              </Link>
            )}
          </div>
        </div>
      </div>
    </section>
  );
};

export default HomePrologueSection;
