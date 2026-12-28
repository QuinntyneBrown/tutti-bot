// Traces to: L2-045
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChannelsPage } from '../pages/channels-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const NEWS = 'It costs 99 EUR today.';

test('an undelivered reply says so and stays visible', async ({ page, tuttiBot }) => {
  const [bots, chat, channels] = [new BotsPage(page), new ChatPage(page), new ChannelsPage(page)];
  const shell = new ShellPage(page);
  await tuttiBot.sql(
    `INSERT INTO settings (key, value) VALUES ('research.containment', '{}'), ('channels.notices', 'whatsapp')`,
  );
  await channels.open();
  await channels.startPairing('+44 7700 900456');
  await expect(channels.code).toBeVisible();
  await tuttiBot.whatsApp('disconnect');
  await expect(channels.newCode).toBeVisible();
  await bots.open();
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await tuttiBot.tutti('script', [
    {
      output: {
        actions: [{ kind: 'research.run', values: { question: 'What does it cost?' }, reason: 'Test' }],
        more: false,
      },
    },
    { output: { summary: 'It costs 99 EUR', findings: [] } },
    { output: { actions: [{ kind: 'message.owner', values: { text: NEWS }, reason: 'Test' }], more: false } },
  ]);
  await chat.send('Find a price');

  await expect(chat.message(NEWS)).toContainText('WhatsApp');
  await expect(chat.undelivered(NEWS)).toContainText('Not delivered to WhatsApp. It stays here.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [chat.deliverAgain(NEWS)]);

  // It fails again while WhatsApp is still away.
  const failedAgain = page.waitForResponse(
    async (answer) =>
      answer.url().endsWith('/messages') && (await answer.json()).items.at(-1).delivery.state === 'Failed',
  );
  await chat.deliverAgain(NEWS).click();
  await failedAgain;
  await expect(chat.undelivered(NEWS)).toContainText('Not delivered to WhatsApp.');
  expect((await tuttiBot.whatsApp()).sent).toEqual([]);

  await tuttiBot.whatsApp('connect');
  await chat.deliverAgain(NEWS).dblclick();
  await expect(chat.undelivered(NEWS)).toHaveCount(0);
  await expect(chat.message(NEWS)).toBeFocused();
  await expect.poll(async () => (await tuttiBot.whatsApp()).sent.map(({ text }) => text)).toEqual([`Scout: ${NEWS}`]);

  // Elsewhere what the host says of a failure is announced.
  await shell.navigate('Health');
  await tuttiBot.say(aBot.name, 'StalledJob', 'A synthetic job looks stalled.');
  await expect(shell.toast('A job looks stalled')).toContainText('A synthetic job looks stalled.');
  await expectAccessible(page);
  await shell.toast('A job looks stalled').getByRole('button', { name: 'See job' }).click();
  await expect(shell.heading).toHaveText('Jobs');
});
