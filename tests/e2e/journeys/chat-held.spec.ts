// Traces to: L2-013
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test.beforeEach(async ({ page }) => {
  const bots = new BotsPage(page);
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
});

test('a paused bot and one at its limit keep the message and say why', async ({ page, tuttiBot }) => {
  const chat = new ChatPage(page);
  await tuttiBot.sql("UPDATE bots SET status = 'Paused'");
  await chat.send('Remind me');
  await expect(chat.message('Remind me')).toBeVisible();
  await expect(chat.reason).toHaveText(
    'Scout is paused. Your message is saved and no reply will follow until you resume.',
  );
  await expectAccessible(page);

  await tuttiBot.sql("UPDATE bots SET status = 'Active', daily_calls = 1");
  await chat.send('One');
  await expect(chat.message('Scripted reply to: One')).toBeVisible();
  await chat.send('Two');
  await expect(chat.reason).toContainText('Scout has used all 1 calls today.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [chat.changeLimit, chat.composer]);

  await tuttiBot.passDay(page);
  await expect(chat.message('Scripted reply to: Two')).toBeVisible();
  await expect(chat.reason).toBeHidden();
});

test('the step limit, an unusable answer and a long message are explained', async ({
  page,
  tuttiBot,
}) => {
  const chat = new ChatPage(page);
  await tuttiBot.sql('UPDATE bots SET steps_per_wake_up = 1');
  await tuttiBot.tutti('script', [{ output: { actions: [], more: true } }]);
  await chat.send('Work it out');
  await expect(chat.reason).toHaveText(
    'Scout stopped after 1 step, the limit for one wake-up. Send a message to continue.',
  );

  await tuttiBot.tutti('script', [{ output: {} }, { output: {} }]);
  await chat.send('Again');
  await expect(chat.reason).toContainText('Scout couldn’t answer.');
  await expect(chat.seeJob).toBeVisible();
  await expectAccessible(page);

  await chat.composer.fill('a'.repeat(4_212));
  await expect(page.getByText('Shorten this to 4,000 characters or fewer. It is 4,212 now.')).toBeVisible();
  await expect(chat.sendButton).toBeDisabled();
  await expectAccessible(page);
});
