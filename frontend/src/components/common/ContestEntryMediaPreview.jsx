import React from 'react';
import { getSafeMediaUrl } from '../../utils/safeUrl';

const isDirectPlayableVideo = (url) =>
  url.startsWith('/api/upload/') ||
  url.startsWith('/uploads/') ||
  /\.(mp4|webm|mov)(\?.*)?$/i.test(url);

export const ContestEntryMediaPreview = ({ entry }) => {
  if (!entry) return null;

  const safeImage = getSafeMediaUrl(entry.imageUrl);
  const safeVideo = getSafeMediaUrl(entry.videoUrl);
  const safeAttachment = getSafeMediaUrl(entry.attachmentUrl);

  if (!safeImage && !safeVideo && !safeAttachment) {
    return null;
  }

  return (
    <div className="mb-3 d-flex flex-column gap-2">
      {safeImage && (
        <div
          className="border overflow-hidden"
          style={{ borderColor: 'var(--dp-color-panel-line)', backgroundColor: 'var(--dp-color-field)' }}
        >
          <img
            src={safeImage}
            alt={entry.title || 'Submission presentation'}
            loading="lazy"
            className="w-100"
            style={{ maxHeight: '220px', objectFit: 'cover' }}
          />
        </div>
      )}

      {safeVideo && (
        <div
          className="border p-2"
          style={{
            borderColor: 'var(--dp-color-panel-line)',
            backgroundColor: 'var(--dp-color-surface-muted, #fbf9f5)',
          }}
        >
          {isDirectPlayableVideo(safeVideo) ? (
            <video
              src={safeVideo}
              controls
              preload="metadata"
              className="w-100 d-block"
              style={{ maxHeight: '220px', backgroundColor: '#000' }}
            />
          ) : (
            <a
              href={safeVideo}
              target="_blank"
              rel="noopener noreferrer"
              className="font-monospace small text-uppercase text-decoration-none fw-semibold d-inline-block py-1 px-2"
              style={{ color: 'var(--dp-color-accent-text)', letterSpacing: '0.08em', fontSize: '0.73rem' }}
            >
              [VIDEO] Watch External Demonstration &rarr;
            </a>
          )}
        </div>
      )}

      {safeAttachment && (
        <div
          className="p-2 px-3 border d-flex justify-content-between align-items-center gap-2"
          style={{
            backgroundColor: 'var(--dp-color-ground)',
            borderColor: 'var(--dp-color-panel-line)',
          }}
        >
          <span className="small font-monospace text-dark text-truncate" style={{ fontSize: '0.74rem' }}>
            [FILE] {entry.attachmentName || 'Supporting Recipe Document'}
          </span>
          <a
            href={safeAttachment}
            target="_blank"
            rel="noopener noreferrer"
            className="font-monospace small text-uppercase text-decoration-none fw-semibold flex-shrink-0"
            style={{ color: 'var(--dp-color-accent-text)', letterSpacing: '0.08em', fontSize: '0.72rem' }}
          >
            Open File &rarr;
          </a>
        </div>
      )}
    </div>
  );
};
