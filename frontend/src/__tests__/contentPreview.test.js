import { buildHalfPreview, parseIngredientList, splitHalfText } from '../utils/contentPreview';

describe('content preview helpers', () => {
  it('parses newline and bullet lists and preserves commas inside parentheses', () => {
    expect(parseIngredientList('2 cups flour\n• 1 egg\r\n  • salt')).toEqual([
      '2 cups flour',
      '1 egg',
      'salt',
    ]);
    expect(parseIngredientList('oil, vinegar (red, aged), salt')).toEqual([
      'oil',
      'vinegar (red, aged)',
      'salt',
    ]);
  });

  it('keeps empty and short single-block text readable', () => {
    expect(splitHalfText('   ')).toEqual({ visibleText: '', hiddenTeaser: '', hasMore: false });
    expect(splitHalfText('Salt')).toEqual({ visibleText: 'Salt', hiddenTeaser: '', hasMore: false });
  });

  it('splits longer text at a sentence boundary and limits the hidden teaser', () => {
    const result = splitHalfText(
      'Prepare the vegetables. Warm the pan carefully. Add the herbs and simmer until fragrant.'
    );
    expect(result.visibleText).toBe('Prepare the vegetables.');
    expect(result.hasMore).toBe(true);
    expect(result.hiddenTeaser.length).toBeLessThanOrEqual(68);
  });

  it('returns all items when preview is disabled and a 30 percent slice when enabled', () => {
    const items = ['one', 'two', 'three', 'four', 'five'];
    expect(buildHalfPreview(items, false)).toEqual({
      visibleItems: items,
      hiddenTeaser: null,
      totalCount: 5,
      isTruncated: false,
    });
    expect(buildHalfPreview(items, true)).toEqual({
      visibleItems: ['one', 'two'],
      hiddenTeaser: 'three',
      totalCount: 5,
      isTruncated: true,
    });
  });

  it('splits a single long item instead of hiding it completely', () => {
    const preview = buildHalfPreview(['This recipe uses a long paragraph with several preparation details.'], true);
    expect(preview.visibleItems[0]).toMatch(/\.\.\.$/);
    expect(preview.hiddenTeaser).toBeTruthy();
    expect(preview.isTruncated).toBe(true);
  });
});
