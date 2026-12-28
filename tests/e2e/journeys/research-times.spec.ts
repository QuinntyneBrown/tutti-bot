// Traces to: L2-008
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { LimitsPage } from '../pages/limits-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('a bot looks for news at a research time and reports in the chat', async ({ page, tuttiBot }) => {
  const [bots, chat, limits] = [new BotsPage(page), new ChatPage(page), new LimitsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await limits.open(aBot.name);
  await expect(limits.noTimes).toBeVisible();
  // The test host uses a UTC clock, an hour on, so that the time has not passed today or passes just after midnight.
  const at = new Date(Date.now() + 3_600_000).toISOString().slice(11, 16);
  await limits.addResearchTime(at);
  await limits.save.click();
  await expect(limits.saved).toBeVisible();
  await page.reload();
  await expect(limits.times).toHaveText([new RegExp(at)]);

  await tuttiBot.tutti('script', [
    {
      output: {
        actions: [{ kind: 'message.owner', values: { text: 'The price fell to £398.00' }, reason: 'News' }],
        more: false,
      },
    },
  ]);
  await tuttiBot.passTime(3_700);

  await bots.open();
  await bots.chatLink(aBot.name).click();
  await expect(chat.messages.filter({ hasText: 'The price fell to £398.00' })).toBeVisible({ timeout: 20_000 });
});

test('research times are added, refused, discarded and kept when saving fails', async ({ page }) => {
  const [bots, limits] = [new BotsPage(page), new LimitsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await page.route('**/research-times', (route) => route.fulfill({ status: 500 }));
  await limits.open(aBot.name);
  await expect(limits.alert).toHaveText('Limits didn’t load. The host returned an error. Nothing was changed.');
  await expectAccessible(page);
  await page.unroute('**/research-times');
  await limits.tryAgain.click();

  await limits.addTime.click();
  await expect(limits.newTime).toHaveAccessibleDescription('Enter a time.');
  await limits.addResearchTime('18:00');
  await limits.addResearchTime('08:00');
  await expect(limits.times).toHaveText([/08:00\s*Every day/, /18:00\s*Every day/]);
  await limits.addResearchTime('08:00');
  await expect(limits.newTime).toHaveAccessibleDescription('08:00 is already in the list.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [limits.removeTime('08:00'), limits.addTime, limits.discard, limits.save]);

  await page.route('**/research-times', (route) => route.fulfill({ status: 500 }));
  await limits.save.click();
  await expect(limits.alert).toHaveText('Not saved. The old limits still apply. Try again.');
  await expect(limits.times).toHaveCount(2);
  await page.unroute('**/research-times');
  await limits.removeTime('18:00').click();
  await expect(limits.newTime).toBeFocused();
  await limits.save.click();
  await expect(limits.saved).toBeVisible();

  await limits.removeTime('08:00').click();
  await expect(limits.noTimes).toBeVisible();
  await limits.discard.click();
  await expect(limits.times).toHaveText([/08:00/]);
});
