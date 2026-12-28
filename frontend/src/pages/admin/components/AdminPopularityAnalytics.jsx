import React, { useState, useEffect, useCallback, useMemo } from 'react';
import { Link } from 'react-router-dom';
import { recipeApi, contestApi, feedbackApi } from '../../../services/api';

const SCOPE_OPTIONS = [
  { key: 'ALL', label: 'All Highlights' },
  { key: 'RECIPES', label: 'Top Recipes' },
  { key: 'TIPS', label: 'Top Cooking Tips' },
  { key: 'CONTESTS', label: 'Top Contests' },
  { key: 'PEOPLE', label: 'Top People' },
];

const RECIPE_METRIC_OPTIONS = [
  { value: 'engagement', label: 'Engagement Score' },
  { value: 'views', label: 'Most Viewed' },
  { value: 'shares', label: 'Most Shared' },
  { value: 'reviews', label: 'Most Reviewed' },
];

const formatNumber = (value) => new Intl.NumberFormat('en-US').format(Number(value) || 0);

const getRankBadgeStyle = (index) => {
  if (index === 0) {
    return {
      backgroundColor: 'var(--dp-color-accent)',
      color: '#ffffff',
      borderRadius: 0,
      minWidth: '28px',
    };
  }
  if (index === 1) {
    return {
      backgroundColor: 'var(--dp-color-field)',
      color: '#ffffff',
      borderRadius: 0,
      minWidth: '28px',
    };
  }
  return {
    backgroundColor: 'var(--dp-color-ground-2)',
    color: 'var(--dp-color-ink)',
    border: '1px solid var(--dp-color-rule)',
    borderRadius: 0,
    minWidth: '28px',
  };
};

export const AdminPopularityAnalytics = () => {
  const [scope, setScope] = useState('ALL');
  const [recipeMetric, setRecipeMetric] = useState('engagement');
  const [peopleGroup, setPeopleGroup] = useState('CREATORS');
  const [limit, setLimit] = useState(5);
  const [loadState, setLoadState] = useState('loading');
  const [errorMessage, setErrorMessage] = useState('');
  const [data, setData] = useState({
    catalog: null,
    contest: null,
    community: null,
  });

  const fetchAnalytics = useCallback(async (signal) => {
    const hasCatalogApi = typeof recipeApi?.getPopularityAnalytics === 'function';
    const hasContestApi = typeof contestApi?.getPopularityAnalytics === 'function';
    const hasCommunityApi = typeof feedbackApi?.getPopularityAnalytics === 'function';
    if (!hasCatalogApi && !hasContestApi && !hasCommunityApi) {
      setLoadState('empty');
      return;
    }

    setLoadState('loading');
    setErrorMessage('');
    try {
      const params = { limit: Math.max(limit, 10) };
      const [catalogRes, contestRes, communityRes] = await Promise.allSettled([
        hasCatalogApi ? recipeApi.getPopularityAnalytics(params, signal) : Promise.resolve(null),
        hasContestApi ? contestApi.getPopularityAnalytics(params, signal) : Promise.resolve(null),
        hasCommunityApi ? feedbackApi.getPopularityAnalytics(params, signal) : Promise.resolve(null),
      ]);

      const wasCanceled = [catalogRes, contestRes, communityRes].some(
        (res) => res.status === 'rejected' && res.reason?.code === 'ERR_CANCELED'
      );
      if (wasCanceled) return;

      const catalog = catalogRes.status === 'fulfilled' && catalogRes.value?.data?.success
        ? catalogRes.value.data.data
        : null;
      const contest = contestRes.status === 'fulfilled' && contestRes.value?.data?.success
        ? contestRes.value.data.data
        : null;
      const community = communityRes.status === 'fulfilled' && communityRes.value?.data?.success
        ? communityRes.value.data.data
        : null;

      if (!catalog && !contest && !community) {
        throw new Error('Unable to load popularity analytics from backend services.');
      }

      setData({ catalog, contest, community });
      const hasAnyItems = Boolean(
        catalog?.topRecipes?.length ||
        catalog?.topTips?.length ||
        contest?.topContests?.length ||
        community?.topReviewers?.length
      );
      setLoadState(hasAnyItems ? 'success' : 'empty');
    } catch (err) {
      if (err?.code === 'ERR_CANCELED') return;
      setErrorMessage(err?.response?.data?.message || err?.message || 'Unable to load engagement statistics.');
      setLoadState('error');
    }
  }, [limit]);

  useEffect(() => {
    const controller = new AbortController();
    fetchAnalytics(controller.signal);
    return () => controller.abort();
  }, [fetchAnalytics]);

  const sortedTopRecipes = useMemo(() => {
    const list = [...(data.catalog?.topRecipes || [])];
    list.sort((a, b) => {
      if (recipeMetric === 'views') return (b.viewCount || 0) - (a.viewCount || 0);
      if (recipeMetric === 'shares') return (b.shareCount || 0) - (a.shareCount || 0);
      if (recipeMetric === 'reviews') return (b.feedbackCount || 0) - (a.feedbackCount || 0);
      return (b.engagementScore || 0) - (a.engagementScore || 0);
    });
    return list.slice(0, limit);
  }, [data.catalog?.topRecipes, recipeMetric, limit]);

  const topTips = useMemo(
    () => (data.catalog?.topTips || []).slice(0, limit),
    [data.catalog?.topTips, limit]
  );

  const topContests = useMemo(
    () => (data.contest?.topContests || []).slice(0, limit),
    [data.contest?.topContests, limit]
  );

  const topEntries = useMemo(
    () => (data.contest?.topEntries || []).slice(0, limit),
    [data.contest?.topEntries, limit]
  );

  const topCreators = useMemo(
    () => (data.catalog?.topCreators || []).slice(0, limit),
    [data.catalog?.topCreators, limit]
  );

  const topParticipants = useMemo(
    () => (data.contest?.topParticipants || []).slice(0, limit),
    [data.contest?.topParticipants, limit]
  );

  const topReviewers = useMemo(
    () => (data.community?.topReviewers || []).slice(0, limit),
    [data.community?.topReviewers, limit]
  );

  const showRecipes = scope === 'ALL' || scope === 'RECIPES';
  const showTips = scope === 'ALL' || scope === 'TIPS';
  const showContests = scope === 'ALL' || scope === 'CONTESTS';
  const showPeople = scope === 'ALL' || scope === 'PEOPLE';

  return (
    <section className="col-12 mt-4" aria-labelledby="popularity-analytics-title">
      <div
        className="p-4"
        style={{
          backgroundColor: '#ffffff',
          border: '1px solid var(--dp-color-panel-line)',
        }}
      >
        {/* Header Bar */}
        <div
          className="d-flex flex-wrap justify-content-between align-items-center mb-4 pb-3 border-bottom gap-3"
          style={{ borderColor: 'var(--dp-color-panel-line)' }}
        >
          <div>
            <div
              className="roman-numeral mb-1"
              style={{
                fontSize: '0.75rem',
                letterSpacing: '0.15em',
                color: 'var(--dp-color-accent)',
              }}
            >
              VI. ENGAGEMENT &amp; POPULARITY INTELLIGENCE
            </div>
            <h4 id="popularity-analytics-title" className="brand-font mb-1 text-dark">
              Most Popular Content &amp; Top Contributors
            </h4>
            <p className="small text-muted mb-0 font-monospace">
              Filter platform interest across recipes, cooking tips, contests, and community members.
            </p>
          </div>
          <div className="d-flex flex-wrap align-items-center gap-2">
            <label className="visually-hidden" htmlFor="popularity-limit-select">
              Top items limit
            </label>
            <select
              id="popularity-limit-select"
              className="form-select form-select-sm font-monospace"
              style={{ width: 'auto', borderRadius: 0, borderColor: 'var(--dp-color-rule)' }}
              value={limit}
              onChange={(e) => setLimit(Number(e.target.value))}
            >
              <option value={5}>Top 5</option>
              <option value={10}>Top 10</option>
            </select>
            <button
              type="button"
              className="btn btn-sm btn-outline-dark font-monospace"
              style={{ borderRadius: 0, fontSize: '0.75rem', letterSpacing: '0.08em' }}
              onClick={() => fetchAnalytics()}
              disabled={loadState === 'loading'}
            >
              {loadState === 'loading' ? 'Refreshing…' : '↻ Refresh'}
            </button>
          </div>
        </div>

        {/* Summary KPI Strip */}
        {loadState === 'success' && (
          <div className="row g-3 mb-4">
            <div className="col-6 col-lg-3">
              <div className="p-3 border" style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}>
                <div className="small font-monospace text-uppercase text-muted" style={{ fontSize: '0.72rem' }}>Total Views</div>
                <div className="brand-font h4 mb-0 text-dark">
                  {formatNumber((data.catalog?.totalRecipeViews || 0) + (data.catalog?.totalTipViews || 0))}
                </div>
                <div className="small font-monospace text-muted" style={{ fontSize: '0.72rem' }}>
                  {formatNumber(data.catalog?.totalRecipeViews)} recipes &middot; {formatNumber(data.catalog?.totalTipViews)} tips
                </div>
              </div>
            </div>
            <div className="col-6 col-lg-3">
              <div className="p-3 border" style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}>
                <div className="small font-monospace text-uppercase text-muted" style={{ fontSize: '0.72rem' }}>Recipe Shares</div>
                <div className="brand-font h4 mb-0 text-dark">
                  {formatNumber(data.community?.totalShares ?? data.catalog?.totalRecipeShares)}
                </div>
                <div className="small font-monospace text-muted" style={{ fontSize: '0.72rem' }}>
                  Community social reach
                </div>
              </div>
            </div>
            <div className="col-6 col-lg-3">
              <div className="p-3 border" style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}>
                <div className="small font-monospace text-uppercase text-muted" style={{ fontSize: '0.72rem' }}>Contest Votes</div>
                <div className="brand-font h4 mb-0 text-dark">
                  {formatNumber(data.contest?.totalVotes)}
                </div>
                <div className="small font-monospace text-muted" style={{ fontSize: '0.72rem' }}>
                  Across {formatNumber(data.contest?.totalEntries)} submissions
                </div>
              </div>
            </div>
            <div className="col-6 col-lg-3">
              <div className="p-3 border" style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}>
                <div className="small font-monospace text-uppercase text-muted" style={{ fontSize: '0.72rem' }}>Avg Rating</div>
                <div className="brand-font h4 mb-0 text-dark">
                  {data.community?.overallAverageRating ? `${data.community.overallAverageRating} ★` : '—'}
                </div>
                <div className="small font-monospace text-muted" style={{ fontSize: '0.72rem' }}>
                  {formatNumber(data.community?.totalFeedbacks)} total reviews
                </div>
              </div>
            </div>
          </div>
        )}

        {/* Filter Controls */}
        <div
          className="d-flex flex-wrap justify-content-between align-items-center gap-3 p-3 mb-4 border"
          style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}
        >
          <div className="btn-group btn-group-sm flex-wrap" role="group" aria-label="Popularity scope filter">
            {SCOPE_OPTIONS.map((option) => (
              <button
                key={option.key}
                type="button"
                className={`btn font-monospace ${scope === option.key ? 'btn-dark' : 'btn-outline-secondary'}`}
                style={{
                  borderRadius: 0,
                  backgroundColor: scope === option.key ? 'var(--dp-color-field)' : '#ffffff',
                  color: scope === option.key ? 'var(--dp-color-on-field)' : 'var(--dp-color-ink)',
                  borderColor: 'var(--dp-color-rule)',
                  fontSize: '0.75rem',
                  letterSpacing: '0.05em',
                }}
                onClick={() => setScope(option.key)}
              >
                {option.label}
              </button>
            ))}
          </div>

          {showRecipes && (
            <div className="d-flex align-items-center gap-2">
              <label
                htmlFor="overview-recipe-metric"
                className="small font-monospace text-uppercase text-muted mb-0"
                style={{ fontSize: '0.72rem' }}
              >
                Rank Recipes By:
              </label>
              <select
                id="overview-recipe-metric"
                className="form-select form-select-sm font-monospace"
                style={{ width: 'auto', borderRadius: 0, borderColor: 'var(--dp-color-rule)' }}
                value={recipeMetric}
                onChange={(e) => setRecipeMetric(e.target.value)}
              >
                {RECIPE_METRIC_OPTIONS.map((opt) => (
                  <option key={opt.value} value={opt.value}>{opt.label}</option>
                ))}
              </select>
            </div>
          )}
        </div>

        {/* 4 UI States */}
        {loadState === 'loading' && (
          <div className="py-5 text-center" role="status">
            <div className="spinner-border text-secondary" role="status" />
            <p className="small text-muted font-monospace mt-2 mb-0">Calculating platform popularity statistics…</p>
          </div>
        )}

        {loadState === 'error' && (
          <div className="alert alert-warning d-flex flex-wrap justify-content-between align-items-center gap-3 mb-0" role="alert" style={{ borderRadius: 0 }}>
            <span>{errorMessage}</span>
            <button type="button" className="btn btn-sm btn-outline-dark font-monospace" style={{ borderRadius: 0 }} onClick={() => fetchAnalytics()}>
              Retry
            </button>
          </div>
        )}

        {loadState === 'empty' && (
          <div className="p-4 text-center border text-muted" style={{ borderColor: 'var(--dp-color-rule)' }}>
            <p className="mb-0 font-monospace small">No engagement statistics recorded yet. Views, shares, reviews, and votes will appear here.</p>
          </div>
        )}

        {loadState === 'success' && (
          <div className="row g-4">
            {/* TOP RECIPES */}
            {showRecipes && (
              <div className={scope === 'ALL' ? 'col-lg-6' : 'col-12'}>
                <div className="h-100 border p-3" style={{ borderColor: 'var(--dp-color-rule)' }}>
                  <div className="d-flex justify-content-between align-items-center mb-3 pb-2 border-bottom" style={{ borderColor: 'var(--dp-color-rule)' }}>
                    <h5 className="brand-font h5 mb-0 text-dark">Most Popular Recipes</h5>
                    <span className="small font-monospace text-muted">
                      {RECIPE_METRIC_OPTIONS.find((m) => m.value === recipeMetric)?.label}
                    </span>
                  </div>
                  {sortedTopRecipes.length === 0 ? (
                    <p className="small text-muted mb-0">No recipe statistics available yet.</p>
                  ) : (
                    <div className="d-flex flex-column gap-2">
                      {sortedTopRecipes.map((recipe, idx) => (
                        <div
                          key={recipe.recipeId}
                          className="d-flex justify-content-between align-items-center gap-3 p-2 border"
                          style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}
                        >
                          <div className="d-flex align-items-center gap-2 overflow-hidden">
                            <span className="badge font-monospace text-center" style={getRankBadgeStyle(idx)}>
                              #{idx + 1}
                            </span>
                            <div className="overflow-hidden">
                              <Link
                                to={`/recipes/${recipe.recipeId}`}
                                className="fw-semibold text-dark text-decoration-none d-block text-truncate"
                                title={recipe.title}
                              >
                                {recipe.title}
                              </Link>
                              <div className="small text-muted font-monospace text-truncate" style={{ fontSize: '0.72rem' }}>
                                {recipe.authorName} &middot; {recipe.categoryName}
                              </div>
                            </div>
                          </div>
                          <div className="d-flex align-items-center gap-1 flex-shrink-0 font-monospace" style={{ fontSize: '0.72rem' }}>
                            <span className="badge bg-white text-dark border" style={{ borderRadius: 0 }} title="Views">
                              {formatNumber(recipe.viewCount)} views
                            </span>
                            <span className="badge bg-white text-dark border" style={{ borderRadius: 0 }} title="Shares">
                              {formatNumber(recipe.shareCount)} shares
                            </span>
                            <span className="badge bg-white text-dark border" style={{ borderRadius: 0 }} title="Reviews">
                              {formatNumber(recipe.feedbackCount)} rev
                            </span>
                          </div>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              </div>
            )}

            {/* TOP COOKING TIPS */}
            {showTips && (
              <div className={scope === 'ALL' ? 'col-lg-6' : 'col-12'}>
                <div className="h-100 border p-3" style={{ borderColor: 'var(--dp-color-rule)' }}>
                  <div className="d-flex justify-content-between align-items-center mb-3 pb-2 border-bottom" style={{ borderColor: 'var(--dp-color-rule)' }}>
                    <h5 className="brand-font h5 mb-0 text-dark">Most Viewed Cooking Tips</h5>
                    <span className="small font-monospace text-muted">By Views</span>
                  </div>
                  {topTips.length === 0 ? (
                    <p className="small text-muted mb-0">No cooking tip statistics available yet.</p>
                  ) : (
                    <div className="d-flex flex-column gap-2">
                      {topTips.map((tip, idx) => (
                        <div
                          key={tip.tipId}
                          className="d-flex justify-content-between align-items-center gap-3 p-2 border"
                          style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}
                        >
                          <div className="d-flex align-items-center gap-2 overflow-hidden">
                            <span className="badge font-monospace text-center" style={getRankBadgeStyle(idx)}>
                              #{idx + 1}
                            </span>
                            <div className="overflow-hidden">
                              <div className="fw-semibold text-dark text-truncate" title={tip.title}>
                                {tip.title}
                              </div>
                              <div className="small text-muted font-monospace text-truncate" style={{ fontSize: '0.72rem' }}>
                                {tip.authorName} &middot; {tip.isFree ? 'Free' : 'Members'} {tip.hasVideo ? '· Video' : ''}
                              </div>
                            </div>
                          </div>
                          <span className="badge bg-white text-dark border font-monospace flex-shrink-0" style={{ borderRadius: 0, fontSize: '0.72rem' }}>
                            {formatNumber(tip.viewCount)} views
                          </span>
                        </div>
                      ))}
                    </div>
                  )}
                </div>
              </div>
            )}

            {/* TOP CONTESTS & ENTRIES */}
            {showContests && (
              <div className={scope === 'ALL' ? 'col-lg-6' : 'col-12'}>
                <div className="h-100 border p-3" style={{ borderColor: 'var(--dp-color-rule)' }}>
                  <div className="d-flex justify-content-between align-items-center mb-3 pb-2 border-bottom" style={{ borderColor: 'var(--dp-color-rule)' }}>
                    <h5 className="brand-font h5 mb-0 text-dark">Most Engaging Contests &amp; Entries</h5>
                    <span className="small font-monospace text-muted">By Votes &amp; Entries</span>
                  </div>
                  {topContests.length === 0 && topEntries.length === 0 ? (
                    <p className="small text-muted mb-0">No contest engagement data yet.</p>
                  ) : (
                    <>
                      <div className="d-flex flex-column gap-2 mb-3">
                        {topContests.map((contest, idx) => (
                          <div
                            key={contest.contestId}
                            className="d-flex justify-content-between align-items-center gap-3 p-2 border"
                            style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}
                          >
                            <div className="d-flex align-items-center gap-2 overflow-hidden">
                              <span className="badge font-monospace text-center" style={getRankBadgeStyle(idx)}>
                                #{idx + 1}
                              </span>
                              <div className="overflow-hidden">
                                <div className="fw-semibold text-dark text-truncate" title={contest.title}>
                                  {contest.title}
                                </div>
                                <div className="small text-muted font-monospace" style={{ fontSize: '0.72rem' }}>
                                  {contest.contestType} &middot; {contest.isActive ? 'Active' : 'Closed'}
                                </div>
                              </div>
                            </div>
                            <div className="d-flex align-items-center gap-1 flex-shrink-0 font-monospace" style={{ fontSize: '0.72rem' }}>
                              <span className="badge bg-white text-dark border" style={{ borderRadius: 0 }}>
                                {formatNumber(contest.entryCount)} entries
                              </span>
                              <span className="badge bg-white text-dark border" style={{ borderRadius: 0 }}>
                                {formatNumber(contest.totalVotes)} votes
                              </span>
                            </div>
                          </div>
                        ))}
                      </div>
                      {topEntries.length > 0 && (
                        <div>
                          <div className="small font-monospace text-uppercase text-muted mb-2" style={{ fontSize: '0.72rem' }}>
                            Top Voted Submissions
                          </div>
                          <div className="d-flex flex-column gap-1">
                            {topEntries.slice(0, 3).map((entry) => (
                              <div key={entry.entryId} className="d-flex justify-content-between align-items-center small py-1 border-bottom" style={{ borderColor: 'var(--dp-color-rule)' }}>
                                <span className="text-truncate me-2">
                                  <strong>{entry.title}</strong> <span className="text-muted">by {entry.submitterName}</span>
                                </span>
                                <span className="badge bg-light text-dark border font-monospace flex-shrink-0" style={{ borderRadius: 0 }}>
                                  {formatNumber(entry.voteCount)} votes
                                </span>
                              </div>
                            ))}
                          </div>
                        </div>
                      )}
                    </>
                  )}
                </div>
              </div>
            )}

            {/* TOP PEOPLE (CREATORS / CONTESTANTS / REVIEWERS) */}
            {showPeople && (
              <div className={scope === 'ALL' ? 'col-lg-6' : 'col-12'}>
                <div className="h-100 border p-3" style={{ borderColor: 'var(--dp-color-rule)' }}>
                  <div className="d-flex flex-wrap justify-content-between align-items-center gap-2 mb-3 pb-2 border-bottom" style={{ borderColor: 'var(--dp-color-rule)' }}>
                    <h5 className="brand-font h5 mb-0 text-dark">Most Popular &amp; Active People</h5>
                    <div className="btn-group btn-group-sm" role="group" aria-label="People leaderboard category">
                      {[
                        { key: 'CREATORS', label: 'Chefs & Authors' },
                        { key: 'CONTESTANTS', label: 'Contestants' },
                        { key: 'REVIEWERS', label: 'Reviewers' },
                      ].map((tab) => (
                        <button
                          key={tab.key}
                          type="button"
                          className={`btn font-monospace ${peopleGroup === tab.key ? 'btn-dark' : 'btn-outline-secondary'}`}
                          style={{ borderRadius: 0, fontSize: '0.7rem' }}
                          onClick={() => setPeopleGroup(tab.key)}
                        >
                          {tab.label}
                        </button>
                      ))}
                    </div>
                  </div>

                  {peopleGroup === 'CREATORS' && (
                    topCreators.length === 0 ? (
                      <p className="small text-muted mb-0">No author engagement statistics yet.</p>
                    ) : (
                      <div className="d-flex flex-column gap-2">
                        {topCreators.map((creator, idx) => (
                          <div
                            key={`${creator.authorId}-${creator.authorName}`}
                            className="d-flex justify-content-between align-items-center gap-3 p-2 border"
                            style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}
                          >
                            <div className="d-flex align-items-center gap-2 overflow-hidden">
                              <span className="badge font-monospace text-center" style={getRankBadgeStyle(idx)}>
                                #{idx + 1}
                              </span>
                              <div className="overflow-hidden">
                                <div className="fw-semibold text-dark text-truncate">{creator.authorName}</div>
                                <div className="small text-muted font-monospace" style={{ fontSize: '0.72rem' }}>
                                  {creator.recipeCount} recipes &middot; {creator.tipCount} tips
                                </div>
                              </div>
                            </div>
                            <div className="d-flex align-items-center gap-1 flex-shrink-0 font-monospace" style={{ fontSize: '0.72rem' }}>
                              <span className="badge bg-white text-dark border" style={{ borderRadius: 0 }}>
                                {formatNumber(creator.totalViews)} views
                              </span>
                              <span className="badge bg-white text-dark border" style={{ borderRadius: 0 }}>
                                {formatNumber(creator.totalShares)} shares
                              </span>
                              <span className="badge bg-white text-dark border" style={{ borderRadius: 0 }}>
                                {formatNumber(creator.totalFeedbacks)} rev
                              </span>
                            </div>
                          </div>
                        ))}
                      </div>
                    )
                  )}

                  {peopleGroup === 'CONTESTANTS' && (
                    topParticipants.length === 0 ? (
                      <p className="small text-muted mb-0">No contest participant statistics yet.</p>
                    ) : (
                      <div className="d-flex flex-column gap-2">
                        {topParticipants.map((person, idx) => (
                          <div
                            key={`${person.userId ?? person.submitterEmail}-${idx}`}
                            className="d-flex justify-content-between align-items-center gap-3 p-2 border"
                            style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}
                          >
                            <div className="d-flex align-items-center gap-2 overflow-hidden">
                              <span className="badge font-monospace text-center" style={getRankBadgeStyle(idx)}>
                                #{idx + 1}
                              </span>
                              <div className="overflow-hidden">
                                <div className="fw-semibold text-dark text-truncate">{person.submitterName}</div>
                                <div className="small text-muted font-monospace text-truncate" style={{ fontSize: '0.72rem' }}>
                                  {person.isGuest ? 'Guest' : 'Member'} &middot; {person.entryCount} entries
                                  {person.winCount > 0 ? ` · ${person.winCount} win` : ''}
                                </div>
                              </div>
                            </div>
                            <span className="badge bg-white text-dark border font-monospace flex-shrink-0" style={{ borderRadius: 0, fontSize: '0.72rem' }}>
                              {formatNumber(person.totalVotes)} votes
                            </span>
                          </div>
                        ))}
                      </div>
                    )
                  )}

                  {peopleGroup === 'REVIEWERS' && (
                    topReviewers.length === 0 ? (
                      <p className="small text-muted mb-0">No reviewer activity statistics yet.</p>
                    ) : (
                      <div className="d-flex flex-column gap-2">
                        {topReviewers.map((reviewer, idx) => (
                          <div
                            key={`${reviewer.userId ?? reviewer.senderEmail}-${idx}`}
                            className="d-flex justify-content-between align-items-center gap-3 p-2 border"
                            style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}
                          >
                            <div className="d-flex align-items-center gap-2 overflow-hidden">
                              <span className="badge font-monospace text-center" style={getRankBadgeStyle(idx)}>
                                #{idx + 1}
                              </span>
                              <div className="overflow-hidden">
                                <div className="fw-semibold text-dark text-truncate">{reviewer.senderName}</div>
                                <div className="small text-muted font-monospace text-truncate" style={{ fontSize: '0.72rem' }}>
                                  {reviewer.isGuest ? 'Guest' : 'Member'}
                                  {reviewer.averageRating ? ` · Avg ${reviewer.averageRating}★` : ''}
                                  {reviewer.mediaCount > 0 ? ` · ${reviewer.mediaCount} photos` : ''}
                                </div>
                              </div>
                            </div>
                            <span className="badge bg-white text-dark border font-monospace flex-shrink-0" style={{ borderRadius: 0, fontSize: '0.72rem' }}>
                              {formatNumber(reviewer.reviewCount)} reviews
                            </span>
                          </div>
                        ))}
                      </div>
                    )
                  )}
                </div>
              </div>
            )}
          </div>
        )}
      </div>
    </section>
  );
};
