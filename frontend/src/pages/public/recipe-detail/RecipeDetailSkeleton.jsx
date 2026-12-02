import React from 'react';

export const RecipeDetailSkeleton = () => {
  return (
    <div className="container py-5 luxury-recipe-detail" role="status" aria-label="Loading culinary recipe">
      <div className="mb-4">
        <div className="culinary-skeleton-block mb-3" style={{ width: '220px', height: '1.25rem' }} />
        <div className="culinary-skeleton-block mb-3" style={{ width: '70%', height: '3rem' }} />
      </div>
      <div className="culinary-skeleton-block mb-5" style={{ aspectRatio: '21/9', width: '100%' }} />
      <div className="row g-5">
        <div className="col-lg-5">
          <div className="p-4" style={{ backgroundColor: 'var(--dp-color-surface)', border: '1px solid var(--dp-color-rule)' }}>
            <div className="culinary-skeleton-block mb-3" style={{ width: '50%', height: '1.5rem' }} />
            <div className="culinary-skeleton-block mb-2" style={{ width: '90%', height: '1rem' }} />
            <div className="culinary-skeleton-block mb-2" style={{ width: '80%', height: '1rem' }} />
            <div className="culinary-skeleton-block mb-2" style={{ width: '85%', height: '1rem' }} />
          </div>
        </div>
        <div className="col-lg-7">
          <div className="p-4" style={{ backgroundColor: 'var(--dp-color-surface)', border: '1px solid var(--dp-color-rule)' }}>
            <div className="culinary-skeleton-block mb-3" style={{ width: '60%', height: '1.5rem' }} />
            <div className="culinary-skeleton-block mb-3" style={{ width: '100%', height: '1rem' }} />
            <div className="culinary-skeleton-block mb-3" style={{ width: '95%', height: '1rem' }} />
          </div>
        </div>
      </div>
      <span className="visually-hidden">Loading recipe details...</span>
    </div>
  );
};

export default RecipeDetailSkeleton;
