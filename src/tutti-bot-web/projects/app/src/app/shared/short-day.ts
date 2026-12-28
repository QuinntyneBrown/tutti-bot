/** A past day as short as lists say it: "3 Nov", or "3 Nov 2025" when it was in another year. */
export function shortDay(at: Date, now = new Date()): string {
  return at.toLocaleDateString('en-GB', {
    day: 'numeric',
    month: 'short',
    ...(at.getFullYear() !== now.getFullYear() && { year: 'numeric' }),
  });
}
