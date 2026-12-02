import React from 'react';
import { Link } from 'react-router-dom';

export const RecipeDetailErrorState = ({
  accessDenied = false,
  error = '',
  isAuthenticated = false,
  returnTo,
  onRetry,
}) => {
  return (
    <div className="container py-5 text-center">
      <div
        className="d-inline-block p-5 text-center max-w-600 mx-auto"
        style={{
          backgroundColor: 'var(--dp-color-field)',
          color: 'var(--dp-color-on-field)',
          border: '1px solid var(--dp-color-accent)',
          borderRadius: 0,
        }}
      >
        <div className="roman-numeral mb-2" style={{ color: 'var(--dp-color-accent)', fontSize: '1.1rem' }}>
          {accessDenied ? 'RESERVED ARCHIVE' : 'RECIPE UNAVAILABLE'}
        </div>
        <h3 className="brand-font mb-2 text-white" style={{ fontSize: '1.75rem' }}>
          {accessDenied ? 'Member Exclusive Content' : 'We could not load this recipe'}
        </h3>
        <p className="mb-4" style={{ color: 'var(--dp-color-on-field-2)', lineHeight: '1.65' }}>
          {accessDenied ? 'Sign in or register to unlock the complete recipe.' : error || 'Please try again in a moment.'}
        </p>
        <div className="d-flex flex-wrap justify-content-center gap-3">
          {accessDenied ? (
            isAuthenticated ? (
              <Link to="/profile" className="btn btn-primary">Renew membership</Link>
            ) : (
              <>
                <Link to="/register" state={{ from: returnTo }} className="btn btn-primary">Subscribe &amp; Unlock</Link>
                <Link to="/login" state={{ from: returnTo }} className="btn btn-outline-light">Already a member? Sign in</Link>
              </>
            )
          ) : (
            <button type="button" onClick={onRetry} className="btn btn-primary">Try again</button>
          )}
          <Link to="/recipes" className="btn btn-outline-light">Back to Recipes</Link>
        </div>
      </div>
    </div>
  );
};

export default RecipeDetailErrorState;
