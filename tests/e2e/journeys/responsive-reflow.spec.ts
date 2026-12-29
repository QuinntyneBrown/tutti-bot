// Traces to: L2-044, L2-066
import { anEmail } from '../data/an-email';
import { ApprovalsPage } from '../pages/approvals-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { propose } from '../support/propose';
import { expect, test } from '../support/tutti-bot-fixture';

const ALL_WIDTHS = [320, 575, 576, 767, 768, 991, 992, 1199, 1200, 2560];
const ROUTES = ['Bots', 'Approvals', 'Jobs', 'Settings', 'Health'];

test('key screens reflow without sideways scroll across all 10 widths and at 200% zoom', async ({ page, tuttiBot }) => {
  const shell = new ShellPage(page);
  const approvals = new ApprovalsPage(page);

  await propose(page, tuttiBot, {
    kind: 'email.send',
    values: { ...anEmail, subject: 'Reflow check' },
    reason: 'Verify two-panel stacking',
  });

  // Check all 10 widths on every primary route.
  for (const link of ROUTES) {
    await page.setViewportSize({ width: 1200, height: 800 });
    if (link === 'Approvals') {
      await approvals.open();
    } else {
      await shell.navigate(link);
    }
    await expect(page.getByRole('heading', { level: 1, name: link })).toBeVisible();

    for (const width of ALL_WIDTHS) {
      await page.setViewportSize({ width, height: 800 });
      const overflow = await page.evaluate(
        () => document.documentElement.scrollWidth - document.documentElement.clientWidth,
      );
      expect(overflow, `${link} overflowed sideways at ${width} px`).toBeLessThanOrEqual(0);
    }
  }

  // On Approvals: >= 992 px shows desktop nav + both list and detail panels.
  await page.setViewportSize({ width: 1200, height: 800 });
  await approvals.open();
  await expect(page.getByRole('navigation', { name: 'Main' })).toBeVisible();
  const listBox = await page.getByRole('list', { name: 'Requests' }).boundingBox();
  const detailBox = await approvals.detail.boundingBox();
  expect(listBox).not.toBeNull();
  expect(detailBox).not.toBeNull();
  expect(detailBox!.x).toBeGreaterThanOrEqual(listBox!.x + listBox!.width - 2);

  // Below 576 px: list and detail panels stack vertically (no side-by-side overflow).
  await page.setViewportSize({ width: 360, height: 800 });
  await expect
    .poll(async () => {
      const narrowList = await page.getByRole('list', { name: 'Requests' }).boundingBox();
      const narrowDetail = await approvals.detail.boundingBox();
      return narrowList && narrowDetail ? narrowDetail.y - (narrowList.y + narrowList.height) : -1;
    })
    .toBeGreaterThanOrEqual(-2);

  // 200% zoom reflow check (640x400 equivalent viewport).
  await page.setViewportSize({ width: 640, height: 400 });
  const zoomOverflow = await page.evaluate(
    () => document.documentElement.scrollWidth - document.documentElement.clientWidth,
  );
  expect(zoomOverflow, 'sideways scroll at 640x400 (200% zoom)').toBeLessThanOrEqual(0);
});

test('health screen uses text with colour status and respects reduced motion', async ({ page }) => {
  await page.emulateMedia({ reducedMotion: 'reduce' });
  await page.getByRole('link', { name: 'Health' }).click();
  await expect(page.getByRole('heading', { level: 1, name: 'Health' })).toBeVisible();
  await expect(page.getByText(/Schema v/)).toBeVisible();

  const statuses = page.locator('tutti-inline-status');
  const count = await statuses.count();
  expect(count).toBeGreaterThanOrEqual(4);
  for (let i = 0; i < count; i++) {
    const text = (await statuses.nth(i).textContent())?.trim() ?? '';
    expect(text.length, `status #${i} must include readable text`).toBeGreaterThan(0);
  }

  const longestFiniteAnimation = await page.evaluate(() => {
    const anims = document
      .getAnimations({ subtree: true })
      .filter((a) => a.effect?.getTiming().iterations !== Infinity);
    return anims.reduce((max, a) => {
      const duration = Number(a.effect?.getTiming().duration ?? 0);
      return Number.isFinite(duration) ? Math.max(max, duration) : max;
    }, 0);
  });
  expect(longestFiniteAnimation).toBeLessThanOrEqual(50);

  await expectAccessible(page);
});
