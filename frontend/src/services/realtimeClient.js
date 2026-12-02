import * as signalR from '@microsoft/signalr';

const isJsdomRuntime = () =>
  typeof navigator !== 'undefined' && navigator.userAgent.toLowerCase().includes('jsdom');

const resolveHubUrl = (path) => {
  if (typeof window !== 'undefined' && window.location?.origin && window.location.origin !== 'null') {
    return new URL(path, window.location.origin).toString();
  }
  return path;
};

const createHubConnection = (url, accessToken) => {
  const options = accessToken
    ? { accessTokenFactory: () => accessToken }
    : {};

  return new signalR.HubConnectionBuilder()
    .withUrl(resolveHubUrl(url), options)
    .withAutomaticReconnect([0, 2000, 5000, 15000])
    .configureLogging(signalR.LogLevel.Warning)
    .build();
};

/**
 * Subscribes authenticated users to the /hub/notifications SignalR pub/sub channel.
 */
export const subscribeToNotifications = ({ token, onNotification, onReconnected }) => {
  if (typeof window === 'undefined' || !token || isJsdomRuntime()) {
    return () => {};
  }

  let disposed = false;
  let connection;
  try {
    connection = createHubConnection('/hub/notifications', token);
  } catch {
    return () => {};
  }

  const handleIncoming = (payload) => {
    if (!disposed && payload && onNotification) {
      onNotification(payload);
    }
  };

  connection.on('notificationReceived', handleIncoming);
  connection.on('ReceiveNotification', handleIncoming);
  connection.onreconnected(() => {
    if (!disposed && onReconnected) {
      onReconnected();
    }
  });

  connection.start().catch(() => {
    // Non-blocking fallback: REST summary remains active if WebSocket is unavailable.
  });

  return () => {
    disposed = true;
    connection.off('notificationReceived', handleIncoming);
    connection.off('ReceiveNotification', handleIncoming);
    connection.stop().catch(() => {});
  };
};

/**
 * Subscribes contest modal viewers to live vote tally events on /hub/contests.
 */
export const subscribeToContestVotes = ({ contestId, onVoteUpdated, onStatusChange }) => {
  if (typeof window === 'undefined' || !contestId || isJsdomRuntime()) {
    return () => {};
  }

  let disposed = false;
  let connection;
  try {
    connection = createHubConnection('/hub/contests');
  } catch {
    return () => {};
  }

  const handleVoteUpdate = (payload) => {
    if (!disposed && payload && onVoteUpdated) {
      onVoteUpdated(payload);
    }
  };

  const joinGroup = () =>
    connection.invoke('JoinContestChannel', contestId).catch(() => {});

  connection.on('contestVoteUpdated', handleVoteUpdate);
  connection.onreconnecting(() => {
    if (!disposed && onStatusChange) onStatusChange(false);
  });
  connection.onreconnected(() => {
    if (disposed) return;
    joinGroup();
    if (onStatusChange) onStatusChange(true);
  });

  connection
    .start()
    .then(() => {
      if (disposed) return;
      joinGroup();
      if (onStatusChange) onStatusChange(true);
    })
    .catch(() => {
      if (!disposed && onStatusChange) onStatusChange(false);
    });

  return () => {
    disposed = true;
    connection.off('contestVoteUpdated', handleVoteUpdate);
    connection.invoke('LeaveContestChannel', contestId).catch(() => {});
    connection.stop().catch(() => {});
  };
};
