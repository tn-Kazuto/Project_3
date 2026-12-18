import React from 'react';

export const ContestFilterToolbar = ({
  statusFilter,
  onStatusChange,
  typeFilter,
  onTypeChange,
  sortBy,
  onSortChange,
  searchQuery,
  onSearchChange,
  arenaStats,
  onResetFilters,
}) => {
  const hasFilters =
    statusFilter !== 'ALL' || typeFilter !== 'ALL' || Boolean(searchQuery.trim());

  const tabs = [
    { key: 'ALL', label: `All (${arenaStats.total})` },
    { key: 'ACTIVE', label: `Active (${arenaStats.active})` },
    { key: 'CLOSED', label: `Closed (${arenaStats.closed})` },
  ];

  return (
    <div className="ca-toolbar p-3 p-md-4 mb-4">
      <div className="d-flex flex-column flex-xl-row justify-content-between align-items-stretch align-items-xl-center gap-3">
        <div className="d-flex flex-wrap align-items-center gap-2" role="group" aria-label="Filter contests by status">
          {tabs.map((tab) => {
            const isSelected = statusFilter === tab.key;
            return (
              <button
                key={tab.key}
                type="button"
                className={`ca-status-pill font-monospace text-uppercase ${isSelected ? 'is-selected' : ''}`}
                aria-pressed={isSelected}
                onClick={() => onStatusChange(tab.key)}
              >
                {tab.label}
              </button>
            );
          })}

          {hasFilters && (
            <button
              type="button"
              className="btn btn-sm btn-link text-decoration-none font-monospace text-uppercase"
              style={{ color: 'var(--dp-color-accent-text)', fontSize: '0.73rem', letterSpacing: '0.1em' }}
              onClick={onResetFilters}
            >
              Clear
            </button>
          )}
        </div>

        <div className="d-flex flex-column flex-sm-row flex-wrap gap-2">
          <select
            className="form-select form-select-sm ca-control"
            aria-label="Filter by contest type"
            value={typeFilter}
            onChange={(e) => onTypeChange(e.target.value)}
            style={{ minWidth: '155px', width: 'auto' }}
          >
            <option value="ALL">All Types</option>
            <option value="RECIPE">Recipe Contests</option>
            <option value="TIP">Tip Contests</option>
          </select>

          <select
            className="form-select form-select-sm ca-control"
            aria-label="Sort contests"
            value={sortBy}
            onChange={(e) => onSortChange(e.target.value)}
            style={{ minWidth: '175px', width: 'auto' }}
          >
            <option value="FEATURED">Open &amp; Featured First</option>
            <option value="POPULAR">Most Submissions</option>
            <option value="NEWEST">Newest Schedule</option>
          </select>

          <input
            type="search"
            className="form-control form-control-sm ca-control"
            aria-label="Search contests"
            placeholder="Search contests..."
            value={searchQuery}
            onChange={(e) => onSearchChange(e.target.value)}
            style={{ minWidth: '215px', width: 'auto' }}
          />
        </div>
      </div>
    </div>
  );
};
