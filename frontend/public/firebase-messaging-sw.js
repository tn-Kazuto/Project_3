/* eslint-disable no-restricted-globals */
/**
 * Service Worker handling Firebase Web Push notifications:
 * - Forwards payloads to visible window clients using @firebase/messaging's internal shape so onMessage() fires.
 * - Displays OS notifications when all tabs are in the background or closed.
 * - Handles notification clicks to focus/navigate back to the Chef James Thew Culinary Atelier portal.
 */

const sanitizeTargetUrl = (rawTarget) => {
  if (typeof rawTarget !== 'string' || !rawTarget) {
    return '/';
  }
  if (rawTarget.startsWith('/') && !rawTarget.startsWith('//')) {
    return rawTarget;
  }
  try {
    const parsed = new URL(rawTarget, self.location.origin);
    if (parsed.origin === self.location.origin) {
      return `${parsed.pathname}${parsed.search}${parsed.hash}` || '/';
    }
  } catch {
    // Fall back to home route on malformed URLs.
  }
  return '/';
};

self.addEventListener('install', () => {
  self.skipWaiting();
});

self.addEventListener('activate', (event) => {
  event.waitUntil(self.clients.claim());
});

self.addEventListener('push', (event) => {
  if (!event.data) {
    return;
  }

  let payload = {};
  try {
    payload = event.data.json();
  } catch {
    payload = {
      notification: {
        title: 'Chef James Thew Culinary Atelier',
        body: event.data.text(),
      },
    };
  }

  const notification = payload.notification || {};
  const data = payload.data || {};
  const title = notification.title || data.title || 'Chef James Thew Culinary Atelier';
  const body = notification.body || data.message || 'You have a new culinary update.';
  const targetUrl = sanitizeTargetUrl(data.targetUrl || payload.fcmOptions?.link || '/');

  event.waitUntil(
    (async () => {
      const windowClients = await self.clients.matchAll({
        type: 'window',
        includeUncontrolled: true,
      });
      const visibleClients = windowClients.filter(
        (client) =>
          client.visibilityState === 'visible' &&
          !client.url.startsWith('chrome-extension://')
      );

      if (visibleClients.length > 0) {
        const foregroundPayload = {
          ...payload,
          isFirebaseMessaging: true,
          messageType: 'push-received',
        };
        for (const client of visibleClients) {
          client.postMessage(foregroundPayload);
        }
        return;
      }

      await self.registration.showNotification(title, {
        body,
        tag: data.notificationId ? `jt-notif-${data.notificationId}` : undefined,
        data: { targetUrl },
      });
    })()
  );
});

self.addEventListener('notificationclick', (event) => {
  event.notification.close();
  const targetUrl = sanitizeTargetUrl(event.notification.data?.targetUrl || '/');

  event.waitUntil(
    self.clients.matchAll({ type: 'window', includeUncontrolled: true }).then(async (windowClients) => {
      for (const client of windowClients) {
        if ('focus' in client) {
          try {
            const clientUrl = new URL(client.url);
            const currentPath = `${clientUrl.pathname}${clientUrl.search}${clientUrl.hash}`;
            if (clientUrl.origin === self.location.origin && 'navigate' in client && currentPath !== targetUrl) {
              await client.navigate(targetUrl);
            }
          } catch {
            // Ignore navigation issues on restricted client tabs; focusing still brings user back.
          }
          return client.focus();
        }
      }
      if (self.clients.openWindow) {
        return self.clients.openWindow(targetUrl);
      }
      return undefined;
    })
  );
});

