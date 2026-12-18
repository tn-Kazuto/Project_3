import React from 'react';
import { CulinarySkeleton } from '../../../components/common/CulinarySkeleton';
import { AnnouncementCard } from './AnnouncementCard';

export const AnnouncementList = ({
  announcements = [],
  totalCount = 0,
  loading = false,
  error = '',
  viewMode = 'GRID',
  applaudedMap = {},
  onToggleApplause,
  onOpenCitation,
  onRetry,
  onResetFilters,
}) => {
  if (error) {
    return (
      <div
        className="alert alert-danger mb-4 d-flex flex-wrap justify-content-between align-items-center gap-3"
        style={{ borderRadius: 0 }}
        role="alert"
      >
        <span>{error}</span>
        {onRetry && (
          <button type="button" className="ann-action-btn font-monospace" onClick={onRetry}>
            Try Again
          </button>
        )}
      </div>
    );
  }

  if (loading) {
    return (
      <div className="py-4">
        <CulinarySkeleton count={2} />
      </div>
    );
  }

  if (totalCount === 0) {
    return (
      <div
        className="p-5 text-center mb-4"
        style={{
          backgroundColor: 'var(--dp-color-surface)',
          border: '1px solid var(--dp-color-rule)',
        }}
      >
        <h4 className="brand-font mb-2">No Announcements Published Yet</h4>
        <p className="text-muted mb-0">
          Contest results and official winner declarations by Chef James Thew will appear here.
        </p>
      </div>
    );
  }

  if (announcements.length === 0) {
    return (
      <div
        className="p-5 text-center mb-4"
        style={{
          backgroundColor: 'var(--dp-color-surface)',
          border: '1px solid var(--dp-color-rule)',
        }}
      >
        <h4 className="brand-font mb-2">No Matching Dispatches Found</h4>
        <p className="text-muted mb-3">
          Adjust your search keyword or category filter to view other archived announcements.
        </p>
        {onResetFilters && (
          <button type="button" className="ann-action-btn font-monospace" onClick={onResetFilters}>
            Show All Dispatches
          </button>
        )}
      </div>
    );
  }

  if (viewMode === 'TIMELINE') {
    return (
      <div className="ann-timeline">
        {announcements.map((announcement) => (
          <AnnouncementCard
            key={announcement.announcementId}
            announcement={announcement}
            isTimeline
            isApplauded={Boolean(applaudedMap[announcement.announcementId])}
            onToggleApplause={onToggleApplause}
            onOpenCitation={onOpenCitation}
          />
        ))}
      </div>
    );
  }

  return (
    <div className="row g-4">
      {announcements.map((announcement, index) => (
        <AnnouncementCard
          key={announcement.announcementId}
          announcement={announcement}
          isFeatured={index === 0 && announcements.length > 1}
          isApplauded={Boolean(applaudedMap[announcement.announcementId])}
          onToggleApplause={onToggleApplause}
          onOpenCitation={onOpenCitation}
        />
      ))}
    </div>
  );
};
