import React, { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { announcementApi, contestApi } from '../../services/api';
import { subscribeToContestVotes } from '../../services/realtimeClient';
import { useAuth } from '../../context/AuthContext';
import { getSafeMediaUrl } from '../../utils/safeUrl';
import { containsProfanity, PROFANITY_ERROR_MESSAGE } from '../../utils/profanityFilter';
import { CulinarySkeleton } from '../../components/common/CulinarySkeleton';
import { ContestEntryMediaPreview } from '../../components/common/ContestEntryMediaPreview';
import { ContestSubmitModal } from './contests/ContestSubmitModal';
import { ContestGuestVoteModal } from './contests/ContestGuestVoteModal';
import {
  DEFAULT_COVER_BY_TYPE,
  extractPrizeHighlight,
  getContestStages,
  getCountdownLabel,
  getJudgingCriteria,
  isContestEnded,
} from './contests/contestUtils';

export const ContestDetailPage = () => {
  const { id } = useParams();
  const { user, isAuthenticated } = useAuth();

  const [contest, setContest] = useState(null);
  const [entries, setEntries] = useState([]);
  const [winnerAnnouncement, setWinnerAnnouncement] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  const [sortVotesDescending, setSortVotesDescending] = useState(true);
  const [loadingEntries, setLoadingEntries] = useState(false);
  const [voteMessage, setVoteMessage] = useState({ type: '', text: '' });
  const [submittingVote, setSubmittingVote] = useState(false);
  const [liveVoteFeedActive, setLiveVoteFeedActive] = useState(false);

  // Guest vote modal state
  const [showGuestVoteModal, setShowGuestVoteModal] = useState(false);
  const [activeVoteEntry, setActiveVoteEntry] = useState(null);
  const [guestVoteEmail, setGuestVoteEmail] = useState('');

  // Entry submission modal state
  const [showSubmitModal, setShowSubmitModal] = useState(false);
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

  useEffect(() => {
    let isMounted = true;
    const loadDetail = async () => {
      try {
        setLoading(true);
        setError('');
        const [contestRes, entriesRes] = await Promise.all([
          contestApi.getById(id),
          contestApi.getCommunityEntries(id, { orderByVotes: true }),
        ]);

        if (!isMounted) return;
        if (contestRes.data?.success) {
          setContest(contestRes.data.data);
        } else {
          setError('Contest not found.');
        }

        if (entriesRes.data?.success) {
          setEntries(entriesRes.data.data || []);
        }

        // Load optional winner announcement without blocking main view
        try {
          const annRes = await announcementApi.getAll();
          if (isMounted && annRes?.data?.success && Array.isArray(annRes.data.data)) {
            const match = annRes.data.data.find(
              (ann) => String(ann.contestId) === String(id)
            );
            setWinnerAnnouncement(match || null);
          }
        } catch {
          // Optional enhancement; ignore if announcements endpoint fails
        }
      } catch (err) {
        if (!isMounted) return;
        console.error(err);
        setError('Failed to load contest details. Please try again later.');
      } finally {
        if (isMounted) setLoading(false);
      }
    };

    loadDetail();
    return () => {
      isMounted = false;
    };
  }, [id]);

  useEffect(() => {
    const contestId = contest?.contestId;
    if (!contestId) {
      setLiveVoteFeedActive(false);
      return undefined;
    }

    return subscribeToContestVotes({
      contestId,
      onStatusChange: setLiveVoteFeedActive,
      onVoteUpdated: ({ contestId: eventContestId, entryId, totalVotes }) => {
        if (eventContestId !== contestId) return;
        setEntries((prev) => {
          const updated = prev.map((item) =>
            item.entryId === entryId
              ? { ...item, voteCount: Math.max(item.voteCount || 0, totalVotes) }
              : item
          );
          if (!sortVotesDescending) return updated;
          return [...updated].sort((a, b) => (b.voteCount || 0) - (a.voteCount || 0));
        });
      },
    });
  }, [contest?.contestId, sortVotesDescending]);

  const handleToggleSort = async () => {
    const nextSort = !sortVotesDescending;
    setSortVotesDescending(nextSort);
    try {
      setLoadingEntries(true);
      const res = await contestApi.getCommunityEntries(id, { orderByVotes: nextSort });
      if (res.data?.success) {
        setEntries(res.data.data || []);
      }
    } catch (err) {
      console.error(err);
      setVoteMessage({ type: 'danger', text: 'Failed to reorder submissions.' });
    } finally {
      setLoadingEntries(false);
    }
  };

  const handleOpenSubmitModal = () => {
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
    setShowSubmitModal(true);
  };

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

    if (contest.contestType === 'RECIPE') {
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
        ingredients: contest.contestType === 'RECIPE' ? formData.ingredients.trim() : null,
        cookingProcedure: contest.contestType === 'RECIPE' ? formData.cookingProcedure.trim() : null,
        tipContent: contest.contestType === 'TIP' ? formData.tipContent.trim() : null,
        guestName: !isAuthenticated ? formData.guestName.trim() : null,
        guestEmail: !isAuthenticated ? formData.guestEmail.trim() : null,
        ...(formData.imageUrl?.trim() ? { imageUrl: formData.imageUrl.trim() } : {}),
        ...(formData.videoUrl?.trim() ? { videoUrl: formData.videoUrl.trim() } : {}),
        ...(formData.attachmentUrl?.trim() ? { attachmentUrl: formData.attachmentUrl.trim() } : {}),
        ...(formData.attachmentName?.trim() ? { attachmentName: formData.attachmentName.trim() } : {}),
      };

      const res = await contestApi.submitEntry(contest.contestId, payload);
      if (res.data?.success) {
        setSubmitSuccess(
          'Your contest entry has been submitted to Chef James Thew’s review atelier! Best of luck in the cook-off.'
        );
        setContest((prev) => ({ ...prev, entryCount: (prev.entryCount || 0) + 1 }));
        const entriesRes = await contestApi.getCommunityEntries(contest.contestId, {
          orderByVotes: sortVotesDescending,
        });
        if (entriesRes.data?.success) {
          setEntries(entriesRes.data.data || []);
        }
      }
    } catch (err) {
      console.error(err);
      setSubmitError(
        err.response?.data?.message || 'Failed to submit contest entry. Please check your inputs.'
      );
    } finally {
      setSubmitting(false);
    }
  };

  const handleVote = async (entry) => {
    if (!isAuthenticated) {
      setActiveVoteEntry(entry);
      setGuestVoteEmail('');
      setShowGuestVoteModal(true);
      return;
    }

    try {
      setSubmittingVote(true);
      const res = entry.hasUserVoted
        ? await contestApi.unvoteEntry(entry.entryId, {})
        : await contestApi.voteEntry(entry.entryId, {});
      if (res.data?.success) {
        const votedNow = Boolean(res.data.data?.hasVoted);
        setVoteMessage({
          type: 'success',
          text: res.data.data?.message || (votedNow
            ? 'Thank you! Your community vote has been recorded.'
            : 'Your vote has been removed.'),
        });
        setEntries((prev) =>
          prev.map((item) =>
            item.entryId === entry.entryId
              ? { ...item, voteCount: res.data.data.newVoteCount, hasUserVoted: votedNow }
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
      const res = activeVoteEntry.hasUserVoted
        ? await contestApi.unvoteEntry(activeVoteEntry.entryId, { guestEmail: guestVoteEmail.trim() })
        : await contestApi.voteEntry(activeVoteEntry.entryId, { guestEmail: guestVoteEmail.trim() });
      if (res.data?.success) {
        const votedNow = Boolean(res.data.data?.hasVoted);
        setVoteMessage({
          type: 'success',
          text: res.data.data?.message || (votedNow
            ? 'Thank you! Your guest vote has been verified and recorded.'
            : 'Your guest vote has been removed.'),
        });
        setEntries((prev) =>
          prev.map((item) =>
            item.entryId === activeVoteEntry.entryId
              ? { ...item, voteCount: res.data.data.newVoteCount, hasUserVoted: votedNow }
              : item
          )
        );
        setShowGuestVoteModal(false);
      }
    } catch (err) {
      setVoteMessage({
        type: 'danger',
        text: err.response?.data?.message || 'Vote verification failed.',
      });
    } finally {
      setSubmittingVote(false);
    }
  };

  if (loading) {
    return (
      <div className="container py-5">
        <CulinarySkeleton count={3} />
      </div>
    );
  }

  if (error || !contest) {
    return (
      <div className="container py-5">
        <div
          className="p-5 text-center"
          style={{ backgroundColor: 'var(--dp-color-surface)', border: '1px solid var(--dp-color-rule)' }}
        >
          <h3 className="brand-font mb-2">Contest Unavailable</h3>
          <p className="text-muted mb-4">{error || 'The requested contest could not be found.'}</p>
          <Link
            to="/contests"
            className="btn btn-outline-secondary font-monospace text-uppercase"
            style={{ borderRadius: 0, letterSpacing: '0.1em' }}
          >
            &larr; Back to All Contests
          </Link>
        </div>
      </div>
    );
  }

  const winningEntry = entries.find((item) => item.isWinner);
  const ended = isContestEnded({
    ...contest,
    hasWinner: Boolean(contest.hasWinner || winnerAnnouncement || winningEntry),
  });
  const isRecipe = contest.contestType === 'RECIPE';
  const coverImage = getSafeMediaUrl(contest.imageUrl) || DEFAULT_COVER_BY_TYPE[isRecipe ? 'RECIPE' : 'TIP'];
  const countdownLabel = getCountdownLabel(contest.endDate, ended);
  const prizeText = contest.prize || extractPrizeHighlight(contest.description);
  const stages = getContestStages(contest.startDate, ended);
  const criteria = getJudgingCriteria(contest.contestType);
  const totalVotes = entries.reduce((sum, item) => sum + (item.voteCount || 0), 0);

  return (
    <div className="container py-5 luxury-contest-detail">
      <div className="mb-3">
        <Link
          to="/contests"
          className="text-decoration-none font-monospace small text-uppercase"
          style={{ color: 'var(--dp-color-accent-text)', letterSpacing: '0.1em' }}
        >
          &larr; Back to All Contests
        </Link>
      </div>

      {/* Hero Header */}
      <div
        className="position-relative mb-4 overflow-hidden"
        style={{
          border: '1px solid var(--dp-color-rule)',
          backgroundColor: 'var(--dp-color-field)',
          minHeight: '280px',
        }}
      >
        <img
          src={coverImage}
          alt={contest.title}
          className="position-absolute top-0 start-0 w-100 h-100"
          style={{ objectFit: 'cover', opacity: 0.35 }}
        />
        <div
          className="position-relative p-4 p-md-5 d-flex flex-column justify-content-end"
          style={{ minHeight: '280px', zIndex: 1 }}
        >
          <div className="d-flex flex-wrap gap-2 mb-3">
            <span
              className="badge font-monospace text-uppercase"
              style={{
                backgroundColor: 'var(--dp-color-accent)',
                color: 'var(--dp-color-field)',
                borderRadius: 0,
                letterSpacing: '0.08em',
              }}
            >
              {isRecipe ? 'Recipe Contest' : 'Tip Contest'}
            </span>
            <span
              className="badge font-monospace text-uppercase"
              style={{
                backgroundColor: ended ? 'var(--dp-color-ink-2)' : 'var(--dp-color-success)',
                color: '#ffffff',
                borderRadius: 0,
                letterSpacing: '0.08em',
              }}
            >
              {ended ? 'Closed' : 'Active & Open'}
            </span>
            <span
              className="badge font-monospace"
              style={{
                backgroundColor: 'rgba(20, 18, 16, 0.75)',
                color: '#ffffff',
                border: '1px solid var(--dp-color-accent-hairline)',
                borderRadius: 0,
              }}
            >
              {countdownLabel}
            </span>
          </div>

          <h1 className="brand-font text-white mb-2" style={{ fontSize: '2.2rem' }}>
            {contest.title}
          </h1>

          <div className="d-flex flex-wrap align-items-center justify-content-between gap-3 mt-2">
            <span className="font-monospace small" style={{ color: 'var(--dp-color-on-field-2)' }}>
              Jury &amp; Curated by {contest.creatorName || 'Chef James Thew'} &middot;{' '}
              {contest.entryCount ?? entries.length} Submissions &middot; {totalVotes} Community Votes
            </span>

            {!ended && (
              <button
                type="button"
                className="btn btn-primary fw-semibold px-4"
                style={{
                  backgroundColor: 'var(--dp-color-accent)',
                  color: 'var(--dp-color-field)',
                  borderColor: 'var(--dp-color-accent)',
                  borderRadius: 0,
                  letterSpacing: '0.12em',
                }}
                onClick={handleOpenSubmitModal}
              >
                Submit Your Entry Now
              </button>
            )}
          </div>
        </div>
      </div>

      {/* Winner Spotlight (if concluded & winner exists) */}
      {(winnerAnnouncement || winningEntry) && (
        <div
          className="p-4 mb-4"
          style={{
            backgroundColor: 'var(--dp-color-accent-wash)',
            border: '1px solid var(--dp-color-accent)',
            borderLeft: '4px solid var(--dp-color-accent)',
          }}
        >
          <div
            className="font-monospace text-uppercase small fw-semibold mb-1"
            style={{ color: 'var(--dp-color-accent-text)', letterSpacing: '0.12em' }}
          >
            Official Winner Spotlight
          </div>
          <h4 className="brand-font text-dark mb-1">
            {winnerAnnouncement?.winnerName ||
              winningEntry?.participantName ||
              winningEntry?.guestName ||
              'Contest Champion'}
          </h4>
          <p className="text-muted small mb-0">
            {winnerAnnouncement?.title || `Winning Entry: ${winningEntry?.title}`}
          </p>
        </div>
      )}

      {/* Overview & Rules Grid */}
      <div className="row g-4 mb-5">
        <div className="col-lg-8">
          <div
            className="p-4 h-100"
            style={{
              backgroundColor: 'var(--dp-color-surface)',
              border: '1px solid var(--dp-color-rule)',
            }}
          >
            <h2 className="brand-font h4 mb-3">Challenge Brief &amp; Rules</h2>
            <p className="text-muted mb-4" style={{ whiteSpace: 'pre-line', lineHeight: 1.75 }}>
              {contest.description}
            </p>

            {/* 3-Stage Timeline */}
            <h3 className="font-monospace text-uppercase small mb-3" style={{ letterSpacing: '0.1em' }}>
              Competition Phases
            </h3>
            <div className="row g-2 mb-4">
              {stages.map((stage, index) => (
                <div key={stage.label} className="col-sm-4">
                  <div
                    className="p-3 h-100"
                    style={{
                      backgroundColor:
                        stage.state === 'active'
                          ? 'var(--dp-color-accent-wash)'
                          : 'var(--dp-color-ground-2)',
                      border: `1px solid ${
                        stage.state === 'active'
                          ? 'var(--dp-color-accent)'
                          : 'var(--dp-color-panel-line)'
                      }`,
                    }}
                  >
                    <div className="font-monospace small text-muted mb-1">Phase 0{index + 1}</div>
                    <div className="fw-semibold">{stage.label}</div>
                  </div>
                </div>
              ))}
            </div>

            {/* Judging Criteria */}
            <h3 className="font-monospace text-uppercase small mb-3" style={{ letterSpacing: '0.1em' }}>
              Judging Rubric
            </h3>
            <div className="d-flex flex-column gap-3">
              {criteria.map((criterion) => (
                <div key={criterion.name}>
                  <div className="d-flex justify-content-between small mb-1">
                    <span className="fw-semibold">{criterion.name}</span>
                    <span className="font-monospace">{criterion.weight}%</span>
                  </div>
                  <div
                    className="progress"
                    style={{ height: '6px', borderRadius: 0, backgroundColor: 'var(--dp-color-ground-2)' }}
                  >
                    <div
                      className="progress-bar"
                      role="progressbar"
                      aria-valuenow={criterion.weight}
                      aria-valuemin={0}
                      aria-valuemax={100}
                      style={{
                        width: `${criterion.weight}%`,
                        backgroundColor: 'var(--dp-color-accent)',
                      }}
                    />
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>

        <div className="col-lg-4">
          <div
            className="p-4 h-100 d-flex flex-column gap-3"
            style={{
              backgroundColor: 'var(--dp-color-surface)',
              border: '1px solid var(--dp-color-rule)',
            }}
          >
            <div>
              <div
                className="font-monospace text-uppercase small mb-1"
                style={{ color: 'var(--dp-color-accent-text)', letterSpacing: '0.1em' }}
              >
                Prize Pool
              </div>
              <p className="mb-0 small" style={{ lineHeight: 1.6 }}>
                {prizeText || 'Grand Culinary Recognition & Chef James Thew Atelier Feature.'}
              </p>
            </div>

            <hr className="my-1" style={{ borderColor: 'var(--dp-color-rule)' }} />

            <div className="small d-flex flex-column gap-2">
              <div className="d-flex justify-content-between">
                <span className="text-muted">Opens</span>
                <span className="fw-semibold">{new Date(contest.startDate).toLocaleDateString()}</span>
              </div>
              <div className="d-flex justify-content-between">
                <span className="text-muted">Closes</span>
                <span className="fw-semibold">{new Date(contest.endDate).toLocaleDateString()}</span>
              </div>
              <div className="d-flex justify-content-between">
                <span className="text-muted">Head Jury</span>
                <span className="fw-semibold">{contest.creatorName || 'Chef James Thew'}</span>
              </div>
              <div className="d-flex justify-content-between">
                <span className="text-muted">Submissions</span>
                <span className="font-monospace fw-semibold">{contest.entryCount ?? entries.length}</span>
              </div>
            </div>
          </div>
        </div>
      </div>

      {/* Community Entries & Voting Arena */}
      <div className="mb-4">
        <div className="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-3">
          <div>
            <span
              className="font-monospace small text-uppercase"
              style={{ color: 'var(--dp-color-accent-text)', letterSpacing: '0.12em' }}
            >
              Community Arena
            </span>
            <h2 className="brand-font h3 m-0">Submissions &amp; Leaderboard</h2>
          </div>

          <div className="d-flex align-items-center gap-2">
            {liveVoteFeedActive && (
              <span
                className="badge font-monospace text-uppercase"
                style={{
                  backgroundColor: 'var(--dp-color-accent)',
                  color: 'var(--dp-color-field)',
                  borderRadius: 0,
                }}
              >
                Live Tally
              </span>
            )}
            <button
              type="button"
              className="btn btn-sm btn-outline-secondary font-monospace"
              style={{ borderRadius: 0 }}
              onClick={handleToggleSort}
            >
              Order: {sortVotesDescending ? 'Most Voted First' : 'Newest Submissions'}
            </button>
          </div>
        </div>

        {voteMessage.text && (
          <div className={`alert alert-${voteMessage.type} mb-3`} style={{ borderRadius: 0 }}>
            {voteMessage.text}
          </div>
        )}

        {loadingEntries ? (
          <CulinarySkeleton count={2} />
        ) : entries.length === 0 ? (
          <div
            className="p-5 text-center"
            style={{
              backgroundColor: 'var(--dp-color-surface)',
              border: '1px solid var(--dp-color-rule)',
            }}
          >
            <h4 className="brand-font mb-2">No Submissions Yet</h4>
            <p className="text-muted small mb-3">
              Be the first culinarian to submit an entry to this challenge.
            </p>
            {!ended && (
              <button
                type="button"
                className="btn btn-primary"
                style={{
                  backgroundColor: 'var(--dp-color-field)',
                  color: 'var(--dp-color-on-field)',
                  borderRadius: 0,
                }}
                onClick={handleOpenSubmitModal}
              >
                Submit Your Entry Now
              </button>
            )}
          </div>
        ) : (
          <div className="row g-4">
            {entries.map((entry, idx) => {
              const isLeader = idx === 0 && sortVotesDescending && (entry.voteCount || 0) > 0;
              return (
                <div key={entry.entryId} className="col-lg-6">
                  <div
                    className="card h-100 p-4 d-flex flex-column"
                    style={{
                      backgroundColor: 'var(--dp-color-surface)',
                      border: isLeader
                        ? '1px solid var(--dp-color-accent)'
                        : '1px solid var(--dp-color-rule)',
                      borderRadius: 0,
                    }}
                  >
                    <div className="d-flex justify-content-between align-items-start gap-2 mb-2">
                      <span className="font-monospace small text-muted">
                        #{idx + 1} &middot; by {entry.participantName || entry.guestName || 'Anonymous Culinarian'}
                      </span>
                      {entry.isWinner ? (
                        <span
                          className="badge font-monospace"
                          style={{
                            backgroundColor: 'var(--dp-color-success)',
                            color: '#ffffff',
                            borderRadius: 0,
                          }}
                        >
                          Official Winner
                        </span>
                      ) : isLeader ? (
                        <span
                          className="badge font-monospace"
                          style={{
                            backgroundColor: 'var(--dp-color-accent)',
                            color: 'var(--dp-color-field)',
                            borderRadius: 0,
                          }}
                        >
                          Community Favorite
                        </span>
                      ) : null}
                    </div>

                    <h3 className="brand-font h5 mb-3">{entry.title}</h3>

                    <ContestEntryMediaPreview entry={entry} />

                    {entry.ingredients && (
                      <div className="small mb-2">
                        <strong className="d-block">Ingredients:</strong>
                        <p className="text-muted mb-0" style={{ whiteSpace: 'pre-line' }}>
                          {entry.ingredients}
                        </p>
                      </div>
                    )}

                    {entry.cookingProcedure && (
                      <div className="small mb-2">
                        <strong className="d-block">Method:</strong>
                        <p className="text-muted mb-0" style={{ whiteSpace: 'pre-line' }}>
                          {entry.cookingProcedure}
                        </p>
                      </div>
                    )}

                    {entry.tipContent && (
                      <div className="small mb-3">
                        <strong className="d-block">Culinary Tip:</strong>
                        <p className="text-muted mb-0" style={{ whiteSpace: 'pre-line' }}>
                          {entry.tipContent}
                        </p>
                      </div>
                    )}

                    <div
                      className="mt-auto pt-3 border-top d-flex justify-content-between align-items-center"
                      style={{ borderColor: 'var(--dp-color-rule)' }}
                    >
                      <span className="font-monospace fw-semibold">
                        {entry.voteCount || 0} Votes
                      </span>
                      <button
                        type="button"
                        className="btn btn-sm font-monospace text-uppercase px-3"
                        disabled={submittingVote || ended}
                        onClick={() => handleVote(entry)}
                        title={entry.hasUserVoted ? 'Click again to remove your vote' : 'Vote for this entry'}
                        style={{
                          borderRadius: 0,
                          backgroundColor: entry.hasUserVoted
                            ? 'var(--dp-color-success)'
                            : 'var(--dp-color-field)',
                          color: '#ffffff',
                          letterSpacing: '0.08em',
                        }}
                      >
                        {ended ? 'Voting Closed' : entry.hasUserVoted ? 'Voted · Unvote' : 'Vote'}
                      </button>
                    </div>
                  </div>
                </div>
              );
            })}
          </div>
        )}
      </div>

      <ContestSubmitModal
        selectedContest={showSubmitModal ? contest : null}
        onClose={() => setShowSubmitModal(false)}
        onSubmit={handleSubmitEntry}
        formData={formData}
        setFormData={setFormData}
        submitting={submitting}
        submitSuccess={submitSuccess}
        submitError={submitError}
        isAuthenticated={isAuthenticated}
        user={user}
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

export default ContestDetailPage;
