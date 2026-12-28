const NEAR: Readonly<Record<number, string>> = { [-1]: 'yesterday', 0: 'today', 1: 'tomorrow' };

/** A time near now as the screens say it: "today 19:05", "tomorrow 13:41", "3 January 13:41". */
export function when(at: Date, now = new Date()): string {
  const time = at.toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' });
  const midnight = (date: Date) => new Date(date).setHours(0, 0, 0, 0);
  const days = Math.round((midnight(at) - midnight(now)) / 86_400_000);
  const day = NEAR[days] ?? at.toLocaleDateString('en-GB', { day: 'numeric', month: 'long' });
  return `${day} ${time}`;
}
