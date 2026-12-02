import React from 'react';
import { Link } from 'react-router-dom';

export const RecipeLockedStream = ({ returnTo }) => {
  return (
    <div className="mb-5">
      <div className="d-flex align-items-center justify-content-between mb-2">
        <div className="roman-numeral" style={{ fontSize: '0.85rem' }}>
          CHEF JAMES THEW · MASTERCLASS BROADCAST [VIP STREAM]
        </div>
        <span
          className="badge font-monospace text-uppercase"
          style={{ backgroundColor: 'var(--dp-color-accent)', color: 'var(--dp-color-on-field)', borderRadius: 0 }}
        >
          LOCKED STREAM
        </span>
      </div>
      <div
        className="p-4 p-md-5 text-center d-flex flex-column align-items-center justify-content-center"
        style={{
          backgroundColor: 'var(--dp-color-field)',
          border: '2px solid var(--dp-color-accent)',
          color: 'var(--dp-color-on-field)',
          minHeight: '220px',
        }}
      >
        <div className="roman-numeral mb-2" style={{ color: 'var(--dp-color-accent)' }}>MEMBERS EXCLUSIVE</div>
        <h3 className="brand-font h4 text-white mb-2">VIP Members-Only Masterclass Video</h3>
        <p className="small max-w-600 mb-3" style={{ color: 'var(--dp-color-on-field-2)', lineHeight: '1.65' }}>
          High-definition culinary masterclasses hosted directly by Chef James Thew are reserved for registered members. Register now to unlock the full video and recipe.
        </p>
        <Link
          to="/register"
          state={{ from: returnTo }}
          className="btn btn-primary text-uppercase font-monospace btn-sm"
          style={{ letterSpacing: '0.12em', padding: '0.6rem 1.5rem' }}
        >
          Want to Continue? Unlock Video ($10/mo)
        </Link>
      </div>
    </div>
  );
};

export default RecipeLockedStream;
