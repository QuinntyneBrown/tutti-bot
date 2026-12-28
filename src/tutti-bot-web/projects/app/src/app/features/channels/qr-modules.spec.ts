// Traces to: L2-046
import { qrModules } from './qr-modules';

describe('qrModules', () => {
  it('is a square with a finder pattern in three corners, larger for a longer text', () => {
    const modules = qrModules('synthetic-pairing-code');
    const last = modules.length - 1;
    expect(modules.every((row) => row.length === modules.length)).toBe(true);
    for (const [row, column] of [
      [0, 0],
      [0, last - 6],
      [last - 6, 0],
    ]) {
      expect(modules[row].slice(column, column + 7)).toEqual(Array(7).fill(true));
      expect(modules[row + 1].slice(column + 1, column + 6)).toEqual(Array(5).fill(false));
    }
    expect(qrModules('x'.repeat(240)).length).toBeGreaterThan(modules.length);
  });
});
