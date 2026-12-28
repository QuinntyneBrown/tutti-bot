// Traces to: L2-041
import { aBot } from '../data/a-bot';
import { screens } from '../data/screens';
import { BotsPage } from '../pages/bots-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';

test('every screen opens by its own address', async ({ page }) => {
  const shell = new ShellPage(page);
  const bots = new BotsPage(page);
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await page.waitForURL(/\/chat$/);
  const botId = page.url().split('/').at(-2)!;

  for (const [address, heading] of screens) {
    await shell.open(address.replace(':botId', botId).replace(':id', '1').replace(':kind', 'contacts'));
    await expect(shell.heading, address).toHaveText(heading);
  }
});

test('an address with nothing at it says so and leads back', async ({ page }) => {
  const shell = new ShellPage(page);
  await shell.open('/nowhere');

  await expect(shell.heading).toHaveText('Page not found');
  await expectAccessible(page);
  await page.getByRole('link', { name: 'Go to Bots' }).click();

  await expect(shell.heading).toHaveText('Bots');
});

test('a screen shows that it loads, that it failed and that it is empty', async ({ page }) => {
  const bots = new BotsPage(page);
  const read = '**/api/bots';
  let answer = (): void => undefined;
  const asked = new Promise<void>((resolve) => (answer = resolve));
  await page.route(read, async (route) => {
    await asked;
    await route.fulfill({ status: 500 });
  });
  await page.reload();
  await expect(bots.loading).toBeVisible();

  answer();
  await expect(bots.failure).toContainText('Your bots didn’t load');
  await expectAccessible(page);

  await page.unroute(read);
  await bots.failure.getByRole('button', { name: 'Try again' }).click();
  await expect(page.getByText('No bots yet')).toBeVisible();
});
