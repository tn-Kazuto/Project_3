import { getApp, getApps, initializeApp } from 'firebase/app';
import { getMessaging, getToken, isSupported, onMessage } from 'firebase/messaging';

const getFirebaseConfig = () => ({
  apiKey: import.meta.env.VITE_FIREBASE_API_KEY,
  authDomain: import.meta.env.VITE_FIREBASE_AUTH_DOMAIN,
  projectId: import.meta.env.VITE_FIREBASE_PROJECT_ID,
  storageBucket: import.meta.env.VITE_FIREBASE_STORAGE_BUCKET,
  messagingSenderId: import.meta.env.VITE_FIREBASE_MESSAGING_SENDER_ID,
  appId: import.meta.env.VITE_FIREBASE_APP_ID,
  measurementId: import.meta.env.VITE_FIREBASE_MEASUREMENT_ID,
});

const getVapidKey = () => import.meta.env.VITE_FIREBASE_VAPID_KEY;

/**
 * Returns true when the required Firebase client configuration values are present.
 */
export const isFirebaseConfigured = () => {
  const firebaseConfig = getFirebaseConfig();
  return Boolean(
    firebaseConfig.apiKey &&
      firebaseConfig.projectId &&
      firebaseConfig.messagingSenderId &&
      firebaseConfig.appId
  );
};

/**
 * Returns the singleton Firebase App instance, or null if configuration is missing.
 */
export const getFirebaseApp = () => {
  if (!isFirebaseConfigured()) {
    return null;
  }

  return getApps().length > 0 ? getApp() : initializeApp(getFirebaseConfig());
};

/**
 * Resolves the Firebase Messaging instance when supported by the current browser environment.
 */
export const getFirebaseMessaging = async () => {
  const app = getFirebaseApp();
  if (!app || typeof window === 'undefined') {
    return null;
  }

  const supported = await isSupported().catch(() => false);
  if (!supported) {
    return null;
  }

  return getMessaging(app);
};

const waitForActiveServiceWorker = async (registration) => {
  if (!registration || registration.active) {
    return registration;
  }

  const worker = registration.installing || registration.waiting;
  if (worker) {
    await new Promise((resolve) => {
      const handleStateChange = () => {
        if (worker.state === 'activated' || worker.state === 'redundant') {
          worker.removeEventListener('statechange', handleStateChange);
          resolve();
        }
      };
      worker.addEventListener('statechange', handleStateChange);
      if (worker.state === 'activated' || worker.state === 'redundant') {
        worker.removeEventListener('statechange', handleStateChange);
        resolve();
      }
    });
  }

  if (registration.active) {
    return registration;
  }

  return navigator.serviceWorker.ready ?? registration;
};

/**
 * Requests browser notification permission, registers the FCM service worker,
 * and returns the device registration token.
 */
export const requestFcmToken = async () => {
  if (typeof window === 'undefined' || !('Notification' in window)) {
    return { token: null, permission: 'unsupported', error: 'Notifications are not supported in this browser.' };
  }

  const vapidKey = getVapidKey();
  if (!vapidKey) {
    return { token: null, permission: Notification.permission, error: 'Missing VITE_FIREBASE_VAPID_KEY.' };
  }

  const messaging = await getFirebaseMessaging();
  if (!messaging) {
    return { token: null, permission: Notification.permission, error: 'Firebase Messaging is not supported in this environment.' };
  }

  const permission =
    Notification.permission === 'granted'
      ? 'granted'
      : await Notification.requestPermission();

  if (permission !== 'granted') {
    return { token: null, permission, error: 'Notification permission was not granted.' };
  }

  let serviceWorkerRegistration;
  if ('serviceWorker' in navigator) {
    const registration = await navigator.serviceWorker.register('/firebase-messaging-sw.js');
    serviceWorkerRegistration = await waitForActiveServiceWorker(registration);
  }

  const token = await getToken(messaging, {
    vapidKey,
    serviceWorkerRegistration,
  });

  return { token: token || null, permission, error: null };
};

/**
 * Subscribes to foreground FCM messages and returns an unsubscribe cleanup function.
 */
export const subscribeForegroundMessages = async (onPayload) => {
  const messaging = await getFirebaseMessaging();
  if (!messaging || typeof onPayload !== 'function') {
    return () => {};
  }

  return onMessage(messaging, onPayload);
};
