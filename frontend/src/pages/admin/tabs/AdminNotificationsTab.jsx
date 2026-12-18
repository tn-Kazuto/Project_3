import React, { useEffect, useState } from 'react';
import { notificationApi } from '../../../services/api';
import { getSafeInternalPath } from '../../../utils/safeUrl';
import { AdminRecurringSchedulesSection } from './AdminRecurringSchedulesSection';

const NOTIFICATION_CATEGORIES = [
  { label: 'General Announcement', value: 'GENERAL', defaultTarget: '/announcements' },
  { label: 'New Recipe & Menu', value: 'RECIPE', defaultTarget: '/recipes' },
  { label: 'Contest & Awards', value: 'CONTEST', defaultTarget: '/contests' },
  { label: 'Cooking Tips', value: 'TIP', defaultTarget: '/tips' },
  { label: 'VIP Privilege & Billing', value: 'VIP', defaultTarget: '/profile' },
];

const TARGET_PRESETS = [
  { label: 'Announcements (/announcements)', value: '/announcements' },
  { label: 'Recipes (/recipes)', value: '/recipes' },
  { label: 'Contests (/contests)', value: '/contests' },
  { label: 'Cooking Tips (/tips)', value: '/tips' },
  { label: 'Member Profile (/profile)', value: '/profile' },
  { label: 'Custom Path', value: '__custom__' },
];

export const AdminNotificationsTab = () => {
  const [pushStatus, setPushStatus] = useState(null);
  const [loadingStatus, setLoadingStatus] = useState(true);
  const [statusError, setStatusError] = useState('');

  const [title, setTitle] = useState('');
  const [message, setMessage] = useState('');
  const [category, setCategory] = useState('GENERAL');
  const [audience, setAudience] = useState('ALL');
  const [targetPreset, setTargetPreset] = useState('/announcements');
  const [customTargetUrl, setCustomTargetUrl] = useState('/');
  const [sendEmail, setSendEmail] = useState(true);
  const [sending, setSending] = useState(false);
  const [feedback, setFeedback] = useState({ type: '', text: '' });

  const loadPushStatus = async () => {
    setLoadingStatus(true);
    setStatusError('');
    try {
      const res = await notificationApi.getAdminPushStatus();
      if (res.data?.success && res.data.data) {
        setPushStatus(res.data.data);
      } else {
        setStatusError(res.data?.message || 'Unable to load Firebase push status.');
      }
    } catch (err) {
      setStatusError(err?.response?.data?.message || err?.message || 'Unable to load Firebase push status.');
    } finally {
      setLoadingStatus(false);
    }
  };

  useEffect(() => {
    loadPushStatus();
  }, []);

  const resolvedTargetUrl =
    targetPreset === '__custom__' ? customTargetUrl.trim() : targetPreset;

  const handleSubmit = async (e) => {
    e.preventDefault();
    const trimmedTitle = title.trim();
    const trimmedMessage = message.trim();

    if (!trimmedTitle || !trimmedMessage) {
      setFeedback({ type: 'danger', text: 'Please enter both a title and a message.' });
      return;
    }

    const safeTargetUrl = getSafeInternalPath(resolvedTargetUrl);
    if (!safeTargetUrl) {
      setFeedback({ type: 'danger', text: 'Please use an app-local path beginning with /.' });
      return;
    }

    setSending(true);
    setFeedback({ type: '', text: '' });
    try {
      const res = await notificationApi.broadcastAdminNotification({
        title: trimmedTitle,
        message: trimmedMessage,
        category,
        audience,
        targetUrl: safeTargetUrl || '/announcements',
        sendEmail,
      });

      if (res.data?.success && res.data.data) {
        const { recipientCount, firebasePushEnabled, emailEnabled, emailsSentCount } = res.data.data;
        const emailNote = sendEmail
          ? emailEnabled
            ? ` + ${emailsSentCount} email(s) sent`
            : ' (SMTP email not configured)'
          : '';
        setFeedback({
          type: 'success',
          text: `Sent to ${recipientCount} recipient(s) in Notifications & Web${
            firebasePushEnabled ? ' + Firebase Push dispatched' : ' (Firebase server credentials not configured)'
          }${emailNote}.`,
        });
        setTitle('');
        setMessage('');
        await loadPushStatus();
      } else {
        setFeedback({
          type: 'danger',
          text: res.data?.message || 'Failed to broadcast notification.',
        });
      }
    } catch (err) {
      setFeedback({
        type: 'danger',
        text: err?.response?.data?.message || err?.message || 'Failed to broadcast notification.',
      });
    } finally {
      setSending(false);
    }
  };

  return (
    <div className="row g-4">
      {/* Firebase Connection & Audience Status */}
      <div className="col-12 col-lg-5">
        <div className="card shadow-sm border-0 h-100" style={{ backgroundColor: '#ffffff', borderRadius: 0 }}>
          <div
            className="card-header bg-white py-3 px-4 border-bottom d-flex justify-content-between align-items-center"
            style={{ borderColor: 'var(--dp-color-rule)' }}
          >
            <h2 className="brand-font h4 mb-0 text-dark">Firebase &amp; Automation</h2>
            <button
              type="button"
              className="btn btn-outline-secondary btn-sm"
              style={{ borderRadius: 0 }}
              onClick={loadPushStatus}
              disabled={loadingStatus}
            >
              {loadingStatus ? 'Checking...' : 'Refresh'}
            </button>
          </div>
          <div className="card-body p-4">
            {statusError && (
              <div className="alert alert-warning mb-3" style={{ borderRadius: 0 }} role="alert">
                {statusError}
              </div>
            )}

            {loadingStatus && !pushStatus ? (
              <p className="text-muted mb-0">Loading Firebase push status...</p>
            ) : pushStatus ? (
              <div className="d-flex flex-column gap-3">
                <div className="d-flex justify-content-between align-items-center border-bottom pb-2">
                  <span className="small text-uppercase font-monospace text-muted">Firebase Server</span>
                  <span
                    className={`badge ${pushStatus.firebaseEnabled ? 'bg-success' : 'bg-secondary'}`}
                    style={{ borderRadius: 0 }}
                  >
                    {pushStatus.firebaseEnabled ? 'Connected' : 'Not Configured'}
                  </span>
                </div>
                <div className="d-flex justify-content-between align-items-center border-bottom pb-2">
                  <span className="small text-uppercase font-monospace text-muted">Browser Web Push</span>
                  <span
                    className={`badge ${pushStatus.webPushConfigured ? 'bg-success' : 'bg-secondary'}`}
                    style={{ borderRadius: 0 }}
                  >
                    {pushStatus.webPushConfigured ? 'Active' : 'Inactive'}
                  </span>
                </div>
                <div className="d-flex justify-content-between align-items-center border-bottom pb-2">
                  <span className="small text-uppercase font-monospace text-muted">Email (SMTP)</span>
                  <span
                    className={`badge ${pushStatus.emailConfigured ? 'bg-success' : 'bg-secondary'}`}
                    style={{ borderRadius: 0 }}
                  >
                    {pushStatus.emailConfigured ? 'Connected' : 'Not Configured'}
                  </span>
                </div>
                <div className="d-flex justify-content-between align-items-center border-bottom pb-2">
                  <span className="small text-uppercase font-monospace text-muted">Active Recipients</span>
                  <strong>{pushStatus.activeRecipientCount}</strong>
                </div>
                <div className="d-flex justify-content-between align-items-center border-bottom pb-2">
                  <span className="small text-uppercase font-monospace text-muted">Registered Devices</span>
                  <strong>
                    {pushStatus.registeredDeviceCount} (Web: {pushStatus.webDeviceCount} / Android: {pushStatus.androidDeviceCount})
                  </strong>
                </div>
              </div>
            ) : null}

            <div
              className="mt-4 p-3 border"
              style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}
            >
              <div className="small fw-semibold text-uppercase font-monospace mb-2">
                Automated Triggers Active
              </div>
              <ul className="small text-muted mb-0 ps-3">
                <li>New Recipe &amp; Cooking Tip published</li>
                <li>VIP Membership activated, 3-day expiry reminder &amp; expired</li>
                <li>Contest winner announced, vote milestones &amp; feedback alerts</li>
              </ul>
            </div>
          </div>
        </div>
      </div>

      {/* Compose & Send Notification */}
      <div className="col-12 col-lg-7">
        <div className="card shadow-sm border-0 h-100" style={{ backgroundColor: '#ffffff', borderRadius: 0 }}>
          <div
            className="card-header bg-white py-3 px-4 border-bottom"
            style={{ borderColor: 'var(--dp-color-rule)' }}
          >
            <h2 className="brand-font h4 mb-0 text-dark">Send Notification &amp; Web Push</h2>
            <p className="small text-muted mb-0 mt-1">
              Delivers simultaneously to the Notifications drawer, live web toast, Firebase Push, and optional Email.
            </p>
          </div>
          <div className="card-body p-4">
            {feedback.text && (
              <div
                className={`alert alert-${feedback.type === 'success' ? 'success' : 'danger'} mb-3`}
                style={{ borderRadius: 0 }}
                role="status"
                aria-live="polite"
              >
                {feedback.text}
              </div>
            )}

            <form onSubmit={handleSubmit} className="d-flex flex-column gap-3">
              <div>
                <label htmlFor="admin-notif-category" className="form-label small fw-semibold text-uppercase font-monospace">
                  Information Type
                </label>
                <select
                  id="admin-notif-category"
                  className="form-select"
                  style={{ borderRadius: 0 }}
                  value={category}
                  onChange={(e) => {
                    const nextCategory = e.target.value;
                    setCategory(nextCategory);
                    const matched = NOTIFICATION_CATEGORIES.find((item) => item.value === nextCategory);
                    if (matched && targetPreset !== '__custom__') {
                      setTargetPreset(matched.defaultTarget);
                    }
                  }}
                >
                  {NOTIFICATION_CATEGORIES.map((item) => (
                    <option key={item.value} value={item.value}>
                      {item.label}
                    </option>
                  ))}
                </select>
              </div>

              <div>
                <label htmlFor="admin-notif-title" className="form-label small fw-semibold text-uppercase font-monospace">
                  Notification Title
                </label>
                <input
                  id="admin-notif-title"
                  type="text"
                  className="form-control"
                  style={{ borderRadius: 0 }}
                  maxLength={150}
                  placeholder="e.g. Weekend Pastry Masterclass Live!"
                  value={title}
                  onChange={(e) => setTitle(e.target.value)}
                  required
                />
              </div>

              <div>
                <label htmlFor="admin-notif-message" className="form-label small fw-semibold text-uppercase font-monospace">
                  Message
                </label>
                <textarea
                  id="admin-notif-message"
                  className="form-control"
                  style={{ borderRadius: 0 }}
                  rows={4}
                  maxLength={1000}
                  placeholder="Write the message users will see in their browser push and Notifications drawer..."
                  value={message}
                  onChange={(e) => setMessage(e.target.value)}
                  required
                />
              </div>

              <div className="row g-3">
                <div className="col-12 col-md-6">
                  <label htmlFor="admin-notif-audience" className="form-label small fw-semibold text-uppercase font-monospace">
                    Target Audience
                  </label>
                  <select
                    id="admin-notif-audience"
                    className="form-select"
                    style={{ borderRadius: 0 }}
                    value={audience}
                    onChange={(e) => setAudience(e.target.value)}
                  >
                    <option value="ALL">All Users &amp; Registered Devices</option>
                    <option value="VIP">VIP Members Only</option>
                    <option value="FREE">Free / Non-VIP Users</option>
                  </select>
                </div>

                <div className="col-12 col-md-6">
                  <label htmlFor="admin-notif-target" className="form-label small fw-semibold text-uppercase font-monospace">
                    Destination Page
                  </label>
                  <select
                    id="admin-notif-target"
                    className="form-select"
                    style={{ borderRadius: 0 }}
                    value={targetPreset}
                    onChange={(e) => setTargetPreset(e.target.value)}
                  >
                    {TARGET_PRESETS.map((preset) => (
                      <option key={preset.value} value={preset.value}>
                        {preset.label}
                      </option>
                    ))}
                  </select>
                </div>
              </div>

              {targetPreset === '__custom__' && (
                <div>
                  <label htmlFor="admin-notif-custom-url" className="form-label small fw-semibold text-uppercase font-monospace">
                    Custom Destination Path
                  </label>
                  <input
                    id="admin-notif-custom-url"
                    type="text"
                    className="form-control"
                    style={{ borderRadius: 0 }}
                    placeholder="/recipes/12"
                    value={customTargetUrl}
                    onChange={(e) => setCustomTargetUrl(e.target.value)}
                  />
                </div>
              )}

              <div className="form-check">
                <input
                  id="admin-notif-send-email"
                  type="checkbox"
                  className="form-check-input"
                  checked={sendEmail}
                  onChange={(e) => setSendEmail(e.target.checked)}
                />
                <label htmlFor="admin-notif-send-email" className="form-check-label small">
                  Also send a separate email notification to recipients (requires SMTP)
                </label>
              </div>

              <div className="pt-2">
                <button
                  type="submit"
                  className="btn btn-primary px-4 fw-semibold"
                  style={{
                    backgroundColor: 'var(--dp-color-field)',
                    color: 'var(--dp-color-on-field)',
                    borderRadius: 0,
                    letterSpacing: '0.1em',
                  }}
                  disabled={sending}
                >
                  {sending ? 'Sending...' : 'Send Notification & Push'}
                </button>
              </div>
            </form>
          </div>
        </div>
      </div>

      <AdminRecurringSchedulesSection onDispatched={loadPushStatus} />
    </div>
  );
};
