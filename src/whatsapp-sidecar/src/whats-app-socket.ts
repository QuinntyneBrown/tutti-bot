import { DisconnectReason, type AuthenticationState } from 'baileys';
import { baileysAuth } from './baileys-auth.js';
import { connectToWhatsApp } from './connect-to-whats-app.js';
import type { ConnectionState } from './connection-state.js';
import type { ConnectionStatus } from './connection-status.js';
import type { EncryptedAuthState } from './encrypted-auth-state.js';
import { NotConnectedError } from './not-connected-error.js';
import type { OutboundMessage } from './outbound-message.js';
import type { SidecarEvent } from './sidecar-event.js';
import type { SocketLike } from './socket-like.js';
import { toInbound } from './to-inbound.js';
import type { WhatsAppTransport } from './whats-app-transport.js';

const CODE_LIFE_MS = 60_000;
const LONGEST_DELAY_MS = 5 * 60_000;

/** The Baileys connection. It connects only for an account the owner has linked or asks to link. */
export class WhatsAppSocket implements WhatsAppTransport {
  private readonly connect: (auth: AuthenticationState) => SocketLike;
  private readonly firstDelay: number;
  private current: ConnectionStatus = { state: 'disconnected', since: new Date().toISOString() };
  private report: (event: SidecarEvent) => void = () => {};
  private socket: SocketLike | null = null;
  private retry: NodeJS.Timeout | undefined;
  private delay: number;
  private linked = false;

  constructor(
    private readonly store: EncryptedAuthState,
    options: { connect?: (auth: AuthenticationState) => SocketLike; retryDelayMs?: number } = {},
  ) {
    this.connect = options.connect ?? connectToWhatsApp;
    this.firstDelay = this.delay = options.retryDelayMs ?? 1000;
  }

  async start(report: (event: SidecarEvent) => void): Promise<void> {
    this.report = report;
    const { state } = await baileysAuth(this.store);
    this.linked = Boolean(state.creds.me);
    if (this.linked) await this.open();
  }

  async pair(): Promise<void> {
    if (this.socket) return;
    this.change('pairing');
    await this.open();
  }

  async unpair(): Promise<void> {
    const socket = this.socket;
    this.drop();
    // The phone forgets the link if it can be told; the keys are removed either way.
    await socket?.logout().catch(() => {});
    await this.store.clear();
    this.linked = false;
    this.change('loggedOut');
  }

  async send({ to, text, messageId }: OutboundMessage): Promise<void> {
    if (!this.socket || this.current.state !== 'connected') throw new NotConnectedError();
    await this.socket.sendMessage(`${to.replace(/^\+/, '')}@s.whatsapp.net`, { text }, { messageId });
  }

  status(): ConnectionStatus {
    return this.current;
  }

  async stop(): Promise<void> {
    const socket = this.socket;
    this.drop();
    socket?.end(undefined);
    await this.store.settled();
  }

  private async open(): Promise<void> {
    const { state, saveCreds } = await baileysAuth(this.store);
    const socket = this.connect(state);
    this.socket = socket;
    socket.ev.on('creds.update', () => {
      // A socket that has been dropped must not bring its keys back.
      if (socket === this.socket) void saveCreds().catch(() => this.change('disconnected'));
    });
    socket.ev.on('connection.update', (update) => void this.updated(socket, update));
    socket.ev.on('messages.upsert', ({ type, messages }) => {
      if (type !== 'notify' || socket !== this.socket) return;
      for (const message of messages) {
        const event = toInbound(message);
        if (event) this.report(event);
      }
    });
  }

  private async updated(socket: SocketLike, update: any): Promise<void> {
    if (socket !== this.socket) return;
    if (update.qr) {
      this.report({ type: 'qr', code: update.qr, expiresAt: new Date(Date.now() + CODE_LIFE_MS).toISOString() });
    }
    if (update.connection === 'open') {
      this.delay = this.firstDelay;
      this.linked = true;
      this.change('connected');
    }
    if (update.connection !== 'close') return;
    const reason = update.lastDisconnect?.error?.output?.statusCode;
    this.socket = null;
    if (reason === DisconnectReason.loggedOut) {
      this.change('loggedOut');
      await this.store.clear();
      return;
    }
    // WhatsApp asks for a restart straight after pairing; anything else backs off.
    if (reason === DisconnectReason.restartRequired) this.linked = true;
    else this.change('disconnected');
    // The codes ran out before one was scanned. Only the owner starts pairing again.
    if (!this.linked) return;
    this.retry = setTimeout(
      () => void this.open().catch(() => this.change('disconnected')),
      reason === DisconnectReason.restartRequired ? 0 : this.delay,
    );
    this.delay = Math.min(this.delay * 2, LONGEST_DELAY_MS);
  }

  private drop(): void {
    clearTimeout(this.retry);
    this.socket = null;
  }

  private change(state: ConnectionState): void {
    if (this.current.state === state) return;
    this.current = { state, since: new Date().toISOString() };
    this.report({ type: 'status', state, at: this.current.since });
  }
}
