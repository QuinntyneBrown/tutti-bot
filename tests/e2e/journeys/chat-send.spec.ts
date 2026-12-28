// Traces to: L2-013, L2-069
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const HTML = '<script>document.title = "ran"</script><b>bold</b>';

test.beforeEach(async ({ page }) => {
  const bots = new BotsPage(page);
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
});

test('a sent message shows as saving within a second and its HTML stays text', async ({ page }) => {
  const chat = new ChatPage(page);
  await expect(chat.emptyState).toBeVisible();
  const answer = await chat.holdSending();

  await chat.send(HTML);
  await expect(chat.message(HTML)).toBeVisible({ timeout: 1_000 });
  await expect(chat.saving).toHaveText('Saving…');
  await expect(chat.sendButton).toBeDisabled();
  await expectAccessible(page);

  answer('continue');
  await expect(chat.saving).toBeHidden();
  await expect(chat.message(`Scripted reply to: ${HTML}`)).toBeVisible();
  await expect(chat.message(HTML)).toHaveCount(1);
  expect(await page.title()).not.toBe('ran');
  await chat.composer.fill('x');
  await expectUsableAtEveryWidth(page, [chat.composer, chat.sendButton]);
});

test('a failed send keeps the text and sends it again once', async ({ page }) => {
  const chat = new ChatPage(page);
  const answer = await chat.holdSending();
  await chat.send('Keep me');
  answer('abort');

  await expect(page.getByRole('alert')).toContainText('Not sent.');
  await expect(chat.composer).toHaveValue('Keep me');
  await expect(chat.message('Keep me')).toBeHidden();

  await chat.sendButton.click();
  await expect(chat.message('Scripted reply to: Keep me')).toBeVisible();
  await expect(chat.message('Keep me')).toHaveCount(1);
  await expect(chat.composer).toHaveValue('');
});
