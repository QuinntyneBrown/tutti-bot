// Traces to: L2-003
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { GoalsPage } from '../pages/goals-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('a bot notes its progress and the note shows with its time', async ({ page, tuttiBot }) => {
  const [bots, chat, goals] = [new BotsPage(page), new ChatPage(page), new GoalsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await goals.open(aBot.name);
  const [added] = await Promise.all([
    page.waitForResponse((response) => response.request().method() === 'POST' && response.url().endsWith('/goals')),
    goals.add('Renew the insurance', 'By 31 December'),
  ]);
  const { id: goalId } = await added.json();
  await tuttiBot.tutti('script', [
    {
      output: {
        actions: [{ kind: 'goal.progress', values: { goalId, note: 'The synthetic price is £398.00' }, reason: 'Test' }],
        more: false,
      },
    },
  ]);

  await bots.open();
  await bots.chatLink(aBot.name).click();
  await chat.send('Any news?');
  await bots.open();
  await goals.open(aBot.name);

  await expect(goals.goal('Renew the insurance')).toContainText(
    /Note added today \d\d:\d\d: The synthetic price is £398\.00/,
  );
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [goals.goal('Renew the insurance')]);
});
