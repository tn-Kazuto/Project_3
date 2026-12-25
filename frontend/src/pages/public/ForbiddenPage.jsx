import React from 'react';
import { Link } from 'react-router-dom';

export const ForbiddenPage = () => (
  <div className="container py-5 my-5 text-center">
    <div className="row justify-content-center">
      <div className="col-md-8 col-lg-6">
        <h1 className="brand-font display-1 mb-2">
          403
        </h1>
        <h2 className="brand-font h3 mb-3">Access denied</h2>
        <p className="lead text-muted mb-4">
          You do not have permission to view this page.
        </p>
        <Link to="/" className="btn btn-primary btn-lg">
          Return to Home
        </Link>
      </div>
    </div>
  </div>
);

export default ForbiddenPage;
