// Traces to: L2-041, L2-043, L2-044, L2-059, L2-065
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { SignInPage } from '../pages/sign-in-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const SCREENS = [
  ['Meetings', 'Meetings'],
  ['Approvals', 'Approvals'],
  ['Jobs', 'Jobs'],
  ['Action log', 'Action log'],
  ['Shared records', 'Shared records'],
  ['Channels', 'Channels'],
  ['Policy', 'Policy'],
  ['Settings', 'Settings'],
  ['Health', 'Health'],
  ['Bots', 'Bots'],
];

test('every area opens from the sidebar', async ({ page }) => {
  const shell = new ShellPage(page);

  for (const [link, heading] of SCREENS) {
    await shell.navigate(link);
    await expect(page.getByRole('heading', { level: 1, name: heading })).toBeVisible();
    await expect(shell.link(link)).toHaveAttribute('aria-current', 'page');
  }
  await expectAccessible(page);
});

test('a used link explains itself and a new one signs in', async ({ page, tuttiBot }) => {
  const signIn = new SignInPage(page);
  const link = await tuttiBot.signInLink();
  await signIn.open(link);
  await expect(page).toHaveURL(/\/bots$/);

  await signIn.open(link);

  await expect(signIn.message).toHaveText('That link has been used');
  await expectAccessible(page);
  await signIn.open(await tuttiBot.signInLink());
  await expect(page).toHaveURL(/\/bots$/);
});

test('the chosen theme stays after a reload', async ({ page }) => {
  const shell = new ShellPage(page);
  await page.emulateMedia({ colorScheme: 'dark' });

  await shell.themeToggle.click();
  await expect(page.locator('html')).toHaveAttribute('data-theme', 'light');
  await page.reload();

  await expect(page.locator('html')).toHaveAttribute('data-theme', 'light');
});

test('bots and chat work at every width, by drawer below 992 px', async ({ page }) => {
  const bots = new BotsPage(page);
  const chat = new ChatPage(page);
  const shell = new ShellPage(page);
  const name = 'Scout '.repeat(10).trim();
  const address = `https://example.com/${'a'.repeat(100)}`;

  await bots.create(name, `${aBot.purpose} ${address} `.repeat(13));
  await expectUsableAtEveryWidth(page, [bots.newBot, bots.chatLink(name), shell.themeToggle]);

  await bots.chatLink(name).click();
  await chat.send(address);
  await expect(chat.message(`Scripted reply to: ${address}`)).toBeVisible();
  await chat.composer.fill('x');
  await expectUsableAtEveryWidth(page, [chat.composer, chat.sendButton, shell.themeToggle]);

  await page.setViewportSize({ width: 576, height: 800 });
  await shell.menuButton.click();
  await expect(shell.drawer).toBeVisible();
  await expectAccessible(page);
  await shell.drawer.getByRole('link', { name: 'Health' }).click();
  await expect(shell.drawer).toBeHidden();
  await expect(page.getByRole('heading', { level: 1, name: 'Health' })).toBeVisible();
});
