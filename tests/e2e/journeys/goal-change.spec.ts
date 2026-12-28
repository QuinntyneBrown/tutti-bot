// Traces to: L2-003, L2-036
import { aBot } from '../data/a-bot';
import { ApprovalsPage } from '../pages/approvals-page';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { GoalsPage } from '../pages/goals-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('a goal the bot wants to change stays until the owner approves', async ({ page, tuttiBot }) => {
  const [bots, chat, goals, approvals] = [
    new BotsPage(page),
    new ChatPage(page),
    new GoalsPage(page),
    new ApprovalsPage(page),
  ];
  await bots.create(aBot.name, aBot.purpose);
  await goals.open(aBot.name);
  const goalId = await goals.add('Renew the insurance', 'By 31 December');
  const change = (title: string) =>
    tuttiBot.tutti('script', [
      {
        output: {
          actions: [{ kind: 'goal.change', values: { goalId, title }, reason: 'You asked me to' }],
          more: false,
        },
      },
    ]);

  await change('Renew the car insurance');
  await bots.open();
  await bots.chatLink(aBot.name).click();
  await chat.send('Rename it');
  await bots.open();
  await goals.open(aBot.name);
  await expect(goals.changeWaiting).toHaveText(
    'Scout wants to change “Renew the insurance”. The goal stays as it is until you approve.',
  );
  await expect(goals.goal('Renew the insurance')).toBeVisible();
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [goals.review]);

  await goals.review.click();
  await expect(approvals.fact('Now')).toContainText('Title: Renew the insurance');
  await expect(approvals.fact('Title')).toHaveText('Renew the car insurance');
  await expectAccessible(page);
  await approvals.approve.click();
  await expect(approvals.rows).toHaveCount(0);
  await bots.open();
  await goals.open(aBot.name);
  await expect(goals.goal('Renew the car insurance')).toBeVisible();
  await expect(goals.changeWaiting).toBeHidden();
});
