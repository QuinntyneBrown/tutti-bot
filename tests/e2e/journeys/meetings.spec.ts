// Traces to: L2-025
import { BotsPage } from '../pages/bots-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('start dialog warns about memory sharing and meetings fit every viewport width', async ({ page }) => {
  await new BotsPage(page).create('Pippa', 'First meeting bot');
  await page.getByRole('link', { name: 'Meetings' }).click();
  await expect(page.getByRole('heading', { name: 'Meetings' })).toBeVisible();

  await page.getByRole('button', { name: 'Start meeting' }).first().click();
  await expect(
    page.getByText('What a bot says during a meeting can carry its private memories to the other bots.'),
  ).toBeVisible();
  await page.getByRole('button', { name: 'Cancel' }).click();

  await expectUsableAtEveryWidth(page, [page.getByRole('heading', { name: 'Meetings' })]);
  await expectAccessible(page);
});
