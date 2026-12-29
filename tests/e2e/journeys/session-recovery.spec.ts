// Traces to: L2-049
import { expect, test } from '../support/tutti-bot-fixture';

test('recovering an expired sign-in returns the owner to the current screen', async ({
  page,
  tuttiBot,
}) => {
  await page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name: 'Settings', exact: true }).click();
  await page.waitForURL(/\/settings$/);

  // Expire the server session directly and reload a protected API call.
  await tuttiBot.sql('DELETE FROM sessions');
  await page.reload();
  await page.waitForURL(/\/sign-in/);

  const link = await tuttiBot.signInLink();
  await page.goto(link);
  await page.waitForURL(/\/settings$/);
  await expect(page.getByRole('heading', { level: 1 })).toHaveText('Settings');
});
