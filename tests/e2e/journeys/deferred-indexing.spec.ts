// Traces to: L2-021, L2-064
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';

test('delayed indexing shows pending count and clears when the model returns', async ({
  page,
  tuttiBot,
}) => {
  const [bots, shell] = [new BotsPage(page), new ShellPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await page.waitForURL(/\/chat$/);
  const botId = page.url().split('/').at(-2)!;

  await tuttiBot.sql(
    `INSERT INTO memories (id, bot_id, type, text, vector, model, owner_corrected, created_at, updated_at) ` +
      `VALUES ('33333333-3333-3333-3333-333333333333', '${botId}', 'Preference', 'Prefers dark mode', NULL, NULL, 1, '2026-12-28T00:00:00Z', '2026-12-28T00:00:00Z')`,
  );
  await tuttiBot.setEmbedding(false);

  const banner = shell.condition('embedding');
  await expect(banner).toContainText('Memory indexing is delayed');
  await expect(banner).toContainText('1 item waiting');

  await shell.navigate('Health');
  await expect(shell.heading).toHaveText('Health');
  const services = page.getByRole('region', { name: 'Services' });
  await expect(services.getByText('Delayed', { exact: true })).toBeVisible();
  await expect(services.getByText('1 item waiting to be indexed.')).toBeVisible();
  await expectAccessible(page);

  await page.goto(new URL(`/bots/${botId}/memories`, page.url()).href);
  await expect(shell.heading).toHaveText('Memories');
  await expect(page.getByText('Recall is incomplete.')).toBeVisible();
  await expectAccessible(page);

  await tuttiBot.setEmbedding(true);
  await expect(banner).toHaveCount(0);
  await expect(page.getByText('Recall is incomplete.')).toHaveCount(0);

  await shell.navigate('Health');
  await expect(page.getByText('Available')).toBeVisible();
});
