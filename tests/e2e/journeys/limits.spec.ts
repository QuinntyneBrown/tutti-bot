// Traces to: L2-011, L2-012
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { LimitsPage } from '../pages/limits-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('the owner sets the limits of a bot', async ({ page }) => {
  const [bots, limits] = [new BotsPage(page), new LimitsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await limits.open(aBot.name);
  await expect(limits.subtitle).toHaveText('0 of 200 calls used today');
  await expect(limits.number('Steps per wake-up')).toHaveValue('8');
  await expectAccessible(page);

  await limits.number('Calls a day').fill('5000');
  await limits.number('Steps per wake-up').fill('0');
  await limits.number('Check every (minutes)').fill('');
  await limits.save.click();
  await expect(limits.refused).toHaveText('Fix 3 fields. Nothing was saved.');
  await expect(limits.number('Calls a day')).toHaveAccessibleDescription('Enter a number from 0 to 2,000.');
  await expect(limits.number('Calls a day')).toHaveValue('5000');
  await expect(limits.number('Steps per wake-up')).toHaveAccessibleDescription('Enter a number from 1 to 20.');
  await expect(limits.number('Steps per wake-up')).toBeFocused();
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [
    limits.number('Calls a day'),
    limits.number('Queued job is stalled after (min)'),
    limits.discard,
    limits.save,
  ]);

  await limits.discard.click();
  await expect(limits.number('Calls a day')).toHaveValue('200');
  await expect(limits.refused).toBeHidden();
  await limits.number('Calls a day').fill('150');
  await page.route('**/limits', (route) => route.fulfill({ status: 500 }), { times: 1 });
  await limits.save.click();
  await expect(limits.alert).toHaveText('Not saved. The old limits still apply. Try again.');
  await expect(limits.number('Calls a day')).toHaveValue('150');

  await limits.addResearchTime('08:00');
  await page.route('**/research-times', (route) => route.fulfill({ status: 500 }), { times: 1 });
  await limits.save.click();
  await expect(limits.alert).toHaveText('Not all was saved. What you changed is still here. Try again.');
  await limits.save.click();
  await expect(limits.saved).toBeVisible();
  await page.reload();
  await expect(limits.subtitle).toHaveText('0 of 150 calls used today');
  await expect(limits.times).toHaveCount(1);
});

test('the screen says when a bot used all its calls', async ({ page, tuttiBot }) => {
  const [bots, chat, limits] = [new BotsPage(page), new ChatPage(page), new LimitsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await limits.open(aBot.name);
  await limits.number('Calls a day').fill('1');
  await limits.save.click();
  await expect(limits.saved).toBeVisible();

  await tuttiBot.tutti('script', [{ output: { actions: [], more: false } }]);
  await bots.open();
  await bots.chatLink(aBot.name).click();
  await chat.send('Hello');
  await expect.poll(async () => (await tuttiBot.tutti<unknown[]>('jobs')).length).toBe(1);
  await chat.send('And again');
  await bots.open();
  await limits.open(aBot.name);
  await expect(limits.limitReached).toContainText(/reached today’s call limit at \d\d:\d\d\./);
  await expect(limits.subtitle).toContainText('1 of 1 calls used today');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [limits.number('Calls a day'), limits.save]);
});
