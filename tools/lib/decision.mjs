// The synthetic bot decision that every measurement asks for. It holds no personal data.
import { randomUUID } from 'node:crypto';

export const SCHEMA = {
  type: 'object',
  additionalProperties: false,
  required: ['action', 'reason'],
  properties: {
    action: { type: 'string', enum: ['notify_owner', 'research', 'wait'] },
    reason: { type: 'string' },
  },
};

export const PROMPT = 'You are the decision step of a personal bot. This is a synthetic test. '
  + 'Watchlist item "Example Widget": the price was 40 and is now 35. The owner asked to be told when it is 36 or less. '
  + 'Choose one action: notify_owner, research or wait. '
  + 'Answer with one JSON object {"action": "...", "reason": "at most 12 words"}. Do not look anything up.';

/** A cold run starts with text no earlier run sent, so a provider cannot reuse a cached copy of it. */
export const nonce = () => `Run ${randomUUID()}.`;

export function readDecision(value) {
  if (value && typeof value === 'object') return SCHEMA.properties.action.enum.includes(value.action) ? value : null;
  const text = String(value ?? '');
  const json = text.slice(text.indexOf('{'), text.lastIndexOf('}') + 1);
  try { return readDecision(JSON.parse(json)); } catch { return null; }
}
