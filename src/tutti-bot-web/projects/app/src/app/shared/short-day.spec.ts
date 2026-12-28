import { shortDay } from './short-day';

describe('shortDay', () => {
  const now = new Date(2026, 11, 28);

  it('leaves out this year only', () => {
    expect(shortDay(new Date(2026, 10, 3), now)).toBe('3 Nov');
    expect(shortDay(new Date(2025, 10, 3), now)).toBe('3 Nov 2025');
  });
});
