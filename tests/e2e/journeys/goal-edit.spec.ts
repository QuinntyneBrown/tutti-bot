// Traces to: L2-003
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { GoalsPage } from '../pages/goals-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('goals are edited, moved and deleted, and a failed delete keeps the goal', async ({ page, tuttiBot }) => {
  const [bots, goals, shell] = [new BotsPage(page), new GoalsPage(page), new ShellPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await goals.open(aBot.name);
  for (const title of ['First', 'Second', 'Third']) await goals.add(title);

  await goals.edit('Third', { title: 't'.repeat(101) });
  await expect(goals.title).toHaveAccessibleDescription('Shorten the title to 100 characters or fewer.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [goals.place, goals.delete, goals.save]);
  await page.keyboard.press('Escape');
  await expect(goals.goal('Third').getByRole('button')).toBeFocused();

  await goals.edit('Third', { title: 'Third, edited', status: 'Paused' });
  await expect(goals.goal('Third, edited')).toContainText('Paused');
  await goals.move('Third, edited', 1);
  await expect(goals.goals).toHaveText([/Third, edited/, /First/, /Second/]);

  await page.route('**/goals/*', (route) => route.fulfill({ status: 500 }));
  await goals.remove('First');
  await expect(goals.question.getByRole('alert')).toHaveText('Not deleted. The goal is still here. Try again.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [goals.question.getByRole('button', { name: 'Keep' })]);
  await page.unroute('**/goals/*');
  await goals.question.getByRole('button', { name: 'Delete goal' }).click();

  await expect(goals.goals).toHaveText([/Third, edited/, /Second/]);
  await tuttiBot.stopHost();
  await expect(shell.offlineBanner).toBeVisible({ timeout: 20_000 });
  await expect(goals.addGoal).toBeDisabled();
  await tuttiBot.startHost();
  await page.reload();
  await expect(goals.goals).toHaveText([/Third, edited/, /Second/]);
});
