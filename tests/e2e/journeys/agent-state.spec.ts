// Traces to: L2-059
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('a signed-out agent shows what Tutti says until it works again', async ({ page, tuttiBot }) => {
  const [bots, chat, shell] = [new BotsPage(page), new ChatPage(page), new ShellPage(page)];
  const banner = shell.condition('agent');
  await tuttiBot.tutti('wait', {
    reason: 'agent-signed-out',
    message: 'Claude Code is signed out on this computer. Sign in to continue.',
  });
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await chat.send('Hello');

  await expect(banner).toContainText(
    'Tutti says: “Claude Code is signed out on this computer. Sign in to continue.” Proactive work is paused. Your messages are saved.',
  );
  await expect(chat.composer).toBeEditable();
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [banner.getByRole('button'), chat.composer]);

  await tuttiBot.tutti('wait');
  await expect(chat.messages).toHaveCount(2);
  await expect(banner).toHaveCount(0);
});

test('a limit goes by its time, also when nothing else changes', async ({ page, tuttiBot }) => {
  const [bots, chat, shell] = [new BotsPage(page), new ChatPage(page), new ShellPage(page)];
  const banner = shell.condition('agent');
  await tuttiBot.tutti('wait', {
    reason: 'agent-limit',
    message: 'Claude Code usage limit reached. Resets at 17:00.',
    until: new Date(Date.now() + 600_000).toISOString(),
  });
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await chat.send('Hello');
  await expect(banner).toContainText('Resets at 17:00.” Proactive work resumes then.');

  await tuttiBot.passTime(660);
  await expect(banner).toHaveCount(0);
});
