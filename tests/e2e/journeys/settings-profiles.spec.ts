// Traces to: L2-051
import { SettingsPage } from '../pages/settings-page';
import { SetupPage } from '../pages/setup-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('settings lists both profiles with their instructions at every width', async ({ page, tuttiBot }) => {
  const [settings, setup] = [new SettingsPage(page), new SetupPage(page)];
  await setup.open();
  await setup.connect(tuttiBot.tuttiUrl, tuttiBot.tuttiToken);
  await setup.connected.waitFor();
  await settings.open();

  await expect(settings.tutti).toContainText('Connected');
  await expect(settings.tutti).toContainText('Test client');
  await expect(settings.tutti).toContainText(tuttiBot.tuttiUrl);
  const store = process.platform === 'darwin' ? 'the Keychain'
    : process.platform === 'win32' ? 'Windows Credential Manager' : 'the credential store';
  await expect(settings.tutti).toContainText(`Stored in ${store}`);
  await expect(settings.data).toContainText('Prompts, including recalled memories, go to your AI provider.');
  await expect(settings.data).toContainText(/Acknowledged \d+ \w+ \d{4}/);
  await expect(settings.profile('tutti-bot-think')).toContainText('Checked with the first job');
  await expect(settings.profile('tutti-bot-research')).toContainText('Research off');

  await expect(settings.instructions.first()).toBeHidden();
  await settings.howTo.click();
  await expect(settings.instructions).toHaveCount(4);
  await expect(settings.instructions.nth(0)).toContainText('"tutti-bot-think"');
  await expect(settings.instructions.nth(0)).toContainText('"--tools", "Write"');
  await expect(settings.instructions.nth(2)).toContainText('"WebFetch,WebSearch,Write"');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [settings.howTo, settings.instructions.nth(3), settings.data]);
});

test('settings that did not load can be tried again', async ({ page }) => {
  const settings = new SettingsPage(page);
  await page.route('**/api/settings', (route) => route.fulfill({ status: 500 }));
  await settings.open();

  await expect(settings.failure).toBeVisible();
  await expectAccessible(page);
  await page.unroute('**/api/settings');
  await settings.tryAgain.click();

  await expect(settings.tutti).toBeVisible();
});
