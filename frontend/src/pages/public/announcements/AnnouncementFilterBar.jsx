import React from 'react';

export const AnnouncementFilterBar = ({
  categoryFilter,
  onCategoryChange,
  searchQuery,
  onSearchChange,
  sortOrder,
  onSortChange,
  viewMode,
  onViewModeChange,
  counts,
  onResetFilters,
}) => {
  const hasActiveFilters = categoryFilter !== 'ALL' || Boolean(searchQuery.trim());

  const tabs = [
    { id: 'ALL', label: 'All Dispatches', count: counts.total },
    { id: 'WINNERS', label: 'Hall of Fame Winners', count: counts.winners },
    { id: 'NEWS', label: 'Official Bulletins', count: counts.news },
  ];

  return (
    <section className="ann-toolbar p-3 p-md-4 mb-4" aria-label="Filter and sort announcements">
      <div className="d-flex flex-wrap justify-content-between align-items-center gap-3 pb-3 border-bottom" style={{ borderColor: 'var(--dp-color-rule)' }}>
        <div className="d-flex flex-wrap gap-1" role="tablist" aria-label="Announcement categories">
          {tabs.map((tab) => {
            const active = categoryFilter === tab.id;
            return (
              <button
                key={tab.id}
                type="button"
                role="tab"
                aria-selected={active}
                className={`ann-tab-btn font-monospace ${active ? 'is-active' : ''}`}
                onClick={() => onCategoryChange(tab.id)}
              >
                {tab.label}
                <span className="ann-tab-count">{tab.count}</span>
              </button>
            );
          })}
        </div>

        <div className="ann-view-switch" role="group" aria-label="Display layout">
          <button
            type="button"
            className={`ann-view-btn font-monospace ${viewMode === 'GRID' ? 'is-active' : ''}`}
            aria-pressed={viewMode === 'GRID'}
            onClick={() => onViewModeChange('GRID')}
          >
            Gazette
          </button>
          <button
            type="button"
            className={`ann-view-btn font-monospace ${viewMode === 'TIMELINE' ? 'is-active' : ''}`}
            aria-pressed={viewMode === 'TIMELINE'}
            onClick={() => onViewModeChange('TIMELINE')}
          >
            Chronicle
          </button>
        </div>
      </div>

      <div className="row g-3 align-items-end pt-3">
        <div className="col-12 col-md-7">
          <label
            htmlFor="public-announcement-search"
            className="form-label small font-monospace text-uppercase text-muted mb-1"
          >
            Search Archive
          </label>
          <input
            id="public-announcement-search"
            type="search"
            className="form-control ann-input"
            placeholder="Filter by laureate name, winning creation, competition, or title..."
            value={searchQuery}
            onChange={(e) => onSearchChange(e.target.value)}
          />
        </div>

        <div className="col-12 col-sm-7 col-md-3">
          <label
            htmlFor="public-announcement-sort"
            className="form-label small font-monospace text-uppercase text-muted mb-1"
          >
            Chronology
          </label>
          <select
            id="public-announcement-sort"
            className="form-select ann-select"
            value={sortOrder}
            onChange={(e) => onSortChange(e.target.value)}
          >
            <option value="NEWEST">Newest Dispatches First</option>
            <option value="OLDEST">Oldest Archive First</option>
          </select>
        </div>

        <div className="col-12 col-sm-5 col-md-2 d-flex justify-content-sm-end">
          {hasActiveFilters && (
            <button
              type="button"
              className="ann-action-btn font-monospace w-100"
              onClick={onResetFilters}
            >
              Clear Filter
            </button>
          )}
        </div>
      </div>
    </section>
  );
};
