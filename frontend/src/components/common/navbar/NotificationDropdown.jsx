import React, { useState, useEffect, useRef } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { Bell } from 'lucide-react';
import { notificationApi } from '../../../services/api';
import { subscribeToNotifications } from '../../../services/realtimeClient';
import { getSafeInternalPath } from '../../../utils/safeUrl';
import {
  enableWebPushNotifications,
  fetchWebPushConfig,
  getWebPushPermission,
  isWebPushSupported,
  subscribeForegroundWebPush,
} from '../../../services/firebaseMessaging';

/**
 * Intelligent categorization for 5-star culinary notifications (pure typography, zero icons)
 */
const getNotificationMeta = (title = '', message = '') => {
  const titleLower = title.toLowerCase();
  const text = `${title} ${message}`.toLowerCase();
  if (titleLower.includes('published a new recipe') || titleLower.includes('new recipe')) {
    return {
      tag: "CHEF'S SELECTION",
      iconClass: 'notif-icon-culinary',
      ctaText: 'View Recipe & Notes',
      perkText: 'VIP Subscriber Instant Alert',
    };
  }
  if (
    text.includes('vip') ||
    text.includes('pass') ||
    text.includes('subscription') ||
    text.includes('member') ||
    text.includes('plan')
  ) {
    return {
      tag: 'VIP PRIVILEGE',
      iconClass: 'notif-icon-vip',
      ctaText: 'Access VIP Privileges',
      perkText: 'Exclusive Masterclasses • Secret Recipes • Contests',
    };
  }
  if (
    text.includes('contest') ||
    text.includes('winner') ||
    text.includes('award') ||
    text.includes('crown') ||
    text.includes('competition')
  ) {
    return {
      tag: 'CONTEST & AWARDS',
      iconClass: 'notif-icon-contest',
      ctaText: 'View Contest Results',
      perkText: null,
    };
  }
  if (
    text.includes('recipe') ||
    text.includes('dish') ||
    text.includes('menu') ||
    text.includes('tip') ||
    text.includes('cuisine') ||
    text.includes('masterclass')
  ) {
    return {
      tag: "CHEF'S SELECTION",
      iconClass: 'notif-icon-culinary',
      ctaText: 'View Recipe & Notes',
      perkText: null,
    };
  }
  return {
    tag: 'CONCIERGE ALERT',
    iconClass: 'notif-icon-general',
    ctaText: 'View Details',
    perkText: null,
  };
};

const parseUtcDate = (dateStr) => {
  if (!dateStr) return null;
  const normalized =
    typeof dateStr === 'string' &&
      /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}/.test(dateStr) &&
      !/([zZ]|[+-]\d{2}:?\d{2})$/.test(dateStr)
      ? `${dateStr}Z`
      : dateStr;
  const date = new Date(normalized);
  return isNaN(date.getTime()) ? null : date;
};

/**
 * Luxury relative time formatter (e.g. "Just now", "15m ago", "2h ago", "Yesterday")
 */
const formatNotificationTime = (dateStr) => {
  if (!dateStr) return '';
  const date = parseUtcDate(dateStr);
  if (!date) return dateStr;

  const now = new Date();
  const diffMs = Math.max(0, now - date);
  const diffSec = Math.floor(diffMs / 1000);
  const diffMin = Math.floor(diffSec / 60);
  const diffHours = Math.floor(diffMin / 60);
  const diffDays = Math.floor(diffHours / 24);

  if (diffSec < 60) return 'Just now';
  if (diffMin < 60) return `${diffMin}m ago`;
  if (diffHours < 24) return `${diffHours}h ago`;
  if (diffDays === 1) return 'Yesterday';
  if (diffDays < 7) return `${diffDays}d ago`;

  return date.toLocaleDateString('en-US', {
    month: 'short',
    day: 'numeric',
    year: date.getFullYear() !== now.getFullYear() ? 'numeric' : undefined,
  });
};

export const NotificationDropdown = ({ isAuthenticated, userId, token }) => {
  const [unreadCount, setUnreadCount] = useState(0);
  const [notifications, setNotifications] = useState([]);
  const [showNotifDropdown, setShowNotifDropdown] = useState(false);
  const [notifFilter, setNotifFilter] = useState('all');
  const [liveToast, setLiveToast] = useState(null);
  const [pushAvailable, setPushAvailable] = useState(false);
  const [pushPermission, setPushPermission] = useState(() => getWebPushPermission());
  const [pushEnabling, setPushEnabling] = useState(false);
  const [pushStatusHint, setPushStatusHint] = useState('');
  const notifRef = useRef(null);
  const highestSeenIdRef = useRef(null);
  const seenIdsRef = useRef(new Set());
  const realtimePendingRef = useRef(new Map());
  const toastTimerRef = useRef(null);
  const unsubscribeForegroundRef = useRef(() => { });
  const navigate = useNavigate();

  const showTransientToast = (toastItem) => {
    setLiveToast(toastItem);
    if (toastTimerRef.current) clearTimeout(toastTimerRef.current);
    toastTimerRef.current = setTimeout(() => {
      setLiveToast(null);
    }, 8000);
  };

  const handleIncomingRealtimeNotification = (payload) => {
    if (!payload) return;
    const incomingId = payload.notificationId;
    if (incomingId != null) {
      if (seenIdsRef.current.has(incomingId)) {
        return;
      }
      seenIdsRef.current.add(incomingId);
      realtimePendingRef.current.set(incomingId, payload);
      if (highestSeenIdRef.current === null || incomingId > highestSeenIdRef.current) {
        highestSeenIdRef.current = incomingId;
      }
    }

    setNotifications((prev) => {
      if (incomingId != null && prev.some((item) => item.notificationId === incomingId)) {
        return prev;
      }
      return [payload, ...prev].slice(0, 20);
    });

    if (!payload.isRead) {
      setUnreadCount((prev) => prev + 1);
      showTransientToast(payload);
    }
  };

  const fetchNotifications = async (detectNewArrival = false) => {
    try {
      const res = await notificationApi.getSummary();
      if (res.data?.success && res.data.data) {
        const serverUnread = res.data.data.unreadCount || 0;
        const serverList = res.data.data.recentNotifications || [];
        const serverIds = new Set(serverList.map((item) => item.notificationId));

        serverList.forEach((item) => {
          if (item.notificationId != null) {
            seenIdsRef.current.add(item.notificationId);
            realtimePendingRef.current.delete(item.notificationId);
          }
        });

        const pendingRealtime = Array.from(realtimePendingRef.current.values())
          .filter((item) => item.notificationId == null || !serverIds.has(item.notificationId))
          .reverse();
        const pendingUnreadCount = pendingRealtime.filter((item) => !item.isRead).length;
        const nextList = [...pendingRealtime, ...serverList].slice(0, 20);
        const nextUnread = serverUnread + pendingUnreadCount;

        setUnreadCount(nextUnread);
        setNotifications(nextList);

        const maxId = nextList.reduce(
          (acc, item) => (item.notificationId > acc ? item.notificationId : acc),
          0
        );

        if (highestSeenIdRef.current === null) {
          highestSeenIdRef.current = maxId;
        } else if (detectNewArrival && maxId > highestSeenIdRef.current) {
          const newestUnread = nextList.find(
            (item) => item.notificationId > highestSeenIdRef.current && !item.isRead
          );
          highestSeenIdRef.current = maxId;
          if (newestUnread) {
            showTransientToast(newestUnread);
            return true;
          }
        }
      }
    } catch {
      // Non-blocking fallback
    }
    return false;
  };

  const handleForegroundPush = async (payload) => {
    const foundNewNotification = await fetchNotifications(true);
    if (foundNewNotification) return;

    const title = payload?.notification?.title || payload?.data?.title;
    const message = payload?.notification?.body || payload?.data?.message;
    if (!title && !message) return;

    const rawTarget = payload?.data?.targetUrl || payload?.fcmOptions?.link || '';
    const safeTarget = getSafeInternalPath(rawTarget) || '';
    showTransientToast({
      notificationId: payload?.data?.notificationId || Date.now(),
      title: title || 'Chef James Thew',
      message: message || 'You have a new culinary update.',
      targetUrl: safeTarget,
      isRead: true,
    });
  };

  const attachForegroundPushListener = async (isActive = () => true) => {
    unsubscribeForegroundRef.current();
    const unsub = await subscribeForegroundWebPush((payload) => {
      void handleForegroundPush(payload);
    });
    if (!isActive()) {
      unsub();
      return;
    }
    unsubscribeForegroundRef.current = unsub;
  };

  useEffect(() => {
    highestSeenIdRef.current = null;
    seenIdsRef.current.clear();
    realtimePendingRef.current.clear();
    setLiveToast(null);
    if (!isAuthenticated) {
      setUnreadCount(0);
      setNotifications([]);
      setShowNotifDropdown(false);
      setPushAvailable(false);
      setPushStatusHint('');
      unsubscribeForegroundRef.current();
      unsubscribeForegroundRef.current = () => { };
      return undefined;
    }

    let active = true;

    fetchNotifications(false);

    const unsubscribeRealtime = subscribeToNotifications({
      token,
      onNotification: (payload) => {
        if (!active) return;
        handleIncomingRealtimeNotification(payload);
      },
      onReconnected: () => {
        if (active) {
          fetchNotifications(true);
        }
      },
    });

    const pollInterval = setInterval(() => {
      if (typeof document === 'undefined' || document.visibilityState === 'visible') {
        fetchNotifications(true);
      }
    }, 8000);

    const handleVisibilityOrFocus = () => {
      if (typeof document === 'undefined' || document.visibilityState === 'visible') {
        fetchNotifications(true);
      }
    };

    window.addEventListener('focus', handleVisibilityOrFocus);
    document.addEventListener('visibilitychange', handleVisibilityOrFocus);

    if (isWebPushSupported()) {
      fetchWebPushConfig().then(async (config) => {
        if (!active || !config) return;
        setPushAvailable(true);
        const currentPermission = getWebPushPermission();
        setPushPermission(currentPermission);
        if (currentPermission === 'granted') {
          await enableWebPushNotifications({ askPermission: false });
          if (!active) return;
          await attachForegroundPushListener(() => active);
        }
      });
    }

    return () => {
      active = false;
      unsubscribeRealtime();
      unsubscribeForegroundRef.current();
      unsubscribeForegroundRef.current = () => { };
      clearInterval(pollInterval);
      window.removeEventListener('focus', handleVisibilityOrFocus);
      document.removeEventListener('visibilitychange', handleVisibilityOrFocus);
      if (toastTimerRef.current) clearTimeout(toastTimerRef.current);
    };
  }, [isAuthenticated, userId, token]);

  useEffect(() => {
    const handleClickOutside = (event) => {
      if (notifRef.current && !notifRef.current.contains(event.target)) {
        setShowNotifDropdown(false);
      }
    };
    document.addEventListener('mousedown', handleClickOutside);
    return () => {
      document.removeEventListener('mousedown', handleClickOutside);
    };
  }, []);

  useEffect(() => {
    const handleKeyDown = (e) => {
      if (e.key === 'Escape' && showNotifDropdown) {
        setShowNotifDropdown(false);
      }
    };
    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, [showNotifDropdown]);

  const handleToggleNotifDropdown = () => {
    const nextState = !showNotifDropdown;
    setShowNotifDropdown(nextState);
    if (nextState) {
      setLiveToast(null);
      fetchNotifications(false);
    }
  };

  const handleMarkAllAsRead = async () => {
    try {
      await notificationApi.markAllAsRead();
      realtimePendingRef.current.forEach((item, key) => {
        realtimePendingRef.current.set(key, { ...item, isRead: true });
      });
      setUnreadCount(0);
      setNotifications((prev) => prev.map((n) => ({ ...n, isRead: true })));
    } catch {
      // quiet catch
    }
  };

  const handleEnableBrowserPush = async (e) => {
    e.stopPropagation();
    setPushEnabling(true);
    setPushStatusHint('');
    const result = await enableWebPushNotifications({ askPermission: true });
    setPushPermission(getWebPushPermission());
    if (result.ok) {
      await attachForegroundPushListener();
    } else if (result.reason === 'denied') {
      setPushStatusHint('Notifications are blocked in your browser settings.');
    } else if (result.reason !== 'default') {
      setPushStatusHint('Could not activate browser alerts right now.');
    }
    setPushEnabling(false);
  };

  const handleNotificationClick = async (notif) => {
    if (!notif.isRead) {
      try {
        await notificationApi.markAsRead(notif.notificationId);
        if (notif.notificationId != null && realtimePendingRef.current.has(notif.notificationId)) {
          realtimePendingRef.current.set(notif.notificationId, {
            ...realtimePendingRef.current.get(notif.notificationId),
            isRead: true,
          });
        }
        setUnreadCount((prev) => Math.max(0, prev - 1));
        setNotifications((prev) =>
          prev.map((n) => (n.notificationId === notif.notificationId ? { ...n, isRead: true } : n))
        );
      } catch {
        // quiet catch
      }
    }
    setShowNotifDropdown(false);
    const targetPath = getSafeInternalPath(notif.targetUrl);
    if (targetPath) {
      navigate(targetPath);
    }
  };

  if (!isAuthenticated) return null;

  return (
    <div className="position-relative" ref={notifRef}>
      <button
        type="button"
        className={`luxury-notif-btn position-relative ${showNotifDropdown ? 'is-active' : ''}`}
        onClick={handleToggleNotifDropdown}
        aria-label="Notifications"
        aria-expanded={showNotifDropdown}
        title="Notifications"
      >
        <Bell size={18} className="luxury-gold-icon" aria-hidden="true" />
        {unreadCount > 0 && (
          <span
            className="luxury-notif-badge position-absolute top-0 start-100 translate-middle"
            data-testid="unread-badge"
          >
            {unreadCount > 99 ? '99+' : unreadCount}
          </span>
        )}
      </button>

      {showNotifDropdown && (
        <>
          {/* Luxury Semi-transparent Backdrop Overlay */}
          <div
            className="luxury-notif-backdrop"
            onClick={() => setShowNotifDropdown(false)}
            aria-hidden="true"
          />

          {/* 5-Star Right-Side Concierge Drawer */}
          <div
            className="luxury-notif-drawer"
            role="dialog"
            aria-modal="true"
            aria-label="Notifications concierge panel"
          >
            {/* Luxury Header */}
            <div className="luxury-notif-header">
              <div className="d-flex justify-content-between align-items-center mb-1">
                <span className="luxury-notif-eyebrow">Concierge Desk</span>
                <span className="font-monospace text-muted" style={{ fontSize: '0.62rem' }}>
                  Chef James Thew
                </span>
              </div>
              <div className="d-flex justify-content-between align-items-center flex-nowrap gap-2">
                <div className="d-flex align-items-center flex-nowrap gap-2 min-w-0">
                  <h3 className="luxury-notif-header-title mb-0">Notifications</h3>
                  {unreadCount > 0 && (
                    <span className="luxury-notif-count-pill">
                      {unreadCount} new
                    </span>
                  )}
                </div>
                <div className="d-flex align-items-center flex-nowrap gap-2 flex-shrink-0">
                  {unreadCount > 0 && (
                    <button
                      type="button"
                      className="btn luxury-notif-mark-all"
                      onClick={handleMarkAllAsRead}
                    >
                      Mark all as read
                    </button>
                  )}
                  <button
                    type="button"
                    className="btn luxury-notif-close-btn flex-shrink-0"
                    onClick={() => setShowNotifDropdown(false)}
                    aria-label="Close notifications"
                    title="Close (Esc)"
                  >
                    ✕
                  </button>
                </div>
              </div>

              {/* Filter Tabs */}
              <div className="luxury-notif-tabs d-flex gap-2">
                <button
                  type="button"
                  className={`luxury-notif-tab ${notifFilter === 'all' ? 'active' : ''}`}
                  onClick={(e) => {
                    e.stopPropagation();
                    setNotifFilter('all');
                  }}
                >
                  All ({notifications.length})
                </button>
                <button
                  type="button"
                  className={`luxury-notif-tab ${notifFilter === 'unread' ? 'active' : ''}`}
                  onClick={(e) => {
                    e.stopPropagation();
                    setNotifFilter('unread');
                  }}
                >
                  Unread ({unreadCount})
                </button>
              </div>

              {pushAvailable && (
                <div
                  className="d-flex align-items-center justify-content-between gap-2 mt-2 pt-2 border-top"
                  style={{ borderColor: 'var(--dp-color-panel-line)' }}
                >
                  <span className="font-monospace text-muted" style={{ fontSize: '0.68rem', letterSpacing: '0.06em' }}>
                    {pushPermission === 'granted'
                      ? 'BROWSER PUSH ACTIVE'
                      : pushPermission === 'denied'
                        ? 'BROWSER PUSH BLOCKED'
                        : 'ALERTS WHEN TAB IS CLOSED'}
                  </span>
                  {pushPermission !== 'granted' && pushPermission !== 'denied' && (
                    <button
                      type="button"
                      className="btn luxury-notif-mark-all"
                      onClick={handleEnableBrowserPush}
                      disabled={pushEnabling}
                    >
                      {pushEnabling ? 'Activating…' : 'Enable Push'}
                    </button>
                  )}
                </div>
              )}
              {pushStatusHint && (
                <p className="mb-0 mt-1 text-danger" style={{ fontSize: '0.72rem' }}>
                  {pushStatusHint}
                </p>
              )}
            </div>

            {/* Scrollable Notification List */}
            <div className="luxury-notif-list">
              {(notifFilter === 'unread'
                ? notifications.filter((n) => !n.isRead)
                : notifications
              ).length === 0 ? (
                <div className="luxury-notif-empty">
                  <div className="luxury-notif-empty-icon font-monospace fw-bold" style={{ fontSize: '0.75rem', letterSpacing: '0.1em' }}>
                    [ATELIER CLEAR]
                  </div>
                  <h4 className="luxury-notif-empty-title">
                    {notifFilter === 'unread' ? 'No Unread Alerts' : 'All Caught Up'}
                  </h4>
                  <p className="luxury-notif-empty-desc">
                    {notifFilter === 'unread'
                      ? 'You have reviewed all concierge notifications.'
                      : 'Your culinary concierge is up to date. Explore today’s seasonal recipes and tasting events.'}
                  </p>
                  <Link
                    to="/recipes"
                    className="luxury-notif-empty-btn"
                    onClick={() => setShowNotifDropdown(false)}
                  >
                    <span>Explore Recipes & Tips</span>
                  </Link>
                </div>
              ) : (
                (notifFilter === 'unread'
                  ? notifications.filter((n) => !n.isRead)
                  : notifications
                ).map((n) => {
                  const meta = getNotificationMeta(n.title, n.message);
                  return (
                    <div
                      key={n.notificationId}
                      className={`luxury-notif-item ${!n.isRead ? 'is-unread' : 'is-read'}`}
                      onClick={() => handleNotificationClick(n)}
                      role="button"
                      tabIndex={0}
                      onKeyDown={(e) => {
                        if (e.key === 'Enter' || e.key === ' ') {
                          e.preventDefault();
                          handleNotificationClick(n);
                        }
                      }}
                    >
                      <div className="d-flex align-items-start gap-3">
                        {/* Category Emblem */}
                        <div className={`luxury-notif-avatar font-monospace fw-bold ${meta.iconClass}`} style={{ fontSize: '0.65rem' }}>
                          {meta.tag.split(' ')[0].substring(0, 4)}
                        </div>

                        {/* Body Content */}
                        <div className="flex-grow-1 min-w-0">
                          <div className="d-flex align-items-center justify-content-between mb-1 gap-2">
                            <span className="luxury-notif-tag">{meta.tag}</span>
                            <div
                              className="d-flex align-items-center gap-1 luxury-notif-time"
                              title={(parseUtcDate(n.createdAt) || new Date(n.createdAt)).toLocaleString()}
                            >
                              <span>{formatNotificationTime(n.createdAt)}</span>
                            </div>
                          </div>

                          <h5 className="luxury-notif-item-title mb-1">
                            {n.title}
                          </h5>
                          <p className="luxury-notif-item-message mb-1">
                            {n.message}
                          </p>

                          {/* Perk subtitle */}
                          {meta.perkText && (
                            <p className="luxury-notif-perk">{meta.perkText}</p>
                          )}

                          {/* Action link */}
                          {getSafeInternalPath(n.targetUrl) && (
                            <div className="luxury-notif-action d-flex align-items-center justify-content-between mt-2 pt-2 border-top border-light">
                              <span className="luxury-notif-action-link d-inline-flex align-items-center gap-1">
                                <span>{meta.ctaText || 'View details'}</span>
                                <span>&rarr;</span>
                              </span>
                              <span className="luxury-notif-tap-hint">Tap to explore</span>
                            </div>
                          )}
                        </div>

                        {/* Unread Indicator Dot */}
                        {!n.isRead && (
                          <div className="luxury-notif-dot-wrapper">
                            <span className="luxury-notif-dot" title="Unread"></span>
                          </div>
                        )}
                      </div>
                    </div>
                  );
                })
              )}
            </div>

            {/* Footer Bar */}
            <div className="luxury-notif-footer d-flex justify-content-between align-items-center">
              <Link
                to="/announcements"
                className="luxury-notif-footer-link d-inline-flex align-items-center gap-1"
                onClick={() => setShowNotifDropdown(false)}
              >
                <span>View Announcements</span>
                <span>&rarr;</span>
              </Link>
              <span className="luxury-notif-footer-brand">Chef James Thew</span>
            </div>
          </div>
        </>
      )}

      {liveToast && !showNotifDropdown && (
        <div
          className="luxury-notif-live-toast"
          role="status"
          aria-live="polite"
          data-testid="live-notif-toast"
        >
          <div className="d-flex justify-content-between align-items-start gap-2 mb-1">
            <span className="luxury-notif-eyebrow">
              {getNotificationMeta(liveToast.title, liveToast.message).tag}
            </span>
            <button
              type="button"
              className="btn btn-sm p-0 border-0 text-muted lh-1"
              onClick={() => setLiveToast(null)}
              aria-label="Dismiss notification alert"
            >
              ✕
            </button>
          </div>
          <p className="luxury-notif-item-title mb-1">{liveToast.title}</p>
          <p className="luxury-notif-item-message mb-2">{liveToast.message}</p>
          <button
            type="button"
            className="btn btn-sm p-0 border-0 luxury-notif-action-link d-inline-flex align-items-center gap-1"
            onClick={() => {
              const target = liveToast;
              setLiveToast(null);
              handleNotificationClick(target);
            }}
          >
            <span>{getNotificationMeta(liveToast.title, liveToast.message).ctaText}</span>
            <span aria-hidden="true">&rarr;</span>
          </button>
        </div>
      )}
    </div>
  );
};
