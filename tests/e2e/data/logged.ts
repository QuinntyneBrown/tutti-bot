import { type TuttiBot } from '../support/tutti-bot';

/** An entry of the action log. Without `bot` it is of one that was deleted. */
export interface Logged {
  readonly bot?: string;
  readonly kind: string;
  readonly values?: object;
  readonly reason?: string;
  readonly policy?: 'Run' | 'Ask';
  readonly decision?: 'Approved' | 'Declined' | 'Expired';
  readonly channel?: 'Ui' | 'WhatsApp';
  readonly outcome: string;
  readonly detail?: string;
}

/** Writes synthetic entries, the first the oldest. */
export async function log(tuttiBot: TuttiBot, ...entries: Logged[]): Promise<void> {
  const text = (value?: string) => (value === undefined ? 'NULL' : `'${value.replaceAll("'", "''")}'`);
  const from = Date.now() - entries.length * 1_000;
  const rows = entries.map((entry, index) => {
    const at = text(new Date(from + index * 1_000).toISOString().replace('Z', '0000+00:00'));
    const bot = entry.bot ? `(SELECT id FROM bots WHERE name = ${text(entry.bot)})` : text(crypto.randomUUID());
    const content = entry.bot ? text(JSON.stringify(entry.values ?? {})) : 'NULL';
    const { kind, reason, policy, decision, channel, outcome, detail } = entry;
    const [kept, decided] = [[kind, reason, policy, decision, channel, outcome, detail].map(text), decision ? at : 'NULL'];
    return `(${bot}, ${content}, ${kept.join(', ')}, ${decided}, ${at}, ${at})`;
  });
  await tuttiBot.sql(
    'INSERT INTO action_log (bot_id, content, kind, reason, policy_result, decision, channel, outcome, detail, decided_at, proposed_at, at) ' +
      `VALUES ${rows.join(', ')}`,
  );
}
