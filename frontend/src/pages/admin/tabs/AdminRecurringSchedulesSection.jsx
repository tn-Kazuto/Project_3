import React, { useEffect, useState } from 'react';
import { notificationApi } from '../../../services/api';
import { getSafeInternalPath } from '../../../utils/safeUrl';

const SCHEDULE_TARGET_PRESETS = [
  { label: 'Announcements (/announcements)', value: '/announcements' },
  { label: 'Recipes (/recipes)', value: '/recipes' },
  { label: 'Contests (/contests)', value: '/contests' },
  { label: 'Cooking Tips (/tips)', value: '/tips' },
  { label: 'Member Profile (/profile)', value: '/profile' },
  { label: 'Custom Path', value: '__custom__' },
];

const formatUtcDateTime = (value) => {
  if (!value) return '';
  const raw = String(value).trim();
  const normalized = /(Z|[+-]\d{2}:\d{2})$/i.test(raw) ? raw : `${raw}Z`;
  const parsed = new Date(normalized);
  return Number.isNaN(parsed.getTime()) ? raw : parsed.toLocaleString();
};

const formatScheduleTiming = (schedule) => {
  const hh = String(schedule.hourLocal ?? 0).padStart(2, '0');
  const mm = String(schedule.minuteLocal ?? 0).padStart(2, '0');
  if (schedule.frequency === 'MONTHLY') {
    return `Monthly on day ${schedule.dayOfMonth ?? 1} at ${hh}:${mm}`;
  }
  return `Daily at ${hh}:${mm}`;
};

export const AdminRecurringSchedulesSection = ({ onDispatched }) => {
  const [schedules, setSchedules] = useState([]);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState('');

  const [title, setTitle] = useState('');
  const [message, setMessage] = useState('');
  const [frequency, setFrequency] = useState('DAILY');
  const [dayOfMonth, setDayOfMonth] = useState(1);
  const [timeOfDay, setTimeOfDay] = useState('09:00');
  const [audience, setAudience] = useState('ALL');
  const [targetPreset, setTargetPreset] = useState('/announcements');
  const [customTargetUrl, setCustomTargetUrl] = useState('/');
  const [sendEmail, setSendEmail] = useState(false);

  const [saving, setSaving] = useState(false);
  const [busyId, setBusyId] = useState(null);
  const [feedback, setFeedback] = useState({ type: '', text: '' });

  const loadSchedules = async () => {
    setLoading(true);
    setLoadError('');
    try {
      const res = await notificationApi.getAdminSchedules();
      if (res.data?.success && Array.isArray(res.data.data)) {
        setSchedules(res.data.data);
      } else {
        setLoadError(res.data?.message || 'Unable to load recurring schedules.');
      }
    } catch (err) {
      setLoadError(err?.response?.data?.message || err?.message || 'Unable to load recurring schedules.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadSchedules();
  }, []);

  const resolvedTargetUrl =
    targetPreset === '__custom__' ? customTargetUrl.trim() : targetPreset;

  const handleCreateSchedule = async (e) => {
    e.preventDefault();
    const trimmedTitle = title.trim();
    const trimmedMessage = message.trim();

    if (!trimmedTitle || !trimmedMessage) {
      setFeedback({ type: 'danger', text: 'Please enter both a schedule title and message.' });
      return;
    }

    const safeTargetUrl = getSafeInternalPath(resolvedTargetUrl);
    if (!safeTargetUrl) {
      setFeedback({ type: 'danger', text: 'Please use an app-local path beginning with /.' });
      return;
    }

    const [hourRaw, minuteRaw] = timeOfDay.split(':');
    const hourLocal = Number.parseInt(hourRaw, 10);
    const minuteLocal = Number.parseInt(minuteRaw, 10);
    if (Number.isNaN(hourLocal) || Number.isNaN(minuteLocal)) {
      setFeedback({ type: 'danger', text: 'Please choose a valid time of day.' });
      return;
    }

    setSaving(true);
    setFeedback({ type: '', text: '' });
    try {
      const res = await notificationApi.createAdminSchedule({
        title: trimmedTitle,
        message: trimmedMessage,
        frequency,
        dayOfMonth: frequency === 'MONTHLY' ? Number(dayOfMonth) : null,
        hourLocal,
        minuteLocal,
        timeZoneOffsetMinutes: -new Date().getTimezoneOffset(),
        audience,
        targetUrl: safeTargetUrl || '/announcements',
        sendEmail,
      });

      if (res.data?.success && res.data.data) {
        setSchedules((prev) => [res.data.data, ...prev]);
        setTitle('');
        setMessage('');
        setFeedback({ type: 'success', text: 'Recurring schedule created and activated.' });
      } else {
        setFeedback({ type: 'danger', text: res.data?.message || 'Failed to create recurring schedule.' });
      }
    } catch (err) {
      setFeedback({
        type: 'danger',
        text: err?.response?.data?.message || err?.message || 'Failed to create recurring schedule.',
      });
    } finally {
      setSaving(false);
    }
  };

  const handleToggle = async (scheduleId) => {
    setBusyId(scheduleId);
    setFeedback({ type: '', text: '' });
    try {
      const res = await notificationApi.toggleAdminSchedule(scheduleId);
      if (res.data?.success && res.data.data) {
        setSchedules((prev) =>
          prev.map((item) => (item.scheduleId === scheduleId ? res.data.data : item))
        );
      } else {
        setFeedback({ type: 'danger', text: res.data?.message || 'Failed to update schedule.' });
      }
    } catch (err) {
      setFeedback({ type: 'danger', text: err?.response?.data?.message || err?.message || 'Failed to update schedule.' });
    } finally {
      setBusyId(null);
    }
  };

  const handleRunNow = async (scheduleId) => {
    setBusyId(scheduleId);
    setFeedback({ type: '', text: '' });
    try {
      const res = await notificationApi.runAdminScheduleNow(scheduleId);
      if (res.data?.success && res.data.data) {
        setFeedback({
          type: 'success',
          text: `Triggered schedule immediately for ${res.data.data.recipientCount} recipient(s)${
            res.data.data.firebasePushEnabled ? ' + Firebase Push' : ''
          }.`,
        });
        await loadSchedules();
        if (onDispatched) {
          await onDispatched();
        }
      } else {
        setFeedback({ type: 'danger', text: res.data?.message || 'Failed to run schedule.' });
      }
    } catch (err) {
      setFeedback({ type: 'danger', text: err?.response?.data?.message || err?.message || 'Failed to run schedule.' });
    } finally {
      setBusyId(null);
    }
  };

  const handleDelete = async (scheduleId) => {
    setBusyId(scheduleId);
    setFeedback({ type: '', text: '' });
    try {
      const res = await notificationApi.deleteAdminSchedule(scheduleId);
      if (res.data?.success) {
        setSchedules((prev) => prev.filter((item) => item.scheduleId !== scheduleId));
        setFeedback({ type: 'success', text: 'Recurring schedule deleted.' });
      } else {
        setFeedback({ type: 'danger', text: res.data?.message || 'Failed to delete schedule.' });
      }
    } catch (err) {
      setFeedback({ type: 'danger', text: err?.response?.data?.message || err?.message || 'Failed to delete schedule.' });
    } finally {
      setBusyId(null);
    }
  };

  return (
    <div className="col-12">
      <div className="card shadow-sm border-0" style={{ backgroundColor: '#ffffff', borderRadius: 0 }}>
        <div
          className="card-header bg-white py-3 px-4 border-bottom d-flex justify-content-between align-items-center flex-wrap gap-2"
          style={{ borderColor: 'var(--dp-color-rule)' }}
        >
          <div>
            <h2 className="brand-font h4 mb-0 text-dark">Recurring Firebase &amp; In-App Schedules</h2>
            <p className="small text-muted mb-0 mt-1">
              Automatically push daily or monthly reminders via Firebase FCM, SignalR, and the Notifications drawer.
            </p>
          </div>
          <button
            type="button"
            className="btn btn-outline-secondary btn-sm"
            style={{ borderRadius: 0 }}
            onClick={loadSchedules}
            disabled={loading}
          >
            {loading ? 'Loading...' : 'Refresh Schedules'}
          </button>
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

          <div className="row g-4">
            <div className="col-12 col-lg-5">
              <form onSubmit={handleCreateSchedule} className="d-flex flex-column gap-3">
                <div>
                  <label htmlFor="schedule-title" className="form-label small fw-semibold text-uppercase font-monospace">
                    Schedule Title
                  </label>
                  <input
                    id="schedule-title"
                    type="text"
                    className="form-control"
                    style={{ borderRadius: 0 }}
                    maxLength={150}
                    placeholder="e.g. Monthly Chef Contest Reminder"
                    value={title}
                    onChange={(e) => setTitle(e.target.value)}
                    required
                  />
                </div>

                <div>
                  <label htmlFor="schedule-message" className="form-label small fw-semibold text-uppercase font-monospace">
                    Schedule Message
                  </label>
                  <textarea
                    id="schedule-message"
                    className="form-control"
                    style={{ borderRadius: 0 }}
                    rows={3}
                    maxLength={1000}
                    placeholder="Message delivered automatically on each run..."
                    value={message}
                    onChange={(e) => setMessage(e.target.value)}
                    required
                  />
                </div>

                <div className="row g-3">
                  <div className="col-12 col-sm-6">
                    <label htmlFor="schedule-frequency" className="form-label small fw-semibold text-uppercase font-monospace">
                      Repeat Frequency
                    </label>
                    <select
                      id="schedule-frequency"
                      className="form-select"
                      style={{ borderRadius: 0 }}
                      value={frequency}
                      onChange={(e) => setFrequency(e.target.value)}
                    >
                      <option value="DAILY">Daily</option>
                      <option value="MONTHLY">Monthly</option>
                    </select>
                  </div>

                  <div className="col-12 col-sm-6">
                    <label htmlFor="schedule-time" className="form-label small fw-semibold text-uppercase font-monospace">
                      Time of Day
                    </label>
                    <input
                      id="schedule-time"
                      type="time"
                      className="form-control"
                      style={{ borderRadius: 0 }}
                      value={timeOfDay}
                      onChange={(e) => setTimeOfDay(e.target.value)}
                      required
                    />
                  </div>
                </div>

                {frequency === 'MONTHLY' && (
                  <div>
                    <label htmlFor="schedule-day" className="form-label small fw-semibold text-uppercase font-monospace">
                      Day of Month (1 - 31)
                    </label>
                    <input
                      id="schedule-day"
                      type="number"
                      min={1}
                      max={31}
                      className="form-control"
                      style={{ borderRadius: 0 }}
                      value={dayOfMonth}
                      onChange={(e) => setDayOfMonth(Number(e.target.value))}
                      required
                    />
                  </div>
                )}

                <div className="row g-3">
                  <div className="col-12 col-sm-6">
                    <label htmlFor="schedule-audience" className="form-label small fw-semibold text-uppercase font-monospace">
                      Audience
                    </label>
                    <select
                      id="schedule-audience"
                      className="form-select"
                      style={{ borderRadius: 0 }}
                      value={audience}
                      onChange={(e) => setAudience(e.target.value)}
                    >
                      <option value="ALL">All Users &amp; Devices</option>
                      <option value="VIP">VIP Members Only</option>
                      <option value="FREE">Free / Non-VIP Users</option>
                    </select>
                  </div>

                  <div className="col-12 col-sm-6">
                    <label htmlFor="schedule-target" className="form-label small fw-semibold text-uppercase font-monospace">
                      Destination Page
                    </label>
                    <select
                      id="schedule-target"
                      className="form-select"
                      style={{ borderRadius: 0 }}
                      value={targetPreset}
                      onChange={(e) => setTargetPreset(e.target.value)}
                    >
                      {SCHEDULE_TARGET_PRESETS.map((preset) => (
                        <option key={preset.value} value={preset.value}>
                          {preset.label}
                        </option>
                      ))}
                    </select>
                  </div>
                </div>

                {targetPreset === '__custom__' && (
                  <div>
                    <label htmlFor="schedule-custom-url" className="form-label small fw-semibold text-uppercase font-monospace">
                      Custom Path
                    </label>
                    <input
                      id="schedule-custom-url"
                      type="text"
                      className="form-control"
                      style={{ borderRadius: 0 }}
                      placeholder="/contests"
                      value={customTargetUrl}
                      onChange={(e) => setCustomTargetUrl(e.target.value)}
                    />
                  </div>
                )}

                <div className="form-check">
                  <input
                    id="schedule-send-email"
                    type="checkbox"
                    className="form-check-input"
                    checked={sendEmail}
                    onChange={(e) => setSendEmail(e.target.checked)}
                  />
                  <label htmlFor="schedule-send-email" className="form-check-label small">
                    Also send email on each scheduled run (requires SMTP)
                  </label>
                </div>

                <div>
                  <button
                    type="submit"
                    className="btn btn-primary px-4 fw-semibold"
                    style={{
                      backgroundColor: 'var(--dp-color-field)',
                      color: 'var(--dp-color-on-field)',
                      borderRadius: 0,
                      letterSpacing: '0.08em',
                    }}
                    disabled={saving}
                  >
                    {saving ? 'Saving...' : 'Create Recurring Schedule'}
                  </button>
                </div>
              </form>
            </div>

            <div className="col-12 col-lg-7">
              {loadError ? (
                <div className="alert alert-warning mb-0" style={{ borderRadius: 0 }} role="alert">
                  {loadError}
                </div>
              ) : loading ? (
                <p className="text-muted mb-0">Loading recurring schedules...</p>
              ) : schedules.length === 0 ? (
                <div
                  className="p-4 border text-muted small"
                  style={{ backgroundColor: 'var(--dp-color-ground-2)', borderColor: 'var(--dp-color-rule)' }}
                >
                  No recurring schedules configured yet. Create a daily or monthly schedule on the left to automate Firebase pushes.
                </div>
              ) : (
                <div className="d-flex flex-column gap-3">
                  {schedules.map((item) => (
                    <div
                      key={item.scheduleId}
                      className="p-3 border"
                      style={{ borderColor: 'var(--dp-color-rule)' }}
                    >
                      <div className="d-flex justify-content-between align-items-start gap-2 flex-wrap">
                        <div>
                          <div className="d-flex align-items-center gap-2 flex-wrap">
                            <strong className="text-dark">{item.title}</strong>
                            <span
                              className={`badge ${item.isEnabled ? 'bg-success' : 'bg-secondary'}`}
                              style={{ borderRadius: 0 }}
                            >
                              {item.isEnabled ? 'Active' : 'Paused'}
                            </span>
                            <span className="badge bg-light text-dark border" style={{ borderRadius: 0 }}>
                              {item.audience}
                            </span>
                          </div>
                          <p className="small text-muted mb-1 mt-1">{item.message}</p>
                          <div className="small font-monospace text-muted">
                            {formatScheduleTiming(item)} &middot; {item.targetUrl}
                            {item.lastTriggeredUtc
                              ? ` · Last run: ${formatUtcDateTime(item.lastTriggeredUtc)}`
                              : ' · Not run yet'}
                          </div>
                        </div>

                        <div className="d-flex gap-2">
                          <button
                            type="button"
                            className="btn btn-outline-primary btn-sm"
                            style={{ borderRadius: 0 }}
                            disabled={busyId === item.scheduleId}
                            onClick={() => handleRunNow(item.scheduleId)}
                          >
                            Run Now
                          </button>
                          <button
                            type="button"
                            className="btn btn-outline-secondary btn-sm"
                            style={{ borderRadius: 0 }}
                            disabled={busyId === item.scheduleId}
                            onClick={() => handleToggle(item.scheduleId)}
                          >
                            {item.isEnabled ? 'Pause' : 'Resume'}
                          </button>
                          <button
                            type="button"
                            className="btn btn-outline-danger btn-sm"
                            style={{ borderRadius: 0 }}
                            disabled={busyId === item.scheduleId}
                            onClick={() => handleDelete(item.scheduleId)}
                          >
                            Delete
                          </button>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};
