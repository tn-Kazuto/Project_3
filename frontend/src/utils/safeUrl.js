const LOCAL_MEDIA_PREFIXES = ['/api/upload/', '/uploads/'];

/** Accept absolute HTTPS URLs without credentials for externally hosted media. */
export const getSafeHttpsUrl = (value) => {
  if (typeof value !== 'string' || !value.trim()) return null;

  try {
    const url = new URL(value.trim());
    if (url.protocol !== 'https:' || !url.hostname || url.username || url.password) return null;
    return url.href;
  } catch {
    return null;
  }
};

/** Accept HTTPS URLs or app-managed upload paths for image and media sources. */
export const getSafeMediaUrl = (value) => {
  if (typeof value !== 'string' || !value.trim()) return null;

  const path = value.trim();
  const isLocalMediaPath = LOCAL_MEDIA_PREFIXES.some((prefix) => path.startsWith(prefix));
  if (isLocalMediaPath) {
    if (path.startsWith('//') || path.includes('\\') || /(^|\/)\.{1,2}(\/|$)/.test(path)) return null;
    return path;
  }

  return getSafeHttpsUrl(path);
};

/** Accept app-local navigation targets only. */
export const getSafeInternalPath = (value) => {
  if (typeof value !== 'string' || !value.startsWith('/') || value.startsWith('//') || value.includes('\\')) {
    return null;
  }

  if ([...value].some((character) => character.charCodeAt(0) < 0x20)) return null;
  return value;
};
