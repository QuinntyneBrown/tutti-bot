// Traces to: L2-051
import { SettingsPage } from '../pages/settings-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('recording all four checks turns research on', async ({ page, tuttiBot }) => {
  const settings = new SettingsPage(page);
  await settings.open();
  await expectUsableAtEveryWidth(page, [settings.recordCheck]);

  await settings.recordCheck.click();
  await settings.tickChecks(3);
  await settings.recordAsPassed.click();
  await expect(settings.containment.getByRole('alert')).toHaveText('Tick all four checks. Nothing was recorded.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [settings.recordAsPassed]);
  await page.keyboard.press('Escape');

  // A refusal keeps what was ticked, so the same press can be made again.
  await page.route('**/api/settings/containment', (route) => route.fulfill({ status: 500 }));
  await settings.recordContainmentCheck('Codex CLI');
  await expect(settings.containment.getByRole('alert')).toHaveText('The check wasn’t recorded. Research stays off. Try again.');
  await page.unroute('**/api/settings/containment');
  await settings.recordAsPassed.click();

  await expect(settings.containment).toHaveCount(0);
  await expect(settings.profile('tutti-bot-research')).toContainText('Containment check with Codex CLI recorded');
  await expect(settings.profile('tutti-bot-research')).toContainText('Research on');

  await tuttiBot.stopHost();
  await tuttiBot.startHost();
  await page.reload();
  await expect(settings.profile('tutti-bot-research')).toContainText('Research on');
  await expect(settings.recordCheck).toHaveCount(0);
});
