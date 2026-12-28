import axios from 'axios';

const api = axios.create({
  baseURL: '/api',
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json',
  },
});

const withCommunityShareCounts = async (response, signal) => {
  const recipeData = response.data?.data;
  const recipes = Array.isArray(recipeData)
    ? recipeData
    : Array.isArray(recipeData?.items)
      ? recipeData.items
      : null;
  const recipeIds = recipes?.map((recipe) => recipe.recipeId).filter((id) => Number.isInteger(id) && id > 0) || [];

  if (!response.data?.success || recipeIds.length === 0) return response;

  const [shareCountsResult] = await Promise.allSettled([
    api.get('/recipes/share-counts', { params: { ids: recipeIds.join(',') }, timeout: 5000, signal }),
  ]);
  if (shareCountsResult.status === 'rejected' || !shareCountsResult.value.data?.success) return response;

  const shareCounts = shareCountsResult.value.data.data;
  const recipesWithShareCounts = recipes.map((recipe) => ({
    ...recipe,
    shareCount: shareCounts[recipe.recipeId] ?? recipe.shareCount ?? 0,
  }));

  return {
    ...response,
    data: {
      ...response.data,
      data: Array.isArray(recipeData)
        ? recipesWithShareCounts
        : { ...recipeData, items: recipesWithShareCounts },
    },
  };
};

// Attach JWT token from localStorage to outgoing requests
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('jamesthew_token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

let refreshTokenPromise = null;
let sessionGeneration = 0;

export const invalidateAuthSession = () => {
  sessionGeneration += 1;
  refreshTokenPromise = null;
  localStorage.removeItem('jamesthew_token');
};

// Response interceptor with automatic silent JWT refresh on 401
api.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config;
    const requestUrl = originalRequest?.url || '';
    const isAuthEndpoint =
      requestUrl.includes('/auth/login') ||
      requestUrl.includes('/auth/register') ||
      requestUrl.includes('/auth/refresh-token') ||
      requestUrl.includes('/auth/logout');

    if (
      error.response?.status === 401 &&
      originalRequest &&
      !originalRequest._retry &&
      !isAuthEndpoint &&
      localStorage.getItem('jamesthew_token')
    ) {
      originalRequest._retry = true;
      const requestGen = sessionGeneration;
      try {
        if (!refreshTokenPromise) {
          refreshTokenPromise = axios
            .post('/api/auth/refresh-token', {}, { withCredentials: true })
            .then((res) => {
              const newToken = res.data?.data?.token;
              if (res.data?.success && newToken) {
                if (requestGen !== sessionGeneration || !localStorage.getItem('jamesthew_token')) {
                  throw new Error('Session invalidated during refresh');
                }
                localStorage.setItem('jamesthew_token', newToken);
                return newToken;
              }
              throw new Error('Refresh failed');
            })
            .finally(() => {
              refreshTokenPromise = null;
            });
        }

        const refreshedToken = await refreshTokenPromise;
        if (requestGen !== sessionGeneration || !localStorage.getItem('jamesthew_token')) {
          return Promise.reject(error);
        }
        originalRequest.headers = originalRequest.headers || {};
        originalRequest.headers.Authorization = `Bearer ${refreshedToken}`;
        return api(originalRequest);
      } catch {
        if (requestGen === sessionGeneration) {
          localStorage.removeItem('jamesthew_token');
        }
      }
    }

    return Promise.reject(error);
  }
);

export const authApi = {
  login: (credentials) => {
    sessionGeneration += 1;
    refreshTokenPromise = null;
    return api.post('/auth/login', credentials);
  },
  register: (data) => {
    sessionGeneration += 1;
    refreshTokenPromise = null;
    return api.post('/auth/register', data);
  },
  logout: () => {
    invalidateAuthSession();
    return api.post('/auth/logout');
  },
  getCurrentUser: () => api.get('/auth/me'),
  getProfile: () => api.get('/users/profile'),
  updateProfile: (data) => api.put('/users/profile', data),
  changePassword: (data) => api.post('/users/change-password', data),
  renewSubscription: (data, idempotencyKey) => api.post('/users/subscription/renew', data, {
    headers: { 'Idempotency-Key': idempotencyKey },
  }),
};

export const adminUsersApi = {
  getPaged: (params, signal) => api.get('/users/admin', { params, signal }),
  getRevenueStats: (signal) => api.get('/users/admin/revenue', { signal }),
  updateRole: (userId, role) => api.put(`/users/admin/${userId}/role`, { role }),
  createChef: (data) => api.post('/users/admin/chefs', data),
};

export const recipeApi = {
  getAll: async (params, signal) => withCommunityShareCounts(await api.get('/recipes', { params, signal }), signal),
  getPaged: async (params, signal) => withCommunityShareCounts(await api.get('/recipes/paged', { params, signal }), signal),
  getById: (id) => api.get(`/recipes/${id}`),
  getMyRecipes: () => api.get('/recipes/my-recipes'),
  create: (data) => api.post('/recipes', data),
  update: (id, data) => api.put(`/recipes/${id}`, data),
  delete: (id) => api.delete(`/recipes/${id}`),
  share: (id, channel = 'external') => api.post(`/recipes/${id}/share`, { channel }),
  getShareCount: (id) => api.get(`/recipes/${id}/shares`, { timeout: 5000 }),
  getPopularityAnalytics: (params, signal) => api.get('/recipes/analytics/popularity', { params, signal }),
};

export const tipApi = {
  getAll: (params, signal) => api.get('/tips', { params, signal }),
  getPaged: (params, signal) => api.get('/tips/paged', { params, signal }),
  getById: (id) => api.get(`/tips/${id}`),
  getMyTips: () => api.get('/tips/my-tips'),
  create: (data) => api.post('/tips', data),
  update: (id, data) => api.put(`/tips/${id}`, data),
  delete: (id) => api.delete(`/tips/${id}`),
};

export const categoryApi = {
  getAll: () => api.get('/categories'),
  getById: (id) => api.get(`/categories/${id}`),
};

export const contestApi = {
  getAll: (params) => api.get('/contests', { params }),
  getSummary: () => api.get('/contests/summary'),
  getPaged: (params) => api.get('/contests/paged', { params }),
  getPopularityAnalytics: (params, signal) => api.get('/contests/analytics/popularity', { params, signal }),
  getById: (id) => api.get(`/contests/${id}`),
  create: (data) => api.post('/contests', data),
  delete: (id) => api.delete(`/contests/${id}`),
  submitEntry: (id, data) => api.post(`/contests/${id}/entries`, data),
  getEntries: (id, params) => api.get(`/contests/${id}/entries`, { params }),
  getCommunityEntries: (id, params) => api.get(`/contests/${id}/community-entries`, { params }),
  voteEntry: (entryId, data) => api.post(`/contests/entries/${entryId}/vote`, data),
  unvoteEntry: (entryId, params) => api.delete(`/contests/entries/${entryId}/vote`, { params }),
  selectWinner: (entryId) => api.put(`/contests/entries/${entryId}/winner`),
};

export const announcementApi = {
  getAll: () => api.get('/announcements'),
  getPaged: (params) => api.get('/announcements/paged', { params }),
  getById: (id) => api.get(`/announcements/${id}`),
  create: (data) => api.post('/announcements', data),
  delete: (id) => api.delete(`/announcements/${id}`),
};

export const feedbackApi = {
  create: (data) => api.post('/feedbacks', data),
  getByRecipe: (recipeId) => api.get(`/feedbacks/recipe/${recipeId}`),
  getAll: () => api.get('/feedbacks'),
  getPaged: (params) => api.get('/feedbacks/paged', { params }),
  getPopularityAnalytics: (params, signal) => api.get('/feedbacks/analytics/popularity', { params, signal }),
  delete: (id) => api.delete(`/feedbacks/${id}`),
};

export const faqApi = {
  getAll: () => api.get('/faqs'),
  getById: (id) => api.get(`/faqs/${id}`),
};

export const notificationApi = {
  getAll: () => api.get('/notifications'),
  getSummary: () => api.get('/notifications/summary'),
  getUnreadCount: () => api.get('/notifications/unread-count'),
  markAsRead: (id) => api.put(`/notifications/${id}/read`),
  markAllAsRead: () => api.put('/notifications/read-all'),
  getPushConfig: () => api.get('/notifications/push-config'),
  registerDeviceToken: (token, platform = 'WEB') =>
    api.post('/notifications/device-tokens', { token, platform }),
  unregisterDeviceToken: (token, authToken = null) =>
    api.delete('/notifications/device-tokens', {
      params: { token },
      headers: authToken ? { Authorization: `Bearer ${authToken}` } : undefined,
    }),
  getAdminPushStatus: () => api.get('/notifications/admin/push-status'),
  broadcastAdminNotification: (data) => api.post('/notifications/admin/broadcast', data),
  getAdminSchedules: () => api.get('/notifications/admin/schedules'),
  createAdminSchedule: (data) => api.post('/notifications/admin/schedules', data),
  toggleAdminSchedule: (scheduleId) => api.patch(`/notifications/admin/schedules/${scheduleId}/toggle`),
  runAdminScheduleNow: (scheduleId) => api.post(`/notifications/admin/schedules/${scheduleId}/run-now`),
  deleteAdminSchedule: (scheduleId) => api.delete(`/notifications/admin/schedules/${scheduleId}`),
};

export const mediaApi = {
  createUploadTicket: (data) => api.post('/media/upload-ticket', data),
  completeUpload: (ticketId, data) => api.post(`/media/upload-ticket/${ticketId}/complete`, data),
};

export const uploadApi = {
  uploadImage: (file, folder = 'recipes') => {
    const formData = new FormData();
    formData.append('file', file);
    formData.append('folder', folder);
    return api.post('/upload', formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    });
  },
  uploadContestMedia: (file, onUploadProgress) => {
    const formData = new FormData();
    formData.append('file', file);
    return api.post('/upload/contest-media', formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
      timeout: 120000,
      onUploadProgress,
    });
  },
};

export default api;

