// Traces to: L2-001, L2-004, L2-041, L2-059
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';

test('a message wakes the bot, which answers, and the chat survives a host restart', async ({
  page,
  tuttiBot,
}) => {
  const bots = new BotsPage(page);
  const chat = new ChatPage(page);
  const shell = new ShellPage(page);

  await expect(page.getByText('No bots yet')).toBeVisible();
  await bots.create(aBot.name, aBot.purpose);
  await expect(bots.row(aBot.name)).toContainText(aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await expect(chat.heading).toHaveText('Chat with Scout');

  await chat.send('Is the test camera cheaper?');
  await expect(chat.message('Is the test camera cheaper?')).toBeVisible();
  await expect(chat.message('Scripted reply to: Is the test camera cheaper?')).toBeVisible();

  await tuttiBot.stopHost();
  await expect(shell.banner('Host not answering')).toBeVisible({ timeout: 11_000 });
  await expect(chat.sendButton).toBeDisabled();

  await tuttiBot.startHost();
  await expect(shell.banner('Host not answering')).toBeHidden();
  await expect(chat.message('Scripted reply to: Is the test camera cheaper?')).toBeVisible();
  await chat.send('And now?');
  await expect(chat.message('Scripted reply to: And now?')).toBeVisible();

  await page.reload();
  await expect(chat.message('Scripted reply to: And now?')).toBeVisible();
  await expectAccessible(page);
});
