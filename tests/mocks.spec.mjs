// The mocks in docs/mocks/ open from disk, so these tests read them straight from the repository.
import { test, expect } from '@playwright/test';
import { MockDialog } from './support/mock-dialog.mjs';
import { MockPage } from './support/mock-page.mjs';
import { designStates, manifest, mocks } from './support/mock-set.mjs';
import { MockToasts } from './support/mock-toasts.mjs';

test('every design state has exactly one mock', () => {
  const mocked = mocks.map((mock) => mock.design).filter((design) => !design.startsWith('derived from '));
  expect(mocked.toSorted()).toEqual(designStates().toSorted());
});

for (const screen of manifest.screens) {
  test(`${screen.kind} ${screen.id}: every state loads, fits a phone and has one title`, async ({ page }) => {
    const mock = new MockPage(page);
    await page.setViewportSize({ width: 360, height: 800 });
    for (const { path } of mocks.filter((candidate) => candidate.screen === screen)) {
      await mock.open(path, '?chrome=0');
      await expect(mock.heading, path).toHaveCount(1);
      expect(await mock.overflow(), `${path} scrolls sideways`).toBeLessThanOrEqual(0);
      expect(mock.errors, path).toEqual([]);
    }
  });
}

for (const screen of manifest.screens.filter((candidate) => candidate.kind === 'dialog')) {
  test(`dialog ${screen.id}: focus starts inside, stays inside, and Escape leaves`, async ({ page }) => {
    const mock = new MockPage(page);
    const dialog = new MockDialog(page);
    for (const { path, state } of mocks.filter((candidate) => candidate.screen === screen)) {
      await mock.open(path, '?chrome=0');
      // Chromium applies autofocus at the next rendering frame, which can come after the load event.
      await expect.poll(() => dialog.holdsFocus(), `${path}: focus starts in the dialog`).toBe(true);
      expect(await dialog.reachableBehind(), `${path}: the page behind is inert`).toBe(0);
      const stops = await dialog.stops();
      for (let step = 0; step <= stops; step += 1) {
        await dialog.press('Tab');
        expect(await dialog.holdsFocus(), `${path}: Tab stays in the dialog`).toBe(true);
      }
      await dialog.press('Shift+Tab');
      expect(await dialog.holdsFocus(), `${path}: Shift+Tab stays in the dialog`).toBe(true);
      await dialog.press('Escape');
      if (state === 'busy') await expect(page, `${path}: a busy dialog stays`).toHaveURL(new RegExp(`${state}\\.html`));
      else await expect.poll(() => mock.current(), { message: `${path}: Escape closes` }).not.toBe(path);
    }
  });
}

test('the skip link is the first stop and leads to the content', async ({ page }) => {
  const mock = new MockPage(page);
  await mock.open('pages/bots/default.html', '?chrome=0');
  await page.keyboard.press('Tab');
  await expect(mock.skipLink).toBeFocused();
  await expect(mock.skipLink).toBeInViewport();
  await page.keyboard.press('Enter');
  await expect(mock.main).toBeFocused();
});

test('a new bot is created by keyboard, and Escape returns focus to the opener', async ({ page }) => {
  const mock = new MockPage(page);
  const dialog = new MockDialog(page);
  const toasts = new MockToasts(page);
  await mock.open('pages/bots/default.html');

  await mock.button('New bot').focus();
  await page.keyboard.press('Enter');
  await expect.poll(() => mock.current()).toBe('dialogs/new-bot/default.html');
  await expect(dialog.panel.getByLabel('Name')).toBeFocused();

  await page.keyboard.press('Escape');
  await expect.poll(() => mock.current()).toBe('pages/bots/default.html');
  await expect(mock.button('New bot')).toBeFocused();

  await page.keyboard.press('Enter');
  await dialog.panel.getByLabel('Name').press('Enter');
  await expect.poll(() => mock.current()).toBe('notifications/bots-toast/success.html');
  await expect(toasts.region).toHaveAttribute('aria-live', 'polite');
  await expect(toasts.toasts).toHaveCount(1);
  expect(await toasts.holdsFocus()).toBe(false);

  await toasts.dismiss();
  await expect.poll(() => mock.current()).toBe('pages/bots/default.html');
});

test('an approval request in a toast is announced without taking focus', async ({ page }) => {
  const mock = new MockPage(page);
  const toasts = new MockToasts(page);
  await mock.open('pages/notifications/default.html');
  await mock.button('stacked').press('Enter');
  await expect.poll(() => mock.current()).toBe('notifications/toast/stacked.html');
  await expect(toasts.toasts).toHaveCount(3);
  expect(await toasts.holdsFocus()).toBe(false);
});

test('deleting a bot asks first, with the safe choice focused', async ({ page }) => {
  const mock = new MockPage(page);
  const dialog = new MockDialog(page);
  await mock.open('pages/bot-profile/default.html');
  await mock.button('Delete Pippa…').press('Enter');
  await expect.poll(() => mock.current()).toBe('dialogs/delete-bot/default.html');
  await expect(dialog.panel.getByRole('button', { name: 'Keep Pippa' })).toBeFocused();
  await page.keyboard.press('Enter');
  await expect.poll(() => mock.current()).toBe('pages/bot-profile/default.html');
});

test('a stacked confirmation closes back to its drawer', async ({ page }) => {
  const mock = new MockPage(page);
  const dialog = new MockDialog(page);
  await mock.open('dialogs/job-drawer/default.html');
  await mock.button('Cancel job…').press('Enter');
  await expect.poll(() => mock.current()).toBe('dialogs/cancel-job/default.html');
  await expect(dialog.panel.getByRole('button', { name: 'Keep running' })).toBeFocused();
  await page.keyboard.press('Escape');
  await expect.poll(() => mock.current()).toBe('dialogs/job-drawer/default.html');
});

test('on a phone the navigation opens from the top bar and closes with Escape', async ({ page }) => {
  const mock = new MockPage(page);
  const dialog = new MockDialog(page);
  await page.setViewportSize({ width: 360, height: 800 });
  await mock.open('pages/bots/default.html');
  await mock.menuButton.press('Enter');
  await expect.poll(() => mock.current()).toBe('dialogs/navigation/default.html');
  await expect(dialog.panel.getByRole('link', { name: 'Chat' })).toBeVisible();
  await page.keyboard.press('Escape');
  await expect.poll(() => mock.current()).toBe('pages/bots/default.html');
  await expect(mock.menuButton).toBeFocused();
});

test('the theme follows the address and the button, and the mock bar can be hidden', async ({ page }) => {
  const mock = new MockPage(page);
  await mock.open('pages/bots/default.html', '?theme=light&chrome=0');
  expect(await mock.theme()).toBe('light');
  await expect(mock.mockBar).toBeHidden();
  await mock.themeButton.click();
  expect(await mock.theme()).toBe('dark');
  await mock.button('New bot').click();
  await expect.poll(() => mock.current()).toBe('dialogs/new-bot/default.html');
  expect(await mock.theme()).toBe('dark');
});

test('the gallery links every mock', async ({ page }) => {
  const mock = new MockPage(page);
  await mock.open('index.html');
  const links = await page.locator('.states a').evaluateAll((anchors) => anchors.map((a) => a.getAttribute('href')));
  expect(links.toSorted()).toEqual(mocks.map((candidate) => candidate.path).toSorted());
});
