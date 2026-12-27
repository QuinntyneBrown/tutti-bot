import { test as base, expect } from '@playwright/test';
import { SignInPage } from '../pages/sign-in-page';
import { TuttiBot } from './tutti-bot';

/**
 * Gives each journey its own host and a signed-in page, and fails the journey on a script error or on
 * anything the Content Security Policy blocked.
 */
export const test = base.extend<{ tuttiBot: TuttiBot }>({
  tuttiBot: async ({}, use) => {
    const tuttiBot = await TuttiBot.start();
    await use(tuttiBot);
    await tuttiBot.stop();
  },
  page: async ({ page, tuttiBot }, use) => {
    const faults: string[] = [];
    page.on('pageerror', (error) => faults.push(error.message));
    page.on('console', (message) => {
      if (message.text().includes('Content Security Policy')) faults.push(message.text());
    });
    await page.emulateMedia({ reducedMotion: 'reduce' });
    await new SignInPage(page).open(await tuttiBot.signInLink());
    await expect(page).toHaveURL(`${tuttiBot.url}/bots`);
    await use(page);
    expect(faults).toEqual([]);
  },
});

export { expect };
