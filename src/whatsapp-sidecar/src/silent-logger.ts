import type { ILogger } from 'baileys/lib/Utils/logger.js';

/** Baileys logs message contents at its lower levels, so it logs nothing. */
export const silentLogger: ILogger = {
  level: 'silent',
  child: () => silentLogger,
  trace: () => {},
  debug: () => {},
  info: () => {},
  warn: () => {},
  error: () => {},
};
