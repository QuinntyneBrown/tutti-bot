// Traces to: L2-043
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('follows OS theme preference, persists manual toggle across reload, and displays brand lockup', async ({ page }) => {
  const shell = new ShellPage(page);

  await page.emulateMedia({ colorScheme: 'dark' });
  await page.reload();
  await expect(page.locator('html')).not.toHaveAttribute('data-theme', /.+/);
  const darkBg = await page.evaluate(() => getComputedStyle(document.documentElement).backgroundColor);

  await page.emulateMedia({ colorScheme: 'light' });
  await expect
    .poll(() => page.evaluate(() => getComputedStyle(document.documentElement).backgroundColor))
    .not.toBe(darkBg);

  // Verify the brand lockup renders as role="img" named "Tutti Bot" inside the home link.
  const lockup = page.getByRole('img', { name: 'Tutti Bot' }).first();
  await expect(lockup).toBeVisible();
  await expect(page.getByRole('link', { name: 'Tutti Bot home' })).toBeVisible();

  // Manual toggle overrides OS preference and persists across reload.
  await shell.themeToggle.click();
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');
  await page.reload();
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');

  await expectUsableAtEveryWidth(page, [shell.themeToggle]);
  await expectAccessible(page);
});
