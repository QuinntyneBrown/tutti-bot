import makeWASocket, { type AuthenticationState } from 'baileys';
import { silentLogger } from './silent-logger.js';
import type { SocketLike } from './socket-like.js';

export function connectToWhatsApp(auth: AuthenticationState): SocketLike {
  return makeWASocket({
    auth,
    logger: silentLogger,
    markOnlineOnConnect: false,
    syncFullHistory: false,
  }) as unknown as SocketLike;
}
