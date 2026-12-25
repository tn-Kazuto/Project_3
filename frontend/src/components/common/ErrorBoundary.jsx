import React from 'react';
import { Link } from 'react-router-dom';

export class ErrorBoundary extends React.Component {
  constructor(props) {
    super(props);
    this.state = { hasError: false };
    this.handleReset = this.handleReset.bind(this);
  }

  static getDerivedStateFromError() {
    return { hasError: true };
  }

  componentDidCatch(error, errorInfo) {
    console.error('Unhandled UI error caught by ErrorBoundary:', error, errorInfo);
  }

  handleReset() {
    this.setState({ hasError: false });
  }

  render() {
    if (this.state.hasError) {
      return (
        <main className="container py-5 text-center" role="alert">
          <h1 className="h3 mb-3">Something went wrong</h1>
          <p className="text-muted mb-4">
            We encountered an unexpected display error. You can try again or return to the home page.
          </p>
          <div className="d-flex justify-content-center gap-3 flex-wrap">
            <button type="button" className="btn btn-dark" onClick={this.handleReset}>
              Try Again
            </button>
            <Link to="/" className="btn btn-outline-dark" onClick={this.handleReset}>
              Return Home
            </Link>
          </div>
        </main>
      );
    }

    return this.props.children;
  }
}

export default ErrorBoundary;
