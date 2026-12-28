// Traces to: L2-069
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test.beforeEach(async ({ page, tuttiBot }) => {
  const bots = new BotsPage(page);
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await expect(new ChatPage(page).emptyState).toBeVisible();
  await tuttiBot.fillChat(page.url().split('/').at(-2)!, 10_000);
});

test('a chat of 10,000 messages is usable in two seconds and loads 50', async ({ page }) => {
  const chat = new ChatPage(page);

  const start = Date.now();
  await page.reload({ waitUntil: 'commit' });
  await expect(chat.message('message 10000')).toBeInViewport({ timeout: 2_000 });
  await expect(chat.composer).toBeEditable();
  expect(Date.now() - start).toBeLessThan(2_000);
  await expect(chat.messages).toHaveCount(50);

  expect(await chat.typingDelay('x')).toBeLessThan(100);
  await expect(chat.composer).toHaveValue('x');

  // Scrolling up to the button loads the page before, and what was being read stays in view. A second scroll could
  // come after that page and really move past the message.
  await chat.earlierButton.scrollIntoViewIfNeeded();
  await expect(chat.messages).toHaveCount(100);
  await expect(chat.message('message 9951')).toBeInViewport();
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [chat.composer, chat.sendButton]);
});

test('a failed earlier page keeps the messages and loads once on Try again', async ({ page }) => {
  const chat = new ChatPage(page);
  await page.reload();
  await expect(chat.messages).toHaveCount(50);
  await chat.failEarlierOnce();

  // Coming into view is enough to load; a click would race with the message that takes the button's place.
  await chat.earlierButton.scrollIntoViewIfNeeded();
  await expect(chat.earlierFailed).toBeVisible();
  await expect(chat.messages).toHaveCount(50);

  await chat.tryAgain.click();
  await expect(chat.message('message 9901')).toHaveCount(1);
  await expect(chat.message('message 9951')).toHaveCount(1);
});
