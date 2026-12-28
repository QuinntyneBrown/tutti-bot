// Traces to: L2-070, L2-075
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('health screen shows dependencies, reply timings and fits every viewport width', async ({ page }) => {
  await page.getByRole('link', { name: 'Health' }).click();
  await expect(page.getByRole('heading', { name: 'Health' })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Services' })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Reply timings' })).toBeVisible();
  await expect(page.getByText('Unmeasured.')).toBeVisible();

  await expectUsableAtEveryWidth(page, [page.getByRole('heading', { name: 'Health' })]);
  await expectAccessible(page);
});
