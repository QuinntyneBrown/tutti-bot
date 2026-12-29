// Traces to: L2-001, L2-040
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { RecordsPage } from '../pages/records-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';

test('deleting a bot erases it and keeps shared records and redacted log entries', async ({
  page,
  tuttiBot,
}) => {
  const bots = new BotsPage(page);
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await page.waitForURL(/\/chat$/);
  const botId = page.url().split('/').at(-2)!;

  const records = new RecordsPage(page);
  await records.open();
  await records.button('New contact').click();
  await records.field('Name').fill('Ana Example');
  await records.field('Note').fill('Shared contact');
  await records.button('Save').click();
  await expect(records.row('Ana Example')).toBeVisible();
  await tuttiBot.sql(
    `INSERT INTO action_log (bot_id, at, action_id, kind, content, reason, policy_result, outcome, decided_at, proposed_at) ` +
      `VALUES ('${botId}', '2026-12-28T00:00:00Z', '22222222-2222-2222-2222-222222222222', 'message.owner', '{"text":"Private secret"}', 'Private reason', 'Run', 'Done', '2026-12-28T00:00:00Z', '2026-12-28T00:00:00Z')`,
  );

  await page.goto(new URL(`/bots/${botId}/profile`, page.url()).href);
  await page.getByRole('button', { name: 'Delete bot…' }).click();
  const dialog = page.getByRole('dialog', { name: `Delete ${aBot.name}?` });
  await expect(dialog).toBeVisible();
  await expect(dialog).toContainText('Shared records remain');
  await expect(dialog).toContainText('redacted');
  await expectAccessible(page);

  await dialog.getByRole('button', { name: 'Delete bot' }).click();
  await page.waitForURL(/\/bots$/);
  await expect(page.getByText('No bots yet')).toBeVisible();

  await page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name: 'Action log', exact: true }).click();
  await expect(page.getByText('Redacted').first()).toBeVisible();
  await expect(page.getByText('Private secret')).toHaveCount(0);
  await expect(page.getByText('Private reason')).toHaveCount(0);

  await page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name: 'Shared records', exact: true }).click();
  await expect(page.getByText('Ana Example')).toBeVisible();
});
