import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import 'bootstrap/dist/css/bootstrap.min.css';
import './styles/custom.css';
import App from './App.jsx';

window.addEventListener('vite:preloadError', (event) => {
  const key = `vite_preload_retry_${window.location.pathname}`;
  const lastRetry = Number(window.sessionStorage.getItem(key) || 0);
  if (Date.now() - lastRetry > 5000) {
    event.preventDefault();
    window.sessionStorage.setItem(key, String(Date.now()));
    window.location.reload();
  }
});

createRoot(document.getElementById('root')).render(
  <StrictMode>
    <App />
  </StrictMode>,
);

