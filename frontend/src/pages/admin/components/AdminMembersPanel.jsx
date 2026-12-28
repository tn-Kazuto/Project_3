import React, { useEffect, useMemo, useState } from 'react';
import { adminUsersApi, recipeApi, contestApi, feedbackApi } from '../../../services/api';
import { AdminMembersList } from './AdminMembersList';

const PAGE_SIZE = 10;

export const AdminMembersPanel = () => {
  const [accounts, setAccounts] = useState([]);
  const [searchDraft, setSearchDraft] = useState('');
  const [search, setSearch] = useState('');
  const [role, setRole] = useState('');
  const [subscriptionStatus, setSubscriptionStatus] = useState('');
  const [activitySort, setActivitySort] = useState('default');
  const [engagementByUserId, setEngagementByUserId] = useState({});
  const [topHighlights, setTopHighlights] = useState({ creator: null, contestant: null, reviewer: null });
  const [page, setPage] = useState(1);
  const [totalCount, setTotalCount] = useState(0);
  const [loadState, setLoadState] = useState('loading');
  const [errorMessage, setErrorMessage] = useState('');
  const [retryKey, setRetryKey] = useState(0);
  const [actionStatus, setActionStatus] = useState({ type: '', text: '' });
  const [updatingUserId, setUpdatingUserId] = useState(null);
  const [showCreateChef, setShowCreateChef] = useState(false);
  const [creatingChef, setCreatingChef] = useState(false);
  const [chefForm, setChefForm] = useState({
    fullName: '',
    username: '',
    email: '',
    phone: '',
    password: '',
  });
  useEffect(() => {
    const controller = new AbortController();
    let isCurrent = true;

    const loadAccounts = async () => {
      setLoadState('loading');
      setErrorMessage('');
      try {
        const response = await adminUsersApi.getPaged({
          page,
          pageSize: PAGE_SIZE,
          search: search || undefined,
          role: role || undefined,
          subscriptionStatus: subscriptionStatus || undefined,
        }, controller.signal);
        const result = response.data?.data;
        if (!response.data?.success || !Array.isArray(result?.items)) {
          throw new Error('The account service returned an unsupported response.');
        }
        if (!isCurrent) return;
        setAccounts(result.items);
        setTotalCount(Number(result.totalCount) || 0);
        setPage(Number(result.pageIndex) || page);
        setLoadState('success');
      } catch (error) {
        if (!isCurrent || error?.code === 'ERR_CANCELED') return;
        setErrorMessage(error?.response?.status === 404
          ? 'The member list API is not available yet. The account service must provide the admin list endpoint.'
          : 'Could not load registered accounts. Check the connection and try again.');
        setLoadState('error');
      }
    };

    loadAccounts();
    return () => {
      isCurrent = false;
      controller.abort();
    };
  }, [page, role, search, subscriptionStatus, retryKey]);

  useEffect(() => {
    const controller = new AbortController();
    let active = true;

    const loadEngagement = async () => {
      try {
        const params = { limit: 50 };
        const [catalogRes, contestRes, communityRes] = await Promise.allSettled([
          typeof recipeApi?.getPopularityAnalytics === 'function' ? recipeApi.getPopularityAnalytics(params, controller.signal) : Promise.resolve(null),
          typeof contestApi?.getPopularityAnalytics === 'function' ? contestApi.getPopularityAnalytics(params, controller.signal) : Promise.resolve(null),
          typeof feedbackApi?.getPopularityAnalytics === 'function' ? feedbackApi.getPopularityAnalytics(params, controller.signal) : Promise.resolve(null),
        ]);
        if (!active) return;

        const map = {};
        const ensureEntry = (userId) => {
          if (!map[userId]) {
            map[userId] = { contentCount: 0, views: 0, shares: 0, votes: 0, reviews: 0 };
          }
          return map[userId];
        };

        const catalogData = catalogRes.status === 'fulfilled' && catalogRes.value?.data?.success
          ? catalogRes.value.data.data : null;
        const contestData = contestRes.status === 'fulfilled' && contestRes.value?.data?.success
          ? contestRes.value.data.data : null;
        const communityData = communityRes.status === 'fulfilled' && communityRes.value?.data?.success
          ? communityRes.value.data.data : null;

        (catalogData?.topCreators || []).forEach((c) => {
          if (!c.authorId) return;
          const entry = ensureEntry(c.authorId);
          entry.contentCount += (c.recipeCount || 0) + (c.tipCount || 0);
          entry.views += c.totalViews || 0;
          entry.shares += c.totalShares || 0;
        });

        (contestData?.topParticipants || []).forEach((p) => {
          if (!p.userId) return;
          const entry = ensureEntry(p.userId);
          entry.votes += p.totalVotes || 0;
        });

        (communityData?.topReviewers || []).forEach((r) => {
          if (!r.userId) return;
          const entry = ensureEntry(r.userId);
          entry.reviews += r.reviewCount || 0;
        });

        setEngagementByUserId(map);
        setTopHighlights({
          creator: catalogData?.topCreators?.[0] || null,
          contestant: contestData?.topParticipants?.[0] || null,
          reviewer: communityData?.topReviewers?.[0] || null,
        });
      } catch {
        // Best-effort engagement enrichment; keep member management functional if analytics fail.
      }
    };

    loadEngagement();
    return () => {
      active = false;
      controller.abort();
    };
  }, [retryKey]);

  const sortedAccounts = useMemo(() => {
    if (activitySort === 'default') return accounts;
    return [...accounts].sort((a, b) => {
      const statA = engagementByUserId[a.userId] || { contentCount: 0, views: 0, shares: 0, votes: 0, reviews: 0 };
      const statB = engagementByUserId[b.userId] || { contentCount: 0, views: 0, shares: 0, votes: 0, reviews: 0 };
      if (activitySort === 'most_views') return statB.views - statA.views;
      if (activitySort === 'most_content') return statB.contentCount - statA.contentCount;
      if (activitySort === 'most_votes') return statB.votes - statA.votes;
      if (activitySort === 'most_reviews') return statB.reviews - statA.reviews;
      return 0;
    });
  }, [accounts, activitySort, engagementByUserId]);

  const handleSearch = (event) => {
    event.preventDefault();
    setPage(1);
    setSearch(searchDraft.trim());
  };

  const handleRoleChange = async (account, nextRole) => {
    setActionStatus({ type: '', text: '' });
    setUpdatingUserId(account.userId);
    try {
      const res = await adminUsersApi.updateRole(account.userId, nextRole);
      if (res.data?.success) {
        setActionStatus({
          type: 'success',
          text: `${account.fullName || account.username} updated to ${nextRole}.`,
        });
        setRetryKey((value) => value + 1);
      } else {
        setActionStatus({ type: 'danger', text: res.data?.message || 'Unable to update role.' });
      }
    } catch (err) {
      setActionStatus({
        type: 'danger',
        text: err?.response?.data?.message || 'Failed to update account role.',
      });
    } finally {
      setUpdatingUserId(null);
    }
  };

  const handleCreateChef = async (event) => {
    event.preventDefault();
    setActionStatus({ type: '', text: '' });
    if (!chefForm.fullName.trim() || !chefForm.username.trim() || !chefForm.email.trim() || chefForm.password.length < 6) {
      setActionStatus({ type: 'danger', text: 'Enter full name, username, valid email, and a password of at least 6 characters.' });
      return;
    }

    setCreatingChef(true);
    try {
      const res = await adminUsersApi.createChef({
        fullName: chefForm.fullName.trim(),
        username: chefForm.username.trim(),
        email: chefForm.email.trim(),
        phone: chefForm.phone.trim() || null,
        password: chefForm.password,
      });
      if (res.data?.success) {
        setActionStatus({
          type: 'success',
          text: `Chef account created for ${res.data.data?.fullName || chefForm.fullName}.`,
        });
        setChefForm({ fullName: '', username: '', email: '', phone: '', password: '' });
        setShowCreateChef(false);
        setPage(1);
        setRetryKey((value) => value + 1);
      } else {
        setActionStatus({ type: 'danger', text: res.data?.message || 'Unable to provision chef account.' });
      }
    } catch (err) {
      setActionStatus({
        type: 'danger',
        text: err?.response?.data?.message || 'Failed to provision chef account.',
      });
    } finally {
      setCreatingChef(false);
    }
  };

  return (
    <section className="admin-members-panel" aria-labelledby="admin-members-title">
      <header className="d-flex flex-wrap justify-content-between align-items-center gap-3 mb-4">
        <div>
          <h2 id="admin-members-title" className="brand-font h3 mb-1">Registered Accounts</h2>
          <p className="small text-muted mb-0">
            Manage members, promote contributing Chefs, or provision complimentary Chef accounts.
          </p>
        </div>
        <button
          type="button"
          className="btn btn-dark font-monospace btn-sm"
          style={{ borderRadius: 0 }}
          onClick={() => setShowCreateChef((prev) => !prev)}
        >
          {showCreateChef ? 'Close Chef Form' : '+ Provision Chef Account'}
        </button>
      </header>

      {actionStatus.text && (
        <div className={`alert alert-${actionStatus.type || 'info'} small py-2 mb-3`} role="alert" style={{ borderRadius: 0 }}>
          {actionStatus.text}
        </div>
      )}

      {showCreateChef && (
        <form
          onSubmit={handleCreateChef}
          className="p-4 mb-4 border"
          style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}
        >
          <h3 className="brand-font h5 mb-3">Provision Contributing Chef Account</h3>
          <div className="row g-3">
            <div className="col-md-4">
              <label className="form-label small fw-semibold" htmlFor="chef-fullname">Full Name *</label>
              <input
                id="chef-fullname"
                type="text"
                className="form-control"
                value={chefForm.fullName}
                onChange={(e) => setChefForm((prev) => ({ ...prev, fullName: e.target.value }))}
                required
              />
            </div>
            <div className="col-md-4">
              <label className="form-label small fw-semibold" htmlFor="chef-username">Username *</label>
              <input
                id="chef-username"
                type="text"
                className="form-control"
                value={chefForm.username}
                onChange={(e) => setChefForm((prev) => ({ ...prev, username: e.target.value }))}
                required
              />
            </div>
            <div className="col-md-4">
              <label className="form-label small fw-semibold" htmlFor="chef-email">Email *</label>
              <input
                id="chef-email"
                type="email"
                className="form-control"
                value={chefForm.email}
                onChange={(e) => setChefForm((prev) => ({ ...prev, email: e.target.value }))}
                required
              />
            </div>
            <div className="col-md-4">
              <label className="form-label small fw-semibold" htmlFor="chef-phone">Phone</label>
              <input
                id="chef-phone"
                type="tel"
                className="form-control"
                value={chefForm.phone}
                onChange={(e) => setChefForm((prev) => ({ ...prev, phone: e.target.value }))}
              />
            </div>
            <div className="col-md-4">
              <label className="form-label small fw-semibold" htmlFor="chef-password">Temporary Password *</label>
              <input
                id="chef-password"
                type="password"
                className="form-control"
                value={chefForm.password}
                onChange={(e) => setChefForm((prev) => ({ ...prev, password: e.target.value }))}
                minLength={6}
                required
              />
            </div>
            <div className="col-md-4 d-flex align-items-end">
              <button type="submit" className="btn btn-primary w-100" disabled={creatingChef}>
                {creatingChef ? 'Creating Chef…' : 'Create Chef Account'}
              </button>
            </div>
          </div>
        </form>
      )}

      {(topHighlights.creator || topHighlights.contestant || topHighlights.reviewer) && (
        <div className="row g-3 mb-4">
          {topHighlights.creator && (
            <div className="col-md-4">
              <div className="p-3 border h-100" style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}>
                <div className="small font-monospace text-uppercase text-muted" style={{ fontSize: '0.7rem' }}>
                  Top Creator (Most Viewed)
                </div>
                <div className="fw-bold text-dark mt-1">{topHighlights.creator.authorName}</div>
                <div className="small font-monospace text-muted" style={{ fontSize: '0.72rem' }}>
                  {topHighlights.creator.totalViews || 0} views &middot; {topHighlights.creator.recipeCount || 0} recipes &middot; {topHighlights.creator.tipCount || 0} tips
                </div>
              </div>
            </div>
          )}
          {topHighlights.contestant && (
            <div className="col-md-4">
              <div className="p-3 border h-100" style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}>
                <div className="small font-monospace text-uppercase text-muted" style={{ fontSize: '0.7rem' }}>
                  Most Voted Contestant
                </div>
                <div className="fw-bold text-dark mt-1">{topHighlights.contestant.submitterName}</div>
                <div className="small font-monospace text-muted" style={{ fontSize: '0.72rem' }}>
                  {topHighlights.contestant.totalVotes || 0} votes &middot; {topHighlights.contestant.entryCount || 0} entries
                </div>
              </div>
            </div>
          )}
          {topHighlights.reviewer && (
            <div className="col-md-4">
              <div className="p-3 border h-100" style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}>
                <div className="small font-monospace text-uppercase text-muted" style={{ fontSize: '0.7rem' }}>
                  Most Active Reviewer
                </div>
                <div className="fw-bold text-dark mt-1">{topHighlights.reviewer.senderName}</div>
                <div className="small font-monospace text-muted" style={{ fontSize: '0.72rem' }}>
                  {topHighlights.reviewer.reviewCount || 0} reviews
                  {topHighlights.reviewer.averageRating ? ` · Avg ${topHighlights.reviewer.averageRating}★` : ''}
                </div>
              </div>
            </div>
          )}
        </div>
      )}

      <form className="row g-3 align-items-end mb-4" onSubmit={handleSearch}>
        <div className="col-12 col-lg-4">
          <label className="form-label small fw-semibold" htmlFor="member-search">Search accounts</label>
          <input
            id="member-search"
            type="search"
            className="form-control"
            value={searchDraft}
            onChange={(event) => setSearchDraft(event.target.value)}
            placeholder="Name or email"
          />
        </div>
        <div className="col-6 col-lg-2">
          <label className="form-label small fw-semibold" htmlFor="member-role-filter">Role</label>
          <select id="member-role-filter" className="form-select" value={role} onChange={(event) => { setRole(event.target.value); setPage(1); }}>
            <option value="">All roles</option>
            <option value="MEMBER">Member</option>
            <option value="CHEF">Chef</option>
            <option value="ADMIN">Admin</option>
          </select>
        </div>
        <div className="col-6 col-lg-2">
          <label className="form-label small fw-semibold" htmlFor="member-status-filter">Subscription</label>
          <select id="member-status-filter" className="form-select" value={subscriptionStatus} onChange={(event) => { setSubscriptionStatus(event.target.value); setPage(1); }}>
            <option value="">All statuses</option>
            <option value="ACTIVE">Active</option>
            <option value="EXPIRED">Expired</option>
          </select>
        </div>
        <div className="col-6 col-lg-2">
          <label className="form-label small fw-semibold" htmlFor="member-activity-sort">Stats Sort</label>
          <select id="member-activity-sort" className="form-select" value={activitySort} onChange={(event) => setActivitySort(event.target.value)}>
            <option value="default">Default Order</option>
            <option value="most_views">Most Views</option>
            <option value="most_content">Most Content</option>
            <option value="most_votes">Most Contest Votes</option>
            <option value="most_reviews">Most Reviews</option>
          </select>
        </div>
        <div className="col-6 col-lg-2">
          <button type="submit" className="btn btn-primary w-100">Search</button>
        </div>
      </form>

      {loadState === 'loading' && <div className="py-5 text-center" role="status">Loading registered accounts…</div>}
      {loadState === 'error' && (
        <div className="alert alert-warning d-flex flex-column flex-sm-row align-items-sm-center justify-content-between gap-3" role="alert">
          <span>{errorMessage}</span>
          <button type="button" className="btn btn-outline-secondary" onClick={() => setRetryKey((value) => value + 1)}>Try again</button>
        </div>
      )}
      {loadState === 'success' && accounts.length === 0 && (
        <div className="p-4 border text-center" style={{ borderColor: 'var(--dp-color-rule)' }}>
          <h3 className="brand-font h4">No accounts match these filters</h3>
          <p className="small text-muted mb-0">Clear a filter or search for another name or email.</p>
        </div>
      )}
      {loadState === 'success' && accounts.length > 0 && (
        <AdminMembersList
          accounts={sortedAccounts}
          engagementByUserId={engagementByUserId}
          page={page}
          pageSize={PAGE_SIZE}
          totalCount={totalCount}
          onPageChange={setPage}
          onRoleChange={handleRoleChange}
          updatingUserId={updatingUserId}
        />
      )}
    </section>
  );
};
