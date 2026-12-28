// Traces to: L2-009
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { GoalsPage } from '../pages/goals-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('a goal from outside text stays marked until the owner confirms it', async ({ page, tuttiBot }) => {
  const [bots, goals, shell] = [new BotsPage(page), new GoalsPage(page), new ShellPage(page)];
  const title = 'Compare the new insurance quote';
  await bots.create(aBot.name, aBot.purpose);
  await goals.open(aBot.name);
  await goals.add(title, 'A page asked for it');
  await goals.add('Renew the passport');
  await tuttiBot.sql(`UPDATE goals SET untrusted = 1 WHERE title = '${title}'`);
  await tuttiBot.stopHost();
  await tuttiBot.startHost();
  await page.reload();

  await expect(goals.unconfirmed(title)).toContainText(
    `Unconfirmed. “${title}” was written after reading outside text.`,
  );
  await expect(goals.goal(title)).toContainText('From outside · unconfirmed');
  await expect(goals.unconfirmed('Renew the passport')).toHaveCount(0);
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [goals.unconfirmed(title).getByRole('button'), goals.addGoal]);

  // A confirmation that failed keeps the mark.
  await page.route('**/confirm', (route) => route.fulfill({ status: 500 }));
  await goals.confirm(title);
  await expect(page.getByRole('alert').filter({ hasText: 'Not confirmed.' })).toBeVisible();
  await expect(goals.unconfirmed(title)).toBeVisible();
  await page.unroute('**/confirm');

  await goals.confirm(title);

  await expect(shell.toast('Goal confirmed')).toBeVisible();
  await expect(goals.unconfirmed(title)).toHaveCount(0);
  await expect(goals.goal(title)).toContainText('A page asked for it');
  await expectAccessible(page);
});
