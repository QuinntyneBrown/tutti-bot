// Traces to: L2-041, L2-069, L2-070, L2-075
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('health screen shows dependencies, profiles, limits, reply timings and fits every viewport width', async ({
  page,
}) => {
  await page.getByRole('link', { name: 'Health' }).click();
  await expect(page.getByRole('heading', { name: 'Health' })).toBeVisible();
  await expect(page.getByRole('heading', { name: 'Services' })).toBeVisible();

  const services = page.getByRole('region', { name: 'Services' });
  await expect(services.getByText('Database')).toBeVisible();
  await expect(services.getByText('Tutti engine')).toBeVisible();
  await expect(services.getByText('WhatsApp')).toBeVisible();
  await expect(services.getByText('Memory indexing')).toBeVisible();
  await expect(services.getByText('Restricted profiles')).toBeVisible();
  await expect(services.getByText('tutti-bot-think and tutti-bot-research.')).toBeVisible();
  await expect(services.getByText('Daily limits')).toBeVisible();
  await expect(services.getByText('0 / 0 calls today')).toBeVisible();
  await expect(services.getByText(/Checked /).first()).toBeVisible();

  await expect(page.getByRole('heading', { name: 'Reply timings' })).toBeVisible();
  await expect(page.getByText('Unmeasured.')).toBeVisible();

  await expectUsableAtEveryWidth(page, [page.getByRole('heading', { name: 'Health' })]);
  await expectAccessible(page);
});
