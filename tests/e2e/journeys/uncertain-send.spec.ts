// Traces to: L2-029, L2-030
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';

test('an uncertain send older than 7 days can be abandoned or sent again from Jobs', async ({
  page,
  tuttiBot,
}) => {
  const [bots, shell] = [new BotsPage(page), new ShellPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await page.waitForURL(/\/chat$/);
  const botId = page.url().split('/').at(-2)!;

  const abandonId = '44444444-4444-4444-4444-444444444444';
  const resendId = '55555555-5555-5555-5555-555555555555';
  const oldAt = '2026-12-10T00:00:00Z';
  const draft = JSON.stringify({
    kind: 'custom',
    title: 'tutti-bot think old',
    prompt: 'Synthetic old prompt',
    timeLimitSeconds: 300,
    priority: 'normal',
    localOnly: true,
    maxAttempts: 1,
    dedupKey: 'oldkey1',
  }).replace(/'/g, "''");
  await tuttiBot.sql(
    `INSERT INTO engine_requests (id, bot_id, purpose, body, key, state, job_status, first_sent_at, next_try_at, step, attempt, withdrawn, rebuild) ` +
      `VALUES ('${abandonId}', '${botId}', 'Think', '${draft}', 'oldkey1', 'Unknown', 'Queued', '${oldAt}', '2027-01-01T00:00:00Z', 0, 1, 0, 0), ` +
      `('${resendId}', '${botId}', 'Think', '${draft}', 'oldkey2', 'Unknown', 'Queued', '${oldAt}', '2027-01-01T00:00:00Z', 0, 1, 0, 0)`,
  );

  await shell.open(`/jobs/${abandonId}`);
  const drawer = page.getByRole('dialog');
  await expect(drawer).toContainText('Outcome unknown for over 7 days.');
  await expectAccessible(page);
  await drawer.getByRole('button', { name: 'Do not send' }).click();
  await expect(page.getByText('Cancelled without sending')).toBeVisible();

  await shell.open(`/jobs/${resendId}`);
  await expect(drawer).toContainText('Outcome unknown for over 7 days.');
  await drawer.getByRole('button', { name: 'Send again' }).click();
  await expect(page.getByText('Queued a new request')).toBeVisible();
});
