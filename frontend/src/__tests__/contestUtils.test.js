import {
  extractPrizeHighlight,
  getContestStages,
  getCountdownLabel,
  getJudgingCriteria,
  isContestEnded,
} from '../pages/public/contests/contestUtils';

describe('contest utility functions', () => {
  beforeEach(() => {
    vi.useFakeTimers();
    vi.setSystemTime(new Date('2026-12-16T12:00:00.000Z'));
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('treats inactive, awarded, and expired contests as ended', () => {
    expect(isContestEnded({ isActive: false, endDate: '2026-12-20T00:00:00Z' })).toBe(true);
    expect(isContestEnded({ isActive: true, hasWinner: true, endDate: '2026-12-20T00:00:00Z' })).toBe(true);
    expect(isContestEnded({ isActive: true, endDate: '2026-12-15T00:00:00Z' })).toBe(true);
    expect(isContestEnded({ isActive: true, endDate: '2026-12-20T00:00:00Z' })).toBe(false);
  });

  it('formats countdowns and handles invalid or ended dates', () => {
    expect(getCountdownLabel('invalid', false)).toBe('Open');
    expect(getCountdownLabel('invalid', true)).toBe('Concluded');
    expect(getCountdownLabel('2026-12-16T12:30:00Z', false)).toBe('1h left');
    expect(getCountdownLabel('2026-12-16T11:00:00Z', false)).toBe('Closing soon');
    expect(getCountdownLabel('2026-12-20T00:00:00Z', true)).toContain('Concluded ·');
  });

  it('returns stage states based on start and completion time', () => {
    expect(getContestStages('2026-12-15T00:00:00Z', false).map((stage) => stage.state)).toEqual([
      'active', 'active', 'upcoming',
    ]);
    expect(getContestStages('2026-12-20T00:00:00Z', false).map((stage) => stage.state)).toEqual([
      'upcoming', 'upcoming', 'upcoming',
    ]);
    expect(getContestStages('2026-12-15T00:00:00Z', true).map((stage) => stage.state)).toEqual([
      'done', 'done', 'active',
    ]);
  });

  it('finds prize statements and provides judging criteria for each contest type', () => {
    expect(extractPrizeHighlight('Submit a dish. The winner receives a cookware set.')).toBe(
      'The winner receives a cookware set.'
    );
    expect(extractPrizeHighlight('Share your best seasonal recipe.')).toBeNull();
    expect(getJudgingCriteria('TIP').map(({ weight }) => weight).reduce((sum, value) => sum + value, 0)).toBe(100);
    expect(getJudgingCriteria('RECIPE').map(({ weight }) => weight).reduce((sum, value) => sum + value, 0)).toBe(100);
  });
});
