// Traces to: L2-041, L2-049
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { SignInPage } from '../pages/sign-in-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('a stopped host is reported within 10 s and the screen recovers', async ({ page, tuttiBot }) => {
  const [bots, chat, shell] = [new BotsPage(page), new ChatPage(page), new ShellPage(page)];
  await bots.create(aBot.name, aBot.purpose);

  await tuttiBot.stopHost();
  await expect(shell.offlineBanner).toBeVisible({ timeout: 11_000 });

  await expect(shell.offlineBanner).toHaveText(/What you see was read at \d\d:\d\d\./);
  await expect(bots.chatLink(aBot.name)).toBeVisible();
  await expect(bots.newBot).toBeDisabled();
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [bots.chatLink(aBot.name), shell.themeToggle]);

  // The page hears of the host only after its data changed.
  let changed = (): void => undefined;
  const change = new Promise<void>((resolve) => (changed = resolve));
  await page.route('**/api/events', async (route) => {
    await change;
    await route.continue();
  });
  await tuttiBot.startHost();
  await tuttiBot.sql(`UPDATE bots SET name = 'Finch'`);
  changed();

  await expect(shell.offlineBanner).toBeHidden({ timeout: 15_000 });
  await expect(bots.chatLink('Finch')).toBeVisible();
  await expect(bots.newBot).toBeEnabled();

  await bots.chatLink('Finch').click();
  await chat.composer.fill('Not sent yet');
  await tuttiBot.stopHost();
  await expect(shell.offlineBanner).toBeVisible({ timeout: 11_000 });
  await expect(chat.composer).toBeDisabled();
  await expect(chat.composer).toHaveAccessibleDescription(/You can send again when the host is back\./);
  await expectAccessible(page);
  await tuttiBot.startHost();
  await expect(chat.composer).toBeEnabled({ timeout: 15_000 });
  await expect(chat.composer).toHaveValue('Not sent yet');
});

test('the sign-in screen says what is wrong and fits every width', async ({ page, tuttiBot }) => {
  const signIn = new SignInPage(page);
  const late = await tuttiBot.signInLink();
  await tuttiBot.passTime(61);
  await signIn.open(late);
  await expect(signIn.message).toHaveText('That link has expired');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [signIn.command]);

  await tuttiBot.stopHost();
  await expect(signIn.message).toHaveText('Tutti Bot isn’t running', { timeout: 10_000 });
  await expect(signIn.command).toHaveCount(0);
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [signIn.tryAgain]);

  await tuttiBot.startHost();
  await signIn.tryAgain.click();
  await expect(signIn.command).toBeVisible();
});
