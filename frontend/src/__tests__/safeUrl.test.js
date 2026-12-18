import { getSafeHttpsUrl, getSafeInternalPath, getSafeMediaUrl } from '../utils/safeUrl';

describe('safe URL helpers', () => {
  it('accepts secure external media URLs and normalizes whitespace', () => {
    expect(getSafeHttpsUrl('  https://cdn.example.com/media/photo.jpg  ')).toBe(
      'https://cdn.example.com/media/photo.jpg'
    );
  });

  it.each([
    'http://cdn.example.com/photo.jpg',
    'javascript:alert(1)',
    'https://user:password@cdn.example.com/photo.jpg',
    '',
    null,
  ])('rejects unsafe external URLs: %s', (value) => {
    expect(getSafeHttpsUrl(value)).toBeNull();
  });

  it('accepts app-managed media paths and rejects traversal or protocol-relative paths', () => {
    expect(getSafeMediaUrl('/api/upload/recipes/photo.jpg')).toBe('/api/upload/recipes/photo.jpg');
    expect(getSafeMediaUrl('/uploads/photo.jpg')).toBe('/uploads/photo.jpg');
    expect(getSafeMediaUrl('/uploads/../private/photo.jpg')).toBeNull();
    expect(getSafeMediaUrl('/uploads\\photo.jpg')).toBeNull();
    expect(getSafeMediaUrl('//cdn.example.com/photo.jpg')).toBeNull();
  });

  it('allows app-local paths while rejecting open redirects and control characters', () => {
    expect(getSafeInternalPath('/recipes/12?tab=ingredients')).toBe('/recipes/12?tab=ingredients');
    expect(getSafeInternalPath('//attacker.example')).toBeNull();
    expect(getSafeInternalPath('https://attacker.example')).toBeNull();
    expect(getSafeInternalPath('/\\attacker.example')).toBeNull();
    expect(getSafeInternalPath('/recipes/12\nadmin')).toBeNull();
  });
});
