import React, { useEffect, useMemo, useState } from 'react';
import {
  AnnouncementHeroBanner,
  AnnouncementSpotlightBar,
  AnnouncementFilterBar,
  AnnouncementList,
  AnnouncementCitationModal,
  useAnnouncements,
} from './announcements';
import './announcements/announcements.css';

export const AnnouncementsPage = () => {
  const {
    announcements,
    loading,
    error,
    reload,
    applaudedMap,
    toggleApplause,
  } = useAnnouncements();

  const [categoryFilter, setCategoryFilter] = useState('ALL');
  const [searchQuery, setSearchQuery] = useState('');
  const [sortOrder, setSortOrder] = useState('NEWEST');
  const [viewMode, setViewMode] = useState('GRID');
  const [selectedCitation, setSelectedCitation] = useState(null);

  useEffect(() => {
    if (announcements.length === 0 || typeof window === 'undefined') return;
    const hash = window.location.hash || '';
    if (!hash.startsWith('#dispatch-')) return;
    const targetId = Number.parseInt(hash.replace('#dispatch-', ''), 10);
    if (Number.isNaN(targetId)) return;
    const matched = announcements.find((item) => item.announcementId === targetId);
    if (matched) {
      setSelectedCitation(matched);
    }
  }, [announcements]);

  const counts = useMemo(() => {
    const winners = announcements.filter((item) => Boolean(item.winnerName)).length;
    return {
      total: announcements.length,
      winners,
      news: announcements.length - winners,
    };
  }, [announcements]);

  const latestWinner = useMemo(() => {
    const winners = announcements
      .filter((item) => Boolean(item.winnerName))
      .sort((a, b) => new Date(b.publishedAt || 0) - new Date(a.publishedAt || 0));
    return winners[0] || null;
  }, [announcements]);

  const latestYear = useMemo(() => {
    if (announcements.length === 0) return new Date().getFullYear();
    const newest = announcements.reduce((acc, item) => {
      const time = new Date(item.publishedAt || 0).getTime();
      return time > acc ? time : acc;
    }, 0);
    return newest > 0 ? new Date(newest).getFullYear() : new Date().getFullYear();
  }, [announcements]);

  const visibleAnnouncements = useMemo(() => {
    const normalizedQuery = searchQuery.trim().toLowerCase();

    const filtered = announcements.filter((item) => {
      const hasWinner = Boolean(item.winnerName);
      if (categoryFilter === 'WINNERS' && !hasWinner) return false;
      if (categoryFilter === 'NEWS' && hasWinner) return false;

      if (normalizedQuery) {
        const haystack = [
          item.title,
          item.content,
          item.winnerName,
          item.winnerTitle,
          item.contestTitle,
          item.authorName,
        ]
          .filter(Boolean)
          .join(' ')
          .toLowerCase();
        if (!haystack.includes(normalizedQuery)) return false;
      }

      return true;
    });

    return [...filtered].sort((a, b) => {
      const diff = new Date(b.publishedAt || 0).getTime() - new Date(a.publishedAt || 0).getTime();
      return sortOrder === 'OLDEST' ? -diff : diff;
    });
  }, [announcements, categoryFilter, searchQuery, sortOrder]);

  const handleResetFilters = () => {
    setCategoryFilter('ALL');
    setSearchQuery('');
    setSortOrder('NEWEST');
  };

  return (
    <div className="container py-5 luxury-announcements">
      <AnnouncementHeroBanner />

      <AnnouncementSpotlightBar
        honoreesCount={counts.winners}
        totalCount={counts.total}
        latestYear={latestYear}
        latestWinner={latestWinner}
        onInspectLatestWinner={setSelectedCitation}
      />

      {!loading && !error && announcements.length > 0 && (
        <AnnouncementFilterBar
          categoryFilter={categoryFilter}
          onCategoryChange={setCategoryFilter}
          searchQuery={searchQuery}
          onSearchChange={setSearchQuery}
          sortOrder={sortOrder}
          onSortChange={setSortOrder}
          viewMode={viewMode}
          onViewModeChange={setViewMode}
          counts={counts}
          onResetFilters={handleResetFilters}
        />
      )}

      <AnnouncementList
        announcements={visibleAnnouncements}
        totalCount={announcements.length}
        loading={loading}
        error={error}
        viewMode={viewMode}
        applaudedMap={applaudedMap}
        onToggleApplause={toggleApplause}
        onOpenCitation={setSelectedCitation}
        onRetry={reload}
        onResetFilters={handleResetFilters}
      />

      <AnnouncementCitationModal
        announcement={selectedCitation}
        onClose={() => setSelectedCitation(null)}
      />
    </div>
  );
};

export default AnnouncementsPage;
