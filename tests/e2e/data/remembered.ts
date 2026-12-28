import { type TuttiBot } from '../support/tutti-bot';

/** Puts synthetic memories of the bot in the database, the first the oldest. */
export async function remember(tuttiBot: TuttiBot, bot: string, ...texts: string[]): Promise<void> {
  const from = Date.now() - texts.length * 1_000;
  const rows = texts.map((text, index) => {
    const at = new Date(from + index * 1_000).toISOString().replace('Z', '0000+00:00');
    return `SELECT '${crypto.randomUUID()}', id, 'Preference', '${text}', '${at}', '${at}' FROM bots WHERE name = '${bot}'`;
  });
  await tuttiBot.sql(`INSERT INTO memories (id, bot_id, type, text, created_at, updated_at) ${rows.join(' UNION ALL ')}`);
}
