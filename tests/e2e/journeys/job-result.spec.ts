// Traces to: L2-005, L2-014, L2-067
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';

const reply = (text: string) => ({
  output: { actions: [{ kind: 'message.owner', values: { text }, reason: 'Test' }], more: false },
});

test('the result of a job lands in the chat that asked and is announced elsewhere', async ({
  page,
  tuttiBot,
}) => {
  const [bots, chat, shell] = [new BotsPage(page), new ChatPage(page), new ShellPage(page)];
  await tuttiBot.sql(`INSERT INTO settings (key, value) VALUES ('research.containment', '{}')`);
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
    reply('It costs 99 EUR today.'),
    reply('Good morning.'),
  ]);
  await tuttiBot.tutti('hold');
  await chat.send('Find a price');
  await expect(chat.pending).toBeVisible();
  await shell.navigate('Bots');
  await bots.newBot.focus();

  await tuttiBot.tutti('release');

  await expect(shell.toast('Job succeeded')).toContainText('Job succeeded');
  await expect(shell.toast('Job succeeded')).toContainText(
    'Research: What does it cost? · posted to your chat with Scout',
  );
  await expect(bots.newBot).toBeFocused();
  await expectAccessible(page);
  await shell.toast('Job succeeded').getByRole('button', { name: 'Open chat' }).click();
  await expect(chat.message('It costs 99 EUR today.')).toBeVisible();

  // In the chat itself a reply needs no notice.
  await chat.send('Hello');
  await expect(chat.message('Good morning.')).toBeVisible();
  await expect(shell.toasts).toHaveCount(0);
});
