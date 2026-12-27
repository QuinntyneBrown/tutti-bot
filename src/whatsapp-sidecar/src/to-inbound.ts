import type { WAMessage } from 'baileys';
import type { SidecarEvent } from './sidecar-event.js';

const number = (jid: string) => `+${jid.split('@')[0].split(':')[0]}`;

/** The protocol's form of a text message; null for anything that is not text. Nothing is judged here. */
export function toInbound({ key, message, messageTimestamp }: WAMessage): SidecarEvent | null {
  const text = message?.conversation ?? message?.extendedTextMessage?.text;
  const chat = key.remoteJid;
  if (!text || !chat || !key.id) return null;
  const group = chat.endsWith('@g.us');
  // Newer accounts are addressed by an opaque "lid"; the alternative identifier then holds the number.
  const direct = chat.endsWith('@lid') && key.remoteJidAlt ? key.remoteJidAlt : chat;
  const sender = group ? (key.participantAlt ?? key.participant ?? chat) : direct;
  return {
    type: 'message',
    id: key.id,
    from: number(sender),
    chat: group ? chat : number(direct),
    fromMe: !!key.fromMe,
    group,
    text,
    at: new Date(messageTimestamp ? Number(messageTimestamp) * 1000 : Date.now()).toISOString(),
  };
}
