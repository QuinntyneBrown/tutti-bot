// Traces to: L2-001, L2-002
import { aBot } from '../data/a-bot';
import { BotProfilePage } from '../pages/bot-profile-page';
import { BotsPage } from '../pages/bots-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('a bot is renamed and instructed, and refusals keep the text', async ({ page }) => {
  const [bots, profile] = [new BotsPage(page), new BotProfilePage(page)];
  await bots.create('Finch', 'Keep synthetic photos');
  await bots.create(aBot.name, aBot.purpose);
  await expect(page.getByText('Default policy and limits applied.').first()).toBeVisible();
  await bots.setUpLink(aBot.name).click();
  await expect(profile.heading).toHaveText(aBot.name);
  await expectAccessible(page);

  await profile.agentsFile.fill('a'.repeat(8_024));
  await profile.rename('finch');
  await expect(profile.alert.first()).toContainText('Fix 2 fields. Nothing was saved.');
  await expect(profile.name).toBeFocused();
  await expect(profile.name).toHaveAccessibleDescription('A bot is already called Finch. Choose another name.');
  await expect(profile.agentsFile).toHaveAccessibleDescription(/Shorten the agents file.*8,024 \/ 8,000/);
  await expect(profile.agentsFile).toHaveValue('a'.repeat(8_024));
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [profile.name, profile.purpose, profile.agentsFile, profile.save]);

  // A save that failed is made again with the same press.
  await profile.agentsFile.fill('Write in plain English.');
  await page.route('**/api/bots/*', (route) =>
    route.request().method() === 'PUT' ? route.fulfill({ status: 500 }) : route.continue(),
  );
  await profile.rename('Atlas');
  await expect(profile.alert).toHaveText('Not saved. Your text is still here. Try again.');
  await page.unroute('**/api/bots/*');
  await profile.save.click();

  await expect(profile.saved).toBeVisible();
  await expect(profile.heading).toHaveText('Atlas');
  await page.reload();
  await expect(profile.agentsFile).toHaveValue('Write in plain English.');
  await profile.name.fill('Other');
  await profile.discard.click();
  await expect(profile.name).toHaveValue('Atlas');

  await profile.openTab('Goals');
  await expect(page).toHaveURL(/\/goals$/);
});

test('a bot that is gone says so and leads back', async ({ page }) => {
  const [bots, profile] = [new BotsPage(page), new BotProfilePage(page)];
  await bots.heading.waitFor();
  await page.goto(new URL('/bots/00000000-0000-0000-0000-000000000001/profile', page.url()).href);
  await expect(profile.missing).toBeVisible();
  await expectAccessible(page);

  await page.getByRole('link', { name: 'All bots' }).click();
  await expect(bots.heading).toBeVisible();
});
