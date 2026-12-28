import React from 'react';

const formatDate = (value) => {
  if (!value) return '—';
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? '—' : date.toLocaleDateString();
};

const getSubscriptionStatus = (account) => {
  if (account.role === 'CHEF') return 'Chef Access (Complimentary)';
  if (account.role !== 'MEMBER') return 'Not applicable';
  return account.isSubscriptionActive ? 'Active' : 'Expired';
};

const RoleActionButton = ({ account, onRoleChange, updatingUserId }) => {
  if (!onRoleChange || account.role === 'ADMIN') return null;
  const targetRole = account.role === 'CHEF' ? 'MEMBER' : 'CHEF';
  const isUpdating = updatingUserId === account.userId;

  return (
    <button
      type="button"
      className="btn btn-outline-dark btn-sm font-monospace"
      style={{ borderRadius: 0, fontSize: '0.75rem' }}
      disabled={isUpdating}
      onClick={() => onRoleChange(account, targetRole)}
    >
      {isUpdating
        ? 'Updating…'
        : account.role === 'CHEF'
          ? 'Set as Member'
          : 'Promote to Chef'}
    </button>
  );
};

const MemberDetails = ({ account }) => (
  <>
    <span className="badge bg-light text-dark border">{account.role || 'Unknown role'}</span>
    <dl className="row small mb-0 mt-3">
      <dt className="col-5 text-muted">Plan</dt>
      <dd className="col-7">{account.subscriptionPlan || '—'}</dd>
      <dt className="col-5 text-muted">Status</dt>
      <dd className="col-7">{getSubscriptionStatus(account)}</dd>
      <dt className="col-5 text-muted">Registered</dt>
      <dd className="col-7">{formatDate(account.createdAt)}</dd>
      <dt className="col-5 text-muted">Expires</dt>
      <dd className="col-7">{formatDate(account.subscriptionEnd)}</dd>
    </dl>
  </>
);

const EngagementBadges = ({ stats }) => {
  if (!stats) return <span className="small text-muted font-monospace">—</span>;
  const items = [];
  if (stats.contentCount > 0) items.push(`${stats.contentCount} posts`);
  if (stats.views > 0) items.push(`${stats.views} views`);
  if (stats.votes > 0) items.push(`${stats.votes} votes`);
  if (stats.reviews > 0) items.push(`${stats.reviews} rev`);
  if (items.length === 0) return <span className="small text-muted font-monospace">—</span>;
  return (
    <div className="d-flex flex-wrap gap-1 font-monospace" style={{ fontSize: '0.7rem' }}>
      {items.map((label) => (
        <span key={label} className="badge bg-light text-dark border" style={{ borderRadius: 0 }}>
          {label}
        </span>
      ))}
    </div>
  );
};

export const AdminMembersList = ({
  accounts,
  engagementByUserId = {},
  page,
  pageSize,
  totalCount,
  onPageChange,
  onRoleChange,
  updatingUserId,
}) => {
  const totalPages = Math.max(1, Math.ceil(totalCount / pageSize));

  return (
    <>
      <div className="d-none d-lg-block table-responsive border" style={{ borderColor: 'var(--dp-color-rule)' }}>
        <table className="table align-middle mb-0">
          <caption className="visually-hidden">Registered accounts and subscription status</caption>
          <thead>
            <tr>
              <th scope="col">Account</th>
              <th scope="col">Role</th>
              <th scope="col">Plan</th>
              <th scope="col">Status</th>
              <th scope="col">Engagement</th>
              <th scope="col">Registered</th>
              <th scope="col">Expires</th>
              {onRoleChange && <th scope="col" className="text-end">Actions</th>}
            </tr>
          </thead>
          <tbody>
            {accounts.map((account) => (
              <tr key={account.userId}>
                <td><strong>{account.fullName || account.username}</strong><br /><span className="small text-muted">{account.email}</span></td>
                <td>{account.role}</td><td>{account.subscriptionPlan || '—'}</td><td>{getSubscriptionStatus(account)}</td>
                <td><EngagementBadges stats={engagementByUserId[account.userId]} /></td>
                <td>{formatDate(account.createdAt)}</td><td>{formatDate(account.subscriptionEnd)}</td>
                {onRoleChange && (
                  <td className="text-end">
                    <RoleActionButton account={account} onRoleChange={onRoleChange} updatingUserId={updatingUserId} />
                  </td>
                )}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      <div className="d-grid gap-3 d-lg-none">
        {accounts.map((account) => (
          <article key={account.userId} className="p-3 border bg-white">
            <h3 className="brand-font h5 mb-1">{account.fullName || account.username}</h3>
            <p className="small text-muted text-break mb-3">{account.email}</p>
            <MemberDetails account={account} />
            {onRoleChange && account.role !== 'ADMIN' && (
              <div className="mt-3 pt-2 border-top" style={{ borderColor: 'var(--dp-color-rule)' }}>
                <RoleActionButton account={account} onRoleChange={onRoleChange} updatingUserId={updatingUserId} />
              </div>
            )}
          </article>
        ))}
      </div>
      <nav className="d-flex flex-wrap align-items-center justify-content-between gap-3 mt-4" aria-label="Member list pagination">
        <p className="small text-muted mb-0" aria-live="polite">
          Showing {Math.min((page - 1) * pageSize + 1, totalCount)}–{Math.min(page * pageSize, totalCount)} of {totalCount} accounts
        </p>
        <div className="d-flex gap-2">
          <button type="button" className="btn btn-outline-secondary" onClick={() => onPageChange(Math.max(1, page - 1))} disabled={page <= 1}>Previous</button>
          <button type="button" className="btn btn-outline-secondary" onClick={() => onPageChange(Math.min(totalPages, page + 1))} disabled={page >= totalPages}>Next</button>
        </div>
      </nav>
    </>
  );
};
