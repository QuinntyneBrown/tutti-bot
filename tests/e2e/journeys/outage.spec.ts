// Traces to: L2-058
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('a stopped Tutti shows one banner on every screen until it answers', async ({ page, tuttiBot }) => {
  const [bots, chat, shell] = [new BotsPage(page), new ChatPage(page), new ShellPage(page)];
  const banner = shell.condition('tutti');
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await expect(chat.emptyState).toBeVisible();
  await expect(banner).toHaveCount(0);

  await tuttiBot.tutti('stop');
  await chat.send('Hello');

  await expect(banner).toContainText('Tutti is stopped. 1 job is kept unsent and will be sent once.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [banner.getByRole('button'), chat.composer]);
  for (const area of ['Bots', 'Approvals', 'Jobs']) {
    await shell.navigate(area);
    await expect(shell.heading).toHaveText(area);
    await expect(banner).toHaveCount(1);
  }
  await banner.getByRole('button', { name: 'Open health' }).click();
  await expect(shell.heading).toHaveText('Health');

  await tuttiBot.tutti('start');
  await tuttiBot.passTime(300);
  await expect(banner).toHaveCount(0);
  expect(await tuttiBot.tutti<unknown[]>('jobs')).toHaveLength(1);
});
