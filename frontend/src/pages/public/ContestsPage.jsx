import React, { useState, useEffect, useCallback, useMemo } from 'react';
import { useSearchParams } from 'react-router-dom';
import { announcementApi, contestApi } from '../../services/api';
import { subscribeToContestVotes } from '../../services/realtimeClient';
import { useAuth } from '../../context/AuthContext';
import { CulinarySkeleton } from '../../components/common/CulinarySkeleton';
import { PageBanner } from '../../components/common/PageBanner';
import { ContestArenaShowcase } from './contests/ContestArenaShowcase';
import { ContestFilterToolbar } from './contests/ContestFilterToolbar';
import { ContestCard } from './contests/ContestCard';
import { ContestChampionsPodium } from './contests/ContestChampionsPodium';
import { ContestSubmitModal } from './contests/ContestSubmitModal';
import { ContestVotingModal } from './contests/ContestVotingModal';
import { ContestGuestVoteModal } from './contests/ContestGuestVoteModal';
import { isContestEnded } from './contests/contestUtils';
import { containsProfanity, PROFANITY_ERROR_MESSAGE } from '../../utils/profanityFilter';
import './contests/contests.css';

export const ContestsPage = () => {
  const { user, isAuthenticated } = useAuth();
  const [searchParams] = useSearchParams();
  const [contests, setContests] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Entry submission modal state
  const [selectedContest, setSelectedContest] = useState(null);
  const [formData, setFormData] = useState({
    title: '',
    ingredients: '',
    cookingProcedure: '',
    tipContent: '',
    imageUrl: '',
    videoUrl: '',
    attachmentUrl: '',
    attachmentName: '',
    guestName: '',
    guestEmail: '',
  });
  const [submitting, setSubmitting] = useState(false);
  const [submitSuccess, setSubmitSuccess] = useState('');
  const [submitError, setSubmitError] = useState('');

  // Voting & Community Gallery state
  const [selectedContestForVoting, setSelectedContestForVoting] = useState(null);
  const [votingEntries, setVotingEntries] = useState([]);
  const [loadingVotingEntries, setLoadingVotingEntries] = useState(false);
  const [sortVotesDescending, setSortVotesDescending] = useState(true);
  const [voteMessage, setVoteMessage] = useState({ type: '', text: '' });
  const [showGuestVoteModal, setShowGuestVoteModal] = useState(false);
  const [activeVoteEntry, setActiveVoteEntry] = useState(null);
  const [guestVoteEmail, setGuestVoteEmail] = useState('');
  const [submittingVote, setSubmittingVote] = useState(false);
  const [liveVoteFeedActive, setLiveVoteFeedActive] = useState(false);

  // Filter, sort & search state
  const [statusFilter, setStatusFilter] = useState('ALL');
  const [typeFilter, setTypeFilter] = useState('ALL');
  const [sortBy, setSortBy] = useState('FEATURED');
  const [searchQuery, setSearchQuery] = useState('');
  const [recentWinners, setRecentWinners] = useState([]);
  const [winnerByContestId, setWinnerByContestId] = useState({});

  const fetchArenaData = useCallback(async (checkMounted = () => true) => {
    try {
      setLoading(true);
      setError('');
      const res = await contestApi.getAll();
      if (!checkMounted()) return;
      if (res.data && res.data.success) {
        setContests(res.data.data || []);
      }

      try {
        const annRes = await announcementApi.getAll();
        if (checkMounted() && annRes?.data?.success && Array.isArray(annRes.data.data)) {
          const announcements = annRes.data.data;
          const winnerItems = announcements.filter((ann) => Boolean(ann.winnerName || ann.contestId));
          setRecentWinners(winnerItems.slice(0, 3));
          const winnerMap = announcements.reduce((acc, ann) => {
            if (ann.contestId && !acc[ann.contestId]) {
              acc[ann.contestId] = ann;
            }
            return acc;
          }, {});
          setWinnerByContestId(winnerMap);
        }
      } catch {
        // Hall of Fame enrichment is optional if announcements endpoint is unavailable
      }
    } catch {
      if (!checkMounted()) return;
      setError('Failed to load culinary contests. Please try again later.');
    } finally {
      if (checkMounted()) setLoading(false);
    }
  }, []);

  useEffect(() => {
    let isMounted = true;
    fetchArenaData(() => isMounted);
    return () => {
      isMounted = false;
    };
  }, [fetchArenaData]);

  const handleOpenSubmitModal = useCallback(
    (contest) => {
      setSelectedContest(contest);
      setSubmitSuccess('');
      setSubmitError('');
      setFormData({
        title: '',
        ingredients: '',
        cookingProcedure: '',
        tipContent: '',
        imageUrl: '',
        videoUrl: '',
        attachmentUrl: '',
        attachmentName: '',
        guestName: isAuthenticated ? user?.fullName || user?.username : '',
        guestEmail: isAuthenticated ? user?.email : '',
      });
    },
    [isAuthenticated, user]
  );

  // Auto-open contest modal if id passed via query param (e.g. /contests?id=1)
  useEffect(() => {
    const contestIdParam = searchParams.get('id');
    if (contestIdParam && contests.length > 0) {
      const match = contests.find((c) => c.contestId === parseInt(contestIdParam, 10));
      if (match && match.isActive) {
        handleOpenSubmitModal(match);
      }
    }
  }, [searchParams, contests, handleOpenSubmitModal]);

  const handleSubmitEntry = async (e) => {
    e.preventDefault();
    setSubmitError('');
    setSubmitSuccess('');

    if (!formData.title.trim()) {
      setSubmitError('Please enter a submission title.');
      return;
    }

    if (!isAuthenticated && (!formData.guestName.trim() || !formData.guestEmail.trim())) {
      setSubmitError('Please provide your name and email as a guest participant.');
      return;
    }

    if (selectedContest.contestType === 'RECIPE') {
      if (!formData.ingredients.trim() || !formData.cookingProcedure.trim()) {
        setSubmitError('Recipe contests require ingredients and cooking procedure.');
        return;
      }
    } else if (!formData.tipContent.trim()) {
      setSubmitError('Tip contests require tip content.');
      return;
    }

    if (
      containsProfanity(
        formData.guestName,
        formData.title,
        formData.ingredients,
        formData.cookingProcedure,
        formData.tipContent
      )
    ) {
      setSubmitError(PROFANITY_ERROR_MESSAGE);
      return;
    }

    try {
      setSubmitting(true);
      const payload = {
        title: formData.title.trim(),
        ingredients: selectedContest.contestType === 'RECIPE' ? formData.ingredients.trim() : null,
        cookingProcedure: selectedContest.contestType === 'RECIPE' ? formData.cookingProcedure.trim() : null,
        tipContent: selectedContest.contestType === 'TIP' ? formData.tipContent.trim() : null,
        guestName: !isAuthenticated ? formData.guestName.trim() : null,
        guestEmail: !isAuthenticated ? formData.guestEmail.trim() : null,
        ...(formData.imageUrl?.trim() ? { imageUrl: formData.imageUrl.trim() } : {}),
        ...(formData.videoUrl?.trim() ? { videoUrl: formData.videoUrl.trim() } : {}),
        ...(formData.attachmentUrl?.trim() ? { attachmentUrl: formData.attachmentUrl.trim() } : {}),
        ...(formData.attachmentName?.trim() ? { attachmentName: formData.attachmentName.trim() } : {}),
      };

      const res = await contestApi.submitEntry(selectedContest.contestId, payload);
      if (res.data && res.data.success) {
        setSubmitSuccess(
          'Your contest entry has been submitted to Chef James Thew’s review atelier! Best of luck in the cook-off.'
        );
        setContests((prev) =>
          prev.map((c) =>
            c.contestId === selectedContest.contestId ? { ...c, entryCount: (c.entryCount || 0) + 1 } : c
          )
        );
      }
    } catch (err) {
      setSubmitError(err.response?.data?.message || 'Failed to submit contest entry. Please check your inputs.');
    } finally {
      setSubmitting(false);
    }
  };

  useEffect(() => {
    const contestId = selectedContestForVoting?.contestId;
    if (!contestId) {
      setLiveVoteFeedActive(false);
      return undefined;
    }

    return subscribeToContestVotes({
      contestId,
      onStatusChange: setLiveVoteFeedActive,
      onVoteUpdated: ({ contestId: eventContestId, entryId, totalVotes }) => {
        if (eventContestId !== contestId) return;
        setVotingEntries((prev) => {
          const updated = prev.map((item) =>
            item.entryId === entryId ? { ...item, voteCount: Math.max(item.voteCount || 0, totalVotes) } : item
          );
          return sortVotesDescending
            ? [...updated].sort((a, b) => (b.voteCount || 0) - (a.voteCount || 0))
            : updated;
        });
      },
    });
  }, [selectedContestForVoting?.contestId, sortVotesDescending]);

  const loadVotingEntries = async (contestId, sortDesc) => {
    try {
      setLoadingVotingEntries(true);
      const res = await contestApi.getCommunityEntries(contestId, { orderByVotes: sortDesc });
      if (res.data?.success) {
        setVotingEntries(res.data.data || []);
      }
    } catch {
      setVoteMessage({ type: 'danger', text: 'Failed to load entries for community voting.' });
    } finally {
      setLoadingVotingEntries(false);
    }
  };

  const handleOpenVotingModal = (contest) => {
    setSelectedContestForVoting(contest);
    setVoteMessage({ type: '', text: '' });
    loadVotingEntries(contest.contestId, sortVotesDescending);
  };

  const handleToggleSort = () => {
    const nextSort = !sortVotesDescending;
    setSortVotesDescending(nextSort);
    if (selectedContestForVoting) {
      loadVotingEntries(selectedContestForVoting.contestId, nextSort);
    }
  };

  const handleVote = async (entry) => {
    if (entry.hasUserVoted) return;

    if (!isAuthenticated) {
      setActiveVoteEntry(entry);
      setGuestVoteEmail('');
      setShowGuestVoteModal(true);
      return;
    }

    try {
      setSubmittingVote(true);
      const res = await contestApi.voteEntry(entry.entryId, {});
      if (res.data?.success) {
        setVoteMessage({ type: 'success', text: 'Thank you! Your community vote has been recorded.' });
        setVotingEntries((prev) =>
          prev.map((item) =>
            item.entryId === entry.entryId
              ? { ...item, voteCount: res.data.data.newVoteCount, hasUserVoted: true }
              : item
          )
        );
      }
    } catch (err) {
      setVoteMessage({ type: 'danger', text: err.response?.data?.message || 'Failed to submit vote.' });
    } finally {
      setSubmittingVote(false);
    }
  };

  const handleGuestVoteSubmit = async (e) => {
    e.preventDefault();
    if (!guestVoteEmail.trim() || !activeVoteEntry) return;

    try {
      setSubmittingVote(true);
      const res = await contestApi.voteEntry(activeVoteEntry.entryId, { guestEmail: guestVoteEmail.trim() });
      if (res.data?.success) {
        setVoteMessage({ type: 'success', text: 'Thank you! Your guest vote has been verified and recorded.' });
        setVotingEntries((prev) =>
          prev.map((item) =>
            item.entryId === activeVoteEntry.entryId
              ? { ...item, voteCount: res.data.data.newVoteCount, hasUserVoted: true }
              : item
          )
        );
        setShowGuestVoteModal(false);
      }
    } catch (err) {
      setVoteMessage({ type: 'danger', text: err.response?.data?.message || 'Vote verification failed.' });
    } finally {
      setSubmittingVote(false);
    }
  };

  const enrichedContests = useMemo(
    () =>
      contests.map((contest) => {
        const winnerAnn = winnerByContestId[contest.contestId];
        if (!winnerAnn) return contest;
        return {
          ...contest,
          hasWinner: true,
          winnerName: winnerAnn.winnerName || 'Contest Champion',
          winnerTitle: winnerAnn.winnerTitle || null,
          winnerAnnouncementId: winnerAnn.announcementId || null,
        };
      }),
    [contests, winnerByContestId]
  );

  const arenaStats = useMemo(
    () =>
      enrichedContests.reduce(
        (acc, contest) => {
          acc.total += 1;
          if (isContestEnded(contest)) {
            acc.closed += 1;
          } else {
            acc.active += 1;
          }
          acc.submissions += contest.entryCount || 0;
          if (contest.winnerName) acc.crowned += 1;
          return acc;
        },
        { total: 0, active: 0, closed: 0, submissions: 0, crowned: 0 }
      ),
    [enrichedContests]
  );

  const filteredContests = useMemo(() => {
    const normalizedQuery = searchQuery.trim().toLowerCase();
    const list = enrichedContests.filter((contest) => {
      const ended = isContestEnded(contest);
      if (statusFilter === 'ACTIVE' && ended) return false;
      if (statusFilter === 'CLOSED' && !ended) return false;
      if (typeFilter !== 'ALL' && contest.contestType !== typeFilter) return false;
      if (normalizedQuery) {
        const haystack = `${contest.title || ''} ${contest.description || ''} ${contest.winnerName || ''}`.toLowerCase();
        if (!haystack.includes(normalizedQuery)) return false;
      }
      return true;
    });

    if (sortBy === 'POPULAR') {
      return [...list].sort((a, b) => (b.entryCount || 0) - (a.entryCount || 0));
    }
    if (sortBy === 'NEWEST') {
      return [...list].sort((a, b) => new Date(b.startDate || 0) - new Date(a.startDate || 0));
    }
    return [...list].sort((a, b) => Number(isContestEnded(a)) - Number(isContestEnded(b)));
  }, [enrichedContests, statusFilter, typeFilter, searchQuery, sortBy]);

  const handleResetFilters = () => {
    setStatusFilter('ALL');
    setTypeFilter('ALL');
    setSortBy('FEATURED');
    setSearchQuery('');
  };

  return (
    <div className="container py-5 luxury-contests">
      <PageBanner
        tag="IV · COMPETITIVE ARENA"
        title="Culinary Contests"
        subtitle="Test your gastronomic skills in culinary contests curated by Chef James Thew."
        imageUrl="https://images.unsplash.com/photo-1556910103-1c02745aae4d?auto=format&fit=crop&w=1600&q=80"
      />

      {!loading && contests.length > 0 && (
        <>
          <ContestArenaShowcase
            arenaStats={arenaStats}
            crownedCount={Math.max(arenaStats.crowned, recentWinners.length)}
          />

          <ContestFilterToolbar
            statusFilter={statusFilter}
            onStatusChange={setStatusFilter}
            typeFilter={typeFilter}
            onTypeChange={setTypeFilter}
            sortBy={sortBy}
            onSortChange={setSortBy}
            searchQuery={searchQuery}
            onSearchChange={setSearchQuery}
            arenaStats={arenaStats}
            onResetFilters={handleResetFilters}
          />
        </>
      )}

      {error && (
        <div
          className="alert alert-danger mb-4 d-flex flex-wrap justify-content-between align-items-center gap-2"
          role="alert"
          style={{ borderRadius: 0 }}
        >
          <span>{error}</span>
          <button
            type="button"
            className="btn btn-sm btn-outline-danger font-monospace text-uppercase"
            style={{ borderRadius: 0 }}
            onClick={() => fetchArenaData(() => true)}
          >
            Try Again
          </button>
        </div>
      )}

      {loading ? (
        <div className="py-4">
          <CulinarySkeleton count={3} />
        </div>
      ) : contests.length === 0 ? (
        <div
          className="p-5 text-center mb-4"
          style={{
            backgroundColor: 'var(--dp-color-surface)',
            border: '1px solid var(--dp-color-rule)',
          }}
        >
          <h4 className="brand-font mb-2">No Active Contests Right Now</h4>
          <p className="text-muted mb-0">
            Chef James Thew is preparing the next exciting contest challenge. Check back soon or browse our winning announcements!
          </p>
        </div>
      ) : filteredContests.length === 0 ? (
        <div
          className="p-5 text-center mb-4"
          style={{
            backgroundColor: 'var(--dp-color-surface)',
            border: '1px solid var(--dp-color-rule)',
          }}
        >
          <h4 className="brand-font mb-2">No Contests Match Your Filters</h4>
          <p className="text-muted mb-3">Try switching the status tab or clearing your search query.</p>
          <button
            type="button"
            className="btn btn-outline-secondary font-monospace text-uppercase"
            style={{ borderRadius: 0, letterSpacing: '0.1em' }}
            onClick={handleResetFilters}
          >
            Reset Filters
          </button>
        </div>
      ) : (
        <div className="row g-4">
          {filteredContests.map((c, index) => (
            <ContestCard
              key={c.contestId}
              contest={c}
              isFeatured={index === 0 && filteredContests.length > 1}
              onOpenVoting={handleOpenVotingModal}
              onOpenSubmit={handleOpenSubmitModal}
            />
          ))}
        </div>
      )}

      {!loading && <ContestChampionsPodium recentWinners={recentWinners} />}

      <ContestSubmitModal
        selectedContest={selectedContest}
        onClose={() => setSelectedContest(null)}
        onSubmit={handleSubmitEntry}
        formData={formData}
        setFormData={setFormData}
        submitting={submitting}
        submitSuccess={submitSuccess}
        submitError={submitError}
        isAuthenticated={isAuthenticated}
        user={user}
      />

      <ContestVotingModal
        selectedContestForVoting={selectedContestForVoting}
        onClose={() => setSelectedContestForVoting(null)}
        votingEntries={votingEntries}
        loadingVotingEntries={loadingVotingEntries}
        sortVotesDescending={sortVotesDescending}
        onToggleSort={handleToggleSort}
        onVote={handleVote}
        submittingVote={submittingVote}
        voteMessage={voteMessage}
        onOpenSubmitModal={handleOpenSubmitModal}
        liveVoteFeedActive={liveVoteFeedActive}
      />

      <ContestGuestVoteModal
        show={showGuestVoteModal}
        activeVoteEntry={activeVoteEntry}
        guestVoteEmail={guestVoteEmail}
        setGuestVoteEmail={setGuestVoteEmail}
        onClose={() => setShowGuestVoteModal(false)}
        onSubmit={handleGuestVoteSubmit}
        submittingVote={submittingVote}
      />
    </div>
  );
};

export default ContestsPage;
