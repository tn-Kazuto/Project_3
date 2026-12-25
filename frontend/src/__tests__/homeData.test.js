import { formatHomeDate, getListState } from '../pages/public/home/homeData';

describe('home page data helpers', () => {
  it('normalizes fulfilled array and paged API responses and applies the display limit', () => {
    const result = {
      status: 'fulfilled',
      value: { data: { success: true, data: { items: [{ id: 1 }, { id: 2 }, { id: 3 }] } } },
    };

    expect(getListState(result, 2)).toEqual({ status: 'success', items: [{ id: 1 }, { id: 2 }] });
  });

  it('returns empty for a successful empty collection and error for failed or malformed responses', () => {
    expect(getListState({ status: 'fulfilled', value: { data: { success: true, data: [] } } }, 4)).toEqual({
      status: 'empty',
      items: [],
    });
    expect(getListState({ status: 'rejected' }, 4)).toEqual({ status: 'error', items: [] });
    expect(getListState({ status: 'fulfilled', value: { data: { success: true, data: null } } }, 4)).toEqual({
      status: 'error',
      items: [],
    });
  });

  it('formats valid dates and ignores empty or invalid values', () => {
    expect(formatHomeDate('')).toBe('');
    expect(formatHomeDate('not-a-date')).toBe('');
    expect(formatHomeDate('2026-01-15T12:00:00.000Z')).toBe('January 15, 2026');
  });
});
