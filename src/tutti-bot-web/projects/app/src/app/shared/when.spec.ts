// Traces to: L2-042
import { when } from './when';

describe('when', () => {
  const now = new Date(2026, 11, 27, 23, 30);

  it.each([
    [new Date(2026, 11, 27, 0, 5), 'today 00:05'],
    [new Date(2026, 11, 28, 0, 5), 'tomorrow 00:05'],
    [new Date(2026, 11, 26, 23, 59), 'yesterday 23:59'],
    [new Date(2027, 0, 3, 13, 41), '3 January 13:41'],
  ])('says %s as %s', (at, said) => {
    expect(when(at, now)).toBe(said);
  });
});
