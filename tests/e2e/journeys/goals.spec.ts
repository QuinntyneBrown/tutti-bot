// Traces to: L2-003
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { GoalsPage } from '../pages/goals-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('goals are added, kept over a restart and refused beyond a limit', async ({ page, tuttiBot }) => {
  const [bots, goals] = [new BotsPage(page), new GoalsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await goals.open(aBot.name);
  await expect(goals.empty).toBeVisible();
  await expectAccessible(page);

  await goals.addGoal.click();
  await goals.title.fill('t'.repeat(101));
  await goals.description.fill('By 31 December, under £430');
  await goals.followUpOn.fill('2026-12-29');
  await goals.save.click();
  await expect(goals.title).toBeFocused();
  await expect(goals.title).toHaveAccessibleDescription('Shorten the title to 100 characters or fewer.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [goals.title, goals.description, goals.status, goals.followUpOn, goals.save]);

  // A save that failed keeps the dialog and its text.
  await goals.title.fill('Renew the insurance');
  await page.route('**/goals', (route) =>
    route.request().method() === 'POST' ? route.fulfill({ status: 500 }) : route.continue(),
  );
  await goals.save.click();
  await expect(goals.refusal).toHaveText('Not saved. Your text is still here. Try again.');
  await page.unroute('**/goals');
  await goals.save.click();

  await expect(goals.dialog).toHaveCount(0);
  await expect(goals.goal('Renew the insurance')).toContainText('By 31 December, under £430 · follow up 29 Dec 2026');
  await expect(goals.goal('Renew the insurance')).toContainText('Active');

  for (let number = 2; number <= 10; number += 1) await goals.add(`Goal ${number}`);
  await goals.addGoal.click();
  await goals.title.fill('Eleventh');
  await goals.save.click();
  await expect(goals.refusal).toHaveText(
    'Scout already has 10 active goals. Pause or finish one before adding another.',
  );
  await goals.status.selectOption('Paused');
  await goals.save.click();
  await expect(goals.goal('Eleventh')).toContainText('Paused');

  await tuttiBot.stopHost();
  await tuttiBot.startHost();
  await page.reload();
  await expect(goals.goals).toHaveCount(11);
  await expect(page.getByText('10 active goals · 1 paused · 0 done')).toBeVisible();
  await expectUsableAtEveryWidth(page, [goals.addGoal, goals.goal('Eleventh')]);
  await expectAccessible(page);
});

test('goals that did not load can be tried again', async ({ page }) => {
  const [bots, goals] = [new BotsPage(page), new GoalsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await page.route('**/goals', (route) =>
    route.request().resourceType() === 'document' ? route.continue() : route.fulfill({ status: 500 }),
  );
  await goals.open(aBot.name);
  await expect(goals.failure).toBeVisible();

  await page.unroute('**/goals');
  await goals.tryAgain.click();
  await expect(goals.empty).toBeVisible();
});
