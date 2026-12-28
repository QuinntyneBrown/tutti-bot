// Traces to: L2-006
import { mkdirSync, mkdtempSync, realpathSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { LimitsPage } from '../pages/limits-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('the owner chooses the folders that a bot watches', async ({ page }) => {
  const place = mkdtempSync(join(realpathSync(tmpdir()), 'tutti-bot-e2e-'));
  const [school, household] = [join(place, 'School'), join(place, 'Household')];
  mkdirSync(school);
  mkdirSync(household);
  const [bots, limits] = [new BotsPage(page), new LimitsPage(page)];
  try {
    await bots.create(aBot.name, aBot.purpose);
    await limits.open(aBot.name);
    await expect(limits.noFolders).toBeVisible();

    await limits.addFolder(join(place, 'Schol'));
    await expect(limits.newFolder).toHaveAccessibleDescription('No folder is at this path. Check the spelling.');
    await expect(limits.newFolder).toHaveValue(join(place, 'Schol'));
    await expectAccessible(page);

    await page.route('**/api/folders/check', (route) => route.abort(), { times: 1 });
    await limits.addFolder(school);
    await expect(limits.newFolder).toHaveAccessibleDescription('The folder wasn’t checked. Try again.');
    await limits.addFolderButton.click();
    // The field takes no other path while one is checked.
    await expect(limits.folders).toHaveText([school]);
    await limits.addFolder(household);
    await expect(limits.folders).toHaveText([household, school]);
    await limits.addFolder(school);
    await expect(limits.newFolder).toHaveAccessibleDescription('This folder is already in the list.');
    await expectAccessible(page);
    await expectUsableAtEveryWidth(page, [limits.removeFolder(school), limits.newFolder, limits.addFolderButton, limits.save]);

    await limits.save.click();
    await expect(limits.saved).toBeVisible();
    await page.reload();
    await expect(limits.folders).toHaveText([household, school]);

    await limits.removeFolder(household).click();
    await expect(limits.newFolder).toBeFocused();
    await limits.discard.click();
    await expect(limits.folders).toHaveCount(2);
    await limits.removeFolder(household).click();
    await limits.save.click();
    await expect(limits.saved).toBeVisible();
    await page.reload();
    await expect(limits.folders).toHaveText([school]);
  } finally {
    rmSync(place, { recursive: true });
  }
});
