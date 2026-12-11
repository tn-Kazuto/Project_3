import React, { useState, useEffect } from 'react';
import { Link, useSearchParams } from 'react-router-dom';
import { announcementApi, contestApi } from '../../services/api';
import { subscribeToContestVotes } from '../../services/realtimeClient';
import { useAuth } from '../../context/AuthContext';
import { CulinarySkeleton } from '../../components/common/CulinarySkeleton';
import { PageBanner } from '../../components/common/PageBanner';
import { ContestCard } from './contests/ContestCard';
import { ContestSubmitModal } from './contests/ContestSubmitModal';
import { ContestVotingModal } from './contests/ContestVotingModal';
import { ContestGuestVoteModal } from './contests/ContestGuestVoteModal';
import { isContestEnded } from './contests/contestUtils';

export const ContestsPage = () => {
  const { user, isAuthenticated } = useAuth();
  const [searchParams] = useSearchParams();
  const [contests, setContests] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  
  // Modal / Form state for submitting an entry
  const [selectedContest, setSelectedContest] = useState(null);
  const [formData, setFormData] = useState({
    title: '',
    ingredients: '',
    cookingProcedure: '',
    tipContent: '',
    guestName: '',
    guestEmail: '',
  });
  const [submitting, setSubmitting] = useState(false);
  const [submitSuccess, setSubmitSuccess] = useState('');
  const [submitError, setSubmitError] = useState('');

  // Voting & Community Gallery State (SRS v2.0)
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

  // Filter & Search State
  const [statusFilter, setStatusFilter] = useState('ALL');
  const [typeFilter, setTypeFilter] = useState('ALL');
  const [searchQuery, setSearchQuery] = useState('');
  const [recentWinners, setRecentWinners] = useState([]);
  const [winnerByContestId, setWinnerByContestId] = useState({});

  useEffect(() => {
    let isMounted = true;
    const fetch = async () => {
      try {
        setLoading(true);
        const res = await contestApi.getAll();
        if (!isMounted) return;
        if (res.data && res.data.success) {
          setContests(res.data.data || []);
        }
        try {
          const annRes = await announcementApi.getAll();
          if (isMounted && annRes?.data?.success && Array.isArray(annRes.data.data)) {
            const announcements = annRes.data.data;
            setRecentWinners(announcements.slice(0, 3));
            const winnerMap = announcements.reduce((acc, ann) => {
              if (ann.contestId && !acc[ann.contestId]) {
                acc[ann.contestId] = ann;
              }
              return acc;
            }, {});
            setWinnerByContestId(winnerMap);
          }
        } catch {
          // Hall of Fame is optional if announcements endpoint is unavailable
        }
      } catch (err) {
        if (!isMounted) return;
        console.error(err);
        setError('Failed to load culinary contests. Please try again later.');
      } finally {
        if (isMounted) setLoading(false);
      }
    };
    fetch();
    return () => {
      isMounted = false;
    };
  }, []);

  // Auto-open contest modal if id passed via query param (e.g. /contests?id=1)
  useEffect(() => {
    const contestIdParam = searchParams.get('id');
    if (contestIdParam && contests.length > 0) {
      const match = contests.find((c) => c.contestId === parseInt(contestIdParam, 10));
      if (match && match.isActive) {
        handleOpenSubmitModal(match);
      }
    }
  }, [searchParams, contests]);

  const handleOpenSubmitModal = (contest) => {
    setSelectedContest(contest);
    setSubmitSuccess('');
    setSubmitError('');
    setFormData({
      title: '',
      ingredients: '',
      cookingProcedure: '',
      tipContent: '',
      guestName: isAuthenticated ? (user?.fullName || user?.username) : '',
      guestEmail: isAuthenticated ? user?.email : '',
    });
  };

  const handleSubmitEntry = async (e) => {
    e.preventDefault();
    setSubmitError('');
    setSubmitSuccess('');

    // Form validation
    if (!formData.title.trim()) {
      setSubmitError('Please enter a submission title.');
      return;
    }

    if (!isAuthenticated) {
      if (!formData.guestName.trim() || !formData.guestEmail.trim()) {
        setSubmitError('Please provide your name and email as a guest participant.');
        return;
      }
    }

    if (selectedContest.contestType === 'RECIPE') {
      if (!formData.ingredients.trim() || !formData.cookingProcedure.trim()) {
        setSubmitError('Recipe contests require ingredients and cooking procedure.');
        return;
      }
    } else {
      if (!formData.tipContent.trim()) {
        setSubmitError('Tip contests require tip content.');
        return;
      }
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
      };

      const res = await contestApi.submitEntry(selectedContest.contestId, payload);
      if (res.data && res.data.success) {
        setSubmitSuccess(
          'Your contest entry has been submitted to Chef James Thew’s review atelier! Best of luck in the cook-off.'
        );
        // Increment local submission count
        setContests((prev) =>
          prev.map((c) =>
            c.contestId === selectedContest.contestId
              ? { ...c, entryCount: (c.entryCount || 0) + 1 }
              : c
          )
        );
      }
    } catch (err) {
      console.error(err);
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
            item.entryId === entryId
              ? { ...item, voteCount: Math.max(item.voteCount || 0, totalVotes) }
              : item
          );
          if (!sortVotesDescending) {
            return updated;
          }
          return [...updated].sort((a, b) => (b.voteCount || 0) - (a.voteCount || 0));
        });
      },
    });
  }, [selectedContestForVoting?.contestId, sortVotesDescending]);

  const handleOpenVotingModal = async (contest) => {
    setSelectedContestForVoting(contest);
    setVoteMessage({ type: '', text: '' });
    loadVotingEntries(contest.contestId, sortVotesDescending);
  };

  const loadVotingEntries = async (contestId, sortDesc) => {
    try {
      setLoadingVotingEntries(true);
      const res = await contestApi.getCommunityEntries(contestId, { orderByVotes: sortDesc });
      if (res.data?.success) {
        setVotingEntries(res.data.data || []);
      }
    } catch (err) {
      console.error(err);
      setVoteMessage({ type: 'danger', text: 'Failed to load entries for community voting.' });
    } finally {
      setLoadingVotingEntries(false);
    }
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

  const enrichedContests = contests.map((contest) => {
    const winnerAnn = winnerByContestId[contest.contestId];
    if (!winnerAnn) return contest;
    return {
      ...contest,
      hasWinner: true,
      winnerName: winnerAnn.winnerName || 'Contest Champion',
    };
  });

  const arenaStats = enrichedContests.reduce(
    (acc, contest) => {
      acc.total += 1;
      if (isContestEnded(contest)) {
        acc.closed += 1;
      } else {
        acc.active += 1;
      }
      acc.submissions += contest.entryCount || 0;
      return acc;
    },
    { total: 0, active: 0, closed: 0, submissions: 0 }
  );

  const normalizedQuery = searchQuery.trim().toLowerCase();
  const filteredContests = enrichedContests.filter((contest) => {
    const ended = isContestEnded(contest);
    if (statusFilter === 'ACTIVE' && ended) return false;
    if (statusFilter === 'CLOSED' && !ended) return false;
    if (typeFilter !== 'ALL' && contest.contestType !== typeFilter) return false;
    if (normalizedQuery) {
      const haystack = `${contest.title || ''} ${contest.description || ''}`.toLowerCase();
      if (!haystack.includes(normalizedQuery)) return false;
    }
    return true;
  });

  const handleResetFilters = () => {
    setStatusFilter('ALL');
    setTypeFilter('ALL');
    setSearchQuery('');
  };

  return (
    <div className="container py-5 luxury-contests">
      {/* 5-Star Hotel Haute Cuisine Header Banner */}
      <PageBanner
        tag="IV · COMPETITIVE ARENA"
        title="Culinary Contests"
        subtitle="Test your gastronomic skills in culinary contests curated by Chef James Thew."
        imageUrl="https://images.unsplash.com/photo-1556910103-1c02745aae4d?auto=format&fit=crop&w=1600&q=80"
      />

      {!loading && contests.length > 0 && (
        <>
          {/* Arena Stats Strip */}
          <div className="row g-3 mb-4">
            <div className="col-md-4">
              <div
                className="p-3 h-100"
                style={{
                  backgroundColor: 'var(--dp-color-surface)',
                  border: '1px solid var(--dp-color-rule)',
                }}
              >
                <div
                  className="font-monospace text-uppercase small mb-1"
                  style={{ color: 'var(--dp-color-ink-2)', letterSpacing: '0.1em' }}
                >
                  Total Contests
                </div>
                <div className="brand-font fs-3 fw-semibold" style={{ color: 'var(--dp-color-ink)' }}>
                  {arenaStats.total}
                </div>
              </div>
            </div>
            <div className="col-md-4">
              <div
                className="p-3 h-100"
                style={{
                  backgroundColor: 'var(--dp-color-surface)',
                  border: '1px solid var(--dp-color-rule)',
                  borderLeft: '3px solid var(--dp-color-success)',
                }}
              >
                <div
                  className="font-monospace text-uppercase small mb-1"
                  style={{ color: 'var(--dp-color-ink-2)', letterSpacing: '0.1em' }}
                >
                  Active Challenges
                </div>
                <div className="brand-font fs-3 fw-semibold" style={{ color: 'var(--dp-color-success)' }}>
                  {arenaStats.active}
                </div>
              </div>
            </div>
            <div className="col-md-4">
              <div
                className="p-3 h-100"
                style={{
                  backgroundColor: 'var(--dp-color-surface)',
                  border: '1px solid var(--dp-color-rule)',
                  borderLeft: '3px solid var(--dp-color-accent)',
                }}
              >
                <div
                  className="font-monospace text-uppercase small mb-1"
                  style={{ color: 'var(--dp-color-ink-2)', letterSpacing: '0.1em' }}
                >
                  Total Submissions
                </div>
                <div className="brand-font fs-3 fw-semibold" style={{ color: 'var(--dp-color-accent-text)' }}>
                  {arenaStats.submissions}
                </div>
              </div>
            </div>
          </div>

          {/* Filter & Search Bar */}
          <div
            className="p-3 mb-4 d-flex flex-column flex-lg-row justify-content-between align-items-stretch align-items-lg-center gap-3"
            style={{
              backgroundColor: 'var(--dp-color-surface)',
              border: '1px solid var(--dp-color-rule)',
            }}
          >
            <div className="d-flex flex-wrap gap-2" role="group" aria-label="Filter contests by status">
              {[
                { key: 'ALL', label: `All (${arenaStats.total})` },
                { key: 'ACTIVE', label: `Active (${arenaStats.active})` },
                { key: 'CLOSED', label: `Closed (${arenaStats.closed})` },
              ].map((tab) => {
                const isSelected = statusFilter === tab.key;
                return (
                  <button
                    key={tab.key}
                    type="button"
                    className="btn btn-sm font-monospace text-uppercase px-3 py-2"
                    onClick={() => setStatusFilter(tab.key)}
                    style={{
                      borderRadius: 0,
                      letterSpacing: '0.08em',
                      backgroundColor: isSelected ? 'var(--dp-color-field)' : 'transparent',
                      color: isSelected ? 'var(--dp-color-on-field)' : 'var(--dp-color-ink)',
                      border: `1px solid ${isSelected ? 'var(--dp-color-field)' : 'var(--dp-color-rule)'}`,
                    }}
                  >
                    {tab.label}
                  </button>
                );
              })}
            </div>

            <div className="d-flex flex-column flex-sm-row gap-2">
              <select
                className="form-select form-select-sm"
                aria-label="Filter by contest type"
                value={typeFilter}
                onChange={(e) => setTypeFilter(e.target.value)}
                style={{ borderRadius: 0, minWidth: '165px' }}
              >
                <option value="ALL">All Types</option>
                <option value="RECIPE">Recipe Contests</option>
                <option value="TIP">Tip Contests</option>
              </select>

              <input
                type="search"
                className="form-control form-control-sm"
                aria-label="Search contests"
                placeholder="Search contests..."
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                style={{ borderRadius: 0, minWidth: '210px' }}
              />
            </div>
          </div>
        </>
      )}

      {error && (
        <div className="alert alert-danger mb-4" role="alert" style={{ borderRadius: 0 }}>
          <span>{error}</span>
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
            backgroundColor: '#ffffff',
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
            backgroundColor: '#ffffff',
            border: '1px solid var(--dp-color-rule)',
          }}
        >
          <h4 className="brand-font mb-2">No Contests Match Your Filters</h4>
          <p className="text-muted mb-3">
            Try switching the status tab or clearing your search query.
          </p>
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
          {filteredContests.map((c) => (
            <ContestCard
              key={c.contestId}
              contest={c}
              onOpenVoting={handleOpenVotingModal}
              onOpenSubmit={handleOpenSubmitModal}
            />
          ))}
        </div>
      )}

      {/* Hall of Fame / Recent Winners Spotlight */}
      {!loading && recentWinners.length > 0 && (
        <section className="mt-5 pt-4 border-top" style={{ borderColor: 'var(--dp-color-rule)' }}>
          <div className="d-flex justify-content-between align-items-end flex-wrap gap-2 mb-3">
            <div>
              <span
                className="font-monospace small text-uppercase"
                style={{ color: 'var(--dp-color-accent-text)', letterSpacing: '0.12em' }}
              >
                Hall of Fame
              </span>
              <h2 className="brand-font h4 m-0">Recent Contest Champions</h2>
            </div>
            <Link
              to="/announcements"
              className="font-monospace small text-uppercase text-decoration-none"
              style={{ color: 'var(--dp-color-accent-text)', letterSpacing: '0.1em' }}
            >
              View All Winners &rarr;
            </Link>
          </div>
          <div className="row g-3">
            {recentWinners.map((winner) => (
              <div key={winner.announcementId} className="col-md-4">
                <div
                  className="p-3 h-100"
                  style={{
                    backgroundColor: 'var(--dp-color-surface)',
                    border: '1px solid var(--dp-color-rule)',
                    borderTop: '2px solid var(--dp-color-accent)',
                  }}
                >
                  <div
                    className="font-monospace text-uppercase small mb-1"
                    style={{ color: 'var(--dp-color-accent-text)', fontSize: '0.7rem' }}
                  >
                    Honored Winner
                  </div>
                  <div className="brand-font fs-5 mb-1">{winner.winnerName || 'Champion'}</div>
                  <div className="small text-muted">{winner.contestTitle || winner.title}</div>
                </div>
              </div>
            ))}
          </div>
        </section>
      )}

      {/* Entry Submission Modal */}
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

      {/* Community Entries & Voting Modal */}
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

      {/* Guest Email Verification for Voting Modal */}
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
