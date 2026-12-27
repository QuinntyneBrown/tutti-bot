export function summarise(seconds) {
  if (seconds.length === 0) return { runs: 0, median: null, worst: null };
  const sorted = [...seconds].sort((a, b) => a - b);
  const middle = Math.floor(sorted.length / 2);
  const median = sorted.length % 2 ? sorted[middle] : (sorted[middle - 1] + sorted[middle]) / 2;
  return { runs: sorted.length, median, worst: sorted.at(-1) };
}

export const seconds = (value) => (value === null || value === undefined ? '-' : value.toFixed(1));
