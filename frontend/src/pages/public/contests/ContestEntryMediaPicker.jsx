import React, { useState } from 'react';
import { uploadApi } from '../../../services/api';
import { getSafeMediaUrl } from '../../../utils/safeUrl';

const MAX_IMAGE_OR_DOC_BYTES = 15 * 1024 * 1024;
const MAX_VIDEO_BYTES = 50 * 1024 * 1024;

const formatFileSize = (bytes) => {
  if (!bytes || Number.isNaN(bytes)) return '';
  if (bytes >= 1024 * 1024) return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
  return `${Math.max(1, Math.round(bytes / 1024))} KB`;
};

export const ContestEntryMediaPicker = ({ formData, setFormData, onUploadingChange }) => {
  const [busySlot, setBusySlot] = useState(null);
  const [progress, setProgress] = useState(0);
  const [uploadError, setUploadError] = useState('');

  const updateUploading = (slot) => {
    setBusySlot(slot);
    if (onUploadingChange) {
      onUploadingChange(Boolean(slot));
    }
  };

  const handleUpload = async (slot, file) => {
    if (!file) return;
    setUploadError('');

    const maxBytes = slot === 'video' ? MAX_VIDEO_BYTES : MAX_IMAGE_OR_DOC_BYTES;
    if (file.size > maxBytes) {
      const limitMb = maxBytes / (1024 * 1024);
      setUploadError(`Selected file exceeds the ${limitMb} MB limit.`);
      return;
    }

    updateUploading(slot);
    setProgress(0);
    try {
      const res = await uploadApi.uploadContestMedia(file, (evt) => {
        if (evt?.total) {
          setProgress(Math.round((evt.loaded * 100) / evt.total));
        }
      });

      if (res.data?.success && res.data.data?.url) {
        const uploadedUrl = res.data.data.url;
        const originalName = res.data.data.originalFileName || file.name;
        setFormData((prev) => {
          if (slot === 'image') {
            return { ...prev, imageUrl: uploadedUrl };
          }
          if (slot === 'video') {
            return { ...prev, videoUrl: uploadedUrl };
          }
          return {
            ...prev,
            attachmentUrl: uploadedUrl,
            attachmentName: `${originalName} (${formatFileSize(file.size)})`,
          };
        });
      } else {
        setUploadError(res.data?.message || 'Unable to upload file. Please verify the format.');
      }
    } catch (err) {
      setUploadError(
        err?.response?.data?.message || 'Upload failed. Check file format and size and try again.'
      );
    } finally {
      updateUploading(null);
      setProgress(0);
    }
  };

  const safeImageUrl = getSafeMediaUrl(formData.imageUrl);
  const safeVideoUrl = getSafeMediaUrl(formData.videoUrl);
  const isDirectVideoFile =
    safeVideoUrl &&
    (safeVideoUrl.startsWith('/api/upload/') ||
      safeVideoUrl.startsWith('/uploads/') ||
      /\.(mp4|webm|mov)(\?.*)?$/i.test(safeVideoUrl));

  return (
    <div
      className="p-3 mb-3 border"
      style={{
        backgroundColor: 'var(--dp-color-surface-muted, #fbf9f5)',
        borderColor: 'var(--dp-color-panel-line)',
      }}
    >
      <div className="d-flex justify-content-between align-items-center flex-wrap gap-1 mb-2">
        <span
          className="font-monospace text-uppercase fw-semibold small"
          style={{ color: 'var(--dp-color-ink)', letterSpacing: '0.1em', fontSize: '0.74rem' }}
        >
          Media &amp; Supporting Files (Optional)
        </span>
        <span className="small text-muted font-monospace" style={{ fontSize: '0.7rem' }}>
          Photo &middot; Video &middot; PDF / DOCX / TXT
        </span>
      </div>

      {uploadError && (
        <div
          className="alert alert-danger py-2 px-3 small mb-3"
          role="alert"
          style={{ borderRadius: 0 }}
        >
          {uploadError}
        </div>
      )}

      {busySlot && (
        <div
          className="small font-monospace mb-3 p-2 border"
          style={{
            backgroundColor: 'var(--dp-color-ground)',
            borderColor: 'var(--dp-color-accent)',
            color: 'var(--dp-color-ink)',
          }}
          role="status"
          aria-live="polite"
        >
          Uploading {busySlot}... {progress > 0 ? `${progress}%` : ''}
        </div>
      )}

      <div className="row g-3">
        {/* 1. Dish / Tip Photo */}
        <div className="col-12 col-md-6">
          <label
            htmlFor="contest-entry-photo"
            className="form-label small fw-semibold font-monospace text-uppercase mb-1"
            style={{ fontSize: '0.72rem', letterSpacing: '0.08em' }}
          >
            Dish / Presentation Photo
          </label>
          <input
            id="contest-entry-photo"
            type="file"
            className="form-control form-control-sm"
            style={{ borderRadius: 0 }}
            accept=".jpg,.jpeg,.png,.webp,.gif,image/jpeg,image/png,image/webp,image/gif"
            disabled={Boolean(busySlot)}
            onChange={(e) => {
              const file = e.target.files?.[0];
              handleUpload('image', file);
              e.target.value = '';
            }}
          />
          <div className="form-text" style={{ fontSize: '0.7rem' }}>
            JPG, PNG, WEBP, GIF (max 15 MB)
          </div>

          {safeImageUrl && (
            <div className="mt-2 p-2 bg-white border d-flex align-items-center justify-content-between gap-2" style={{ borderColor: 'var(--dp-color-rule)' }}>
              <img
                src={safeImageUrl}
                alt="Entry preview"
                style={{ width: '68px', height: '48px', objectFit: 'cover' }}
              />
              <span className="small font-monospace text-success text-truncate flex-grow-1" style={{ fontSize: '0.72rem' }}>
                Photo attached
              </span>
              <button
                type="button"
                className="btn btn-sm btn-outline-danger py-0 px-2 font-monospace"
                style={{ borderRadius: 0, fontSize: '0.7rem' }}
                onClick={() => setFormData((prev) => ({ ...prev, imageUrl: '' }))}
              >
                Remove
              </button>
            </div>
          )}
        </div>

        {/* 2. Supporting Document (PDF / DOCX / TXT) */}
        <div className="col-12 col-md-6">
          <label
            htmlFor="contest-entry-document"
            className="form-label small fw-semibold font-monospace text-uppercase mb-1"
            style={{ fontSize: '0.72rem', letterSpacing: '0.08em' }}
          >
            Recipe Dossier / Notes File
          </label>
          <input
            id="contest-entry-document"
            type="file"
            className="form-control form-control-sm"
            style={{ borderRadius: 0 }}
            accept=".pdf,.docx,.txt,application/pdf,text/plain,application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            disabled={Boolean(busySlot)}
            onChange={(e) => {
              const file = e.target.files?.[0];
              handleUpload('document', file);
              e.target.value = '';
            }}
          />
          <div className="form-text" style={{ fontSize: '0.7rem' }}>
            PDF, DOCX, TXT (max 15 MB)
          </div>

          {formData.attachmentUrl && (
            <div className="mt-2 p-2 bg-white border d-flex align-items-center justify-content-between gap-2" style={{ borderColor: 'var(--dp-color-rule)' }}>
              <span className="small font-monospace text-dark text-truncate" style={{ fontSize: '0.72rem' }}>
                [FILE] {formData.attachmentName || 'Attached document'}
              </span>
              <button
                type="button"
                className="btn btn-sm btn-outline-danger py-0 px-2 font-monospace flex-shrink-0"
                style={{ borderRadius: 0, fontSize: '0.7rem' }}
                onClick={() =>
                  setFormData((prev) => ({ ...prev, attachmentUrl: '', attachmentName: '' }))
                }
              >
                Remove
              </button>
            </div>
          )}
        </div>

        {/* 3. Cooking Video (Upload MP4/WEBM/MOV or paste HTTPS Video Link) */}
        <div className="col-12">
          <label
            htmlFor="contest-entry-video-file"
            className="form-label small fw-semibold font-monospace text-uppercase mb-1"
            style={{ fontSize: '0.72rem', letterSpacing: '0.08em' }}
          >
            Cooking Demonstration Video
          </label>
          <div className="row g-2">
            <div className="col-12 col-md-6">
              <input
                id="contest-entry-video-file"
                type="file"
                className="form-control form-control-sm"
                style={{ borderRadius: 0 }}
                accept=".mp4,.webm,.mov,video/mp4,video/webm,video/quicktime"
                disabled={Boolean(busySlot)}
                onChange={(e) => {
                  const file = e.target.files?.[0];
                  handleUpload('video', file);
                  e.target.value = '';
                }}
              />
              <div className="form-text" style={{ fontSize: '0.7rem' }}>
                Upload MP4, WEBM, MOV (max 50 MB)
              </div>
            </div>

            <div className="col-12 col-md-6">
              <input
                id="contest-entry-video-url"
                type="text"
                aria-label="Or paste HTTPS video link"
                className="form-control form-control-sm"
                style={{ borderRadius: 0 }}
                placeholder="Or paste https:// YouTube / video URL..."
                value={formData.videoUrl || ''}
                onChange={(e) => setFormData((prev) => ({ ...prev, videoUrl: e.target.value }))}
              />
              <div className="form-text" style={{ fontSize: '0.7rem' }}>
                Supports uploaded clip or external https:// link
              </div>
            </div>
          </div>

          {safeVideoUrl && (
            <div className="mt-2 p-2 bg-white border" style={{ borderColor: 'var(--dp-color-rule)' }}>
              <div className="d-flex justify-content-between align-items-center mb-1">
                <span className="small font-monospace text-success" style={{ fontSize: '0.72rem' }}>
                  Video attached
                </span>
                <button
                  type="button"
                  className="btn btn-sm btn-outline-danger py-0 px-2 font-monospace"
                  style={{ borderRadius: 0, fontSize: '0.7rem' }}
                  onClick={() => setFormData((prev) => ({ ...prev, videoUrl: '' }))}
                >
                  Remove
                </button>
              </div>
              {isDirectVideoFile && (
                <video
                  src={safeVideoUrl}
                  controls
                  preload="metadata"
                  className="w-100"
                  style={{ maxHeight: '180px', backgroundColor: '#000' }}
                />
              )}
            </div>
          )}
        </div>
      </div>
    </div>
  );
};
