import { notificationApi } from './api';

const FCM_TOKEN_STORAGE_KEY = 'jamesthew_fcm_token';
const FIREBASE_APP_NAME = 'jamesthew-web-push';

let cachedWebConfigPromise = null;
let cachedMessagingContext = null;

/** Checks whether the current browser environment supports Service Workers and Web Push. */
export const isWebPushSupported = () =>
  typeof window !== 'undefined' &&
  typeof navigator !== 'undefined' &&
  'Notification' in window &&
  'serviceWorker' in navigator &&
  typeof window.PushManager !== 'undefined';

/** Returns current browser notification permission state ('granted' | 'denied' | 'default' | 'unsupported'). */
export const getWebPushPermission = () => {
  if (!isWebPushSupported()) return 'unsupported';
  return window.Notification.permission || 'default';
};

const readEnvWebConfig = () => {
  const apiKey = import.meta.env?.VITE_FIREBASE_API_KEY || '';
  const projectId = import.meta.env?.VITE_FIREBASE_PROJECT_ID || '';
  const messagingSenderId = import.meta.env?.VITE_FIREBASE_MESSAGING_SENDER_ID || '';
  const appId = import.meta.env?.VITE_FIREBASE_APP_ID || '';
  const vapidKey = import.meta.env?.VITE_FIREBASE_VAPID_KEY || '';

  if (!apiKey || !projectId || !messagingSenderId || !appId || !vapidKey) {
    return null;
  }

  return {
    enabled: true,
    apiKey,
    authDomain: import.meta.env?.VITE_FIREBASE_AUTH_DOMAIN || '',
    projectId,
    storageBucket: import.meta.env?.VITE_FIREBASE_STORAGE_BUCKET || '',
    messagingSenderId,
    appId,
    vapidKey,
  };
};

/** Loads public Firebase Web SDK configuration from the notification API (cached per session). */
export const fetchWebPushConfig = async () => {
  if (cachedWebConfigPromise) {
    return cachedWebConfigPromise;
  }

  cachedWebConfigPromise = (async () => {
    try {
      const response = await notificationApi.getPushConfig();
      const data = response?.data?.data;
      if (response?.data?.success && data?.enabled && data.apiKey && data.vapidKey) {
        return data;
      }
    } catch {
      // Fallback to optional Vite build-time env vars when offline or in isolated dev mode.
    }
    const envConfig = readEnvWebConfig();
    if (!envConfig) {
      cachedWebConfigPromise = null;
    }
    return envConfig;
  })();

  return cachedWebConfigPromise;
};

/** Clears memoized configuration/messaging state (primarily used in tests). */
export const resetFirebasePushCacheForTests = () => {
  cachedWebConfigPromise = null;
  cachedMessagingContext = null;
};

const getOrInitMessagingContext = async (config) => {
  if (cachedMessagingContext) {
    return cachedMessagingContext;
  }

  const [{ initializeApp, getApps }, messagingSdk] = await Promise.all([
    import('firebase/app'),
    import('firebase/messaging'),
  ]);

  if (typeof messagingSdk.isSupported === 'function') {
    const supported = await messagingSdk.isSupported();
    if (!supported) {
      return null;
    }
  }

  const existing = getApps().find((app) => app.name === FIREBASE_APP_NAME);
  const app =
    existing ||
    initializeApp(
      {
        apiKey: config.apiKey,
        authDomain: config.authDomain || undefined,
        projectId: config.projectId,
        storageBucket: config.storageBucket || undefined,
        messagingSenderId: config.messagingSenderId,
        appId: config.appId,
      },
      FIREBASE_APP_NAME
    );

  const messaging = messagingSdk.getMessaging(app);
  cachedMessagingContext = { messaging, messagingSdk };
  return cachedMessagingContext;
};

/**
 * Registers the browser with Firebase Cloud Messaging and binds the FCM token to the current user.
 * Never prompts automatically if `askPermission` is false.
 */
export const enableWebPushNotifications = async ({ askPermission = true } = {}) => {
  if (!isWebPushSupported()) {
    return { ok: false, reason: 'unsupported' };
  }

  const config = await fetchWebPushConfig();
  if (!config) {
    return { ok: false, reason: 'unconfigured' };
  }

  let permission = window.Notification.permission;
  if (permission === 'denied') {
    return { ok: false, reason: 'denied' };
  }

  if (permission !== 'granted') {
    if (!askPermission) {
      return { ok: false, reason: 'prompt' };
    }
    permission = await window.Notification.requestPermission();
    if (permission !== 'granted') {
      return { ok: false, reason: permission || 'denied' };
    }
  }

  try {
    const context = await getOrInitMessagingContext(config);
    if (!context) {
      return { ok: false, reason: 'unsupported' };
    }

    const registration = await navigator.serviceWorker.register('/firebase-messaging-sw.js');
    if (!registration?.active && navigator.serviceWorker.ready) {
      await navigator.serviceWorker.ready;
    }
    const fcmToken = await context.messagingSdk.getToken(context.messaging, {
      vapidKey: config.vapidKey,
      serviceWorkerRegistration: registration,
    });

    if (!fcmToken) {
      return { ok: false, reason: 'empty_token' };
    }

    await notificationApi.registerDeviceToken(fcmToken, 'WEB');
    localStorage.setItem(FCM_TOKEN_STORAGE_KEY, fcmToken);
    return { ok: true, token: fcmToken };
  } catch (err) {
    return { ok: false, reason: 'error', error: err };
  }
};

/**
 * Subscribes to foreground FCM push messages when permission has already been granted.
 * Returns an unsubscribe cleanup callback.
 */
export const subscribeForegroundWebPush = async (onMessageReceived) => {
  if (!isWebPushSupported() || getWebPushPermission() !== 'granted') {
    return () => { };
  }

  const config = await fetchWebPushConfig();
  if (!config) {
    return () => { };
  }

  try {
    const context = await getOrInitMessagingContext(config);
    if (!context) {
      return () => { };
    }

    const unsubscribe = context.messagingSdk.onMessage(context.messaging, (payload) => {
      if (onMessageReceived) {
        onMessageReceived(payload);
      }
    });
    return typeof unsubscribe === 'function' ? unsubscribe : () => { };
  } catch {
    return () => { };
  }
};

/** Removes the active FCM token from the backend during logout. */
export const unregisterCurrentWebPushToken = async (authToken = null) => {
  if (typeof window === 'undefined' || typeof localStorage === 'undefined') {
    return;
  }

  const fcmToken = localStorage.getItem(FCM_TOKEN_STORAGE_KEY);
  if (!fcmToken) {
    return;
  }

  localStorage.removeItem(FCM_TOKEN_STORAGE_KEY);
  try {
    await notificationApi.unregisterDeviceToken(fcmToken, authToken);
  } catch {
    // Best-effort cleanup during logout; invalid tokens are also pruned on push delivery.
  }
};

