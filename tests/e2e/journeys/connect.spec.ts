// Traces to: L2-027
import { SetupPage } from '../pages/setup-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('connecting shows the client name at every width', async ({ page, tuttiBot }) => {
  const setup = new SetupPage(page);
  await setup.open();
  await expect(setup.step).toHaveText('Step 1 of 4 · Connect Tutti');
  await expectUsableAtEveryWidth(page, [setup.address, setup.token, setup.connectButton]);
  await expectAccessible(page);

  let answer = (): void => undefined;
  const answered = new Promise<void>((resolve) => (answer = resolve));
  await page.route('**/api/settings/engine', async (route) => {
    await answered;
    await route.continue();
  });
  await setup.connect(tuttiBot.tuttiUrl, tuttiBot.tuttiToken);
  await expect(setup.connectButton).toHaveText('Connecting…');
  await expect(setup.address).not.toBeEditable();
  answer();

  await expect(setup.connected).toContainText('Tutti knows this client as “Test client”.');
  await expect(setup.continueButton).toBeFocused();
  await expectUsableAtEveryWidth(page, [setup.connected, setup.continueButton]);
  await expectAccessible(page);

  await setup.token.fill('another');
  await expect(setup.connected).toHaveCount(0);
  await expect(setup.connectButton).toBeVisible();
});

test('a refused connection says why, and a retry needs no address again', async ({ page, tuttiBot }) => {
  const setup = new SetupPage(page);
  await setup.open();

  await setup.connect(tuttiBot.tuttiUrl, '');
  // A blank token asks for the stored one, which the journey's host has.
  await expect(setup.connected).toBeVisible();

  await setup.connect(tuttiBot.tuttiUrl, 'synthetic-wrong');
  await expect(setup.token).toBeFocused();
  await expect(setup.token).toHaveAttribute('aria-invalid', 'true');
  await expect(setup.token).toHaveAccessibleDescription(/Tutti rejected this token \(401\)\. Create a new one\./);
  await expectUsableAtEveryWidth(page, [setup.token, setup.connectButton]);
  await expectAccessible(page);

  await tuttiBot.tutti('stop');
  await setup.token.fill(tuttiBot.tuttiToken);
  await setup.connectButton.click();
  await expect(setup.failure).toHaveText(/Tutti didn’t answer\.\s*Check that Tutti is running, then try again\./);
  await expectAccessible(page);

  await tuttiBot.tutti('start');
  await setup.connectButton.click();
  await expect(setup.connected).toBeVisible();
  await expect(setup.address).toHaveValue(tuttiBot.tuttiUrl);
});
