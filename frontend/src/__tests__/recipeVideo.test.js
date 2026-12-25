import { getVideoEmbed, isSupportedRecipeVideoUrl } from '../utils/recipeVideo';

describe('recipe video URL helpers', () => {
  it.each([
    ['https://youtu.be/abcdefghijk', 'https://www.youtube.com/embed/abcdefghijk'],
    ['https://www.youtube.com/watch?v=abcdefghijk', 'https://www.youtube.com/embed/abcdefghijk'],
    ['https://youtube.com/shorts/abcdefghijk', 'https://www.youtube.com/embed/abcdefghijk'],
  ])('converts supported YouTube URLs to an embed URL', (url, expectedSrc) => {
    expect(getVideoEmbed(url)).toEqual({ type: 'iframe', src: expectedSrc });
  });

  it('converts Vimeo and direct video URLs to their player formats', () => {
    expect(getVideoEmbed('https://vimeo.com/123456789')).toEqual({
      type: 'iframe',
      src: 'https://player.vimeo.com/video/123456789',
    });
    expect(getVideoEmbed('https://media.example.com/class.MP4')).toEqual({
      type: 'video',
      src: 'https://media.example.com/class.MP4',
      mimeType: 'video/mp4',
    });
  });

  it.each([
    'http://youtube.com/watch?v=abcdefghijk',
    'https://youtube.com/watch?v=short',
    'https://youtube.attacker.example/watch?v=abcdefghijk',
    'https://media.example.com/class.mkv',
    'not a URL',
  ])('rejects unsupported video URLs: %s', (url) => {
    expect(getVideoEmbed(url)).toBeNull();
    expect(isSupportedRecipeVideoUrl(url)).toBe(false);
  });

  it('treats an unset or blank optional video URL as valid', () => {
    expect(isSupportedRecipeVideoUrl(null)).toBe(true);
    expect(isSupportedRecipeVideoUrl('   ')).toBe(true);
    expect(getVideoEmbed('   ')).toBeNull();
  });
});
