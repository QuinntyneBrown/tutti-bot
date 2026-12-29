// Traces to: L2-065, L2-067
import { aBot } from '../data/a-bot';
import { anEmail } from '../data/an-email';
import { remember } from '../data/remembered';
import { ApprovalsPage } from '../pages/approvals-page';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { MemoriesPage } from '../pages/memories-page';
import { expectAccessible } from '../support/accessibility';
import { propose } from '../support/propose';
import { expect, test } from '../support/tutti-bot-fixture';

test('keyboard navigation, dialog focus trap, targets, error linkage, and polite announcements work', async ({
  page,
  tuttiBot,
}) => {
  const bots = new BotsPage(page);
  const chat = new ChatPage(page);
  const memories = new MemoriesPage(page);

  // Check primary pointer target sizes (>= 24x24 CSS px) and visible focus ring.
  await bots.newBot.focus();
  const targetBox = await bots.newBot.boundingBox();
  expect(targetBox).not.toBeNull();
  expect(targetBox!.width).toBeGreaterThanOrEqual(24);
  expect(targetBox!.height).toBeGreaterThanOrEqual(24);

  const focusIndicator = await bots.newBot.evaluate((el) => {
    const style = getComputedStyle(el);
    return style.outlineStyle !== 'none' || style.boxShadow !== 'none';
  });
  expect(focusIndicator).toBe(true);

  // Keyboard open dialog -> invalid submit error linkage -> Escape closes -> focus returns.
  await page.keyboard.press('Enter');
  const dialog = page.getByRole('dialog');
  await expect(dialog).toBeVisible();
  const focusedInside = await dialog.evaluate((d) => d.contains(document.activeElement));
  expect(focusedInside).toBe(true);

  await dialog.getByRole('button', { name: 'Create bot' }).focus();
  await page.keyboard.press('Enter');
  const nameInput = dialog.getByLabel('Name');
  await expect(nameInput).toHaveAttribute('aria-invalid', 'true');
  const errorId = await nameInput.getAttribute('aria-describedby');
  expect(errorId).toBeTruthy();

  await page.keyboard.press('Escape');
  await expect(dialog).toBeHidden();
  await expect(bots.newBot).toBeFocused();

  // Create a bot and send a chat message by keyboard.
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).focus();
  await page.keyboard.press('Enter');
  await chat.composer.focus();
  await chat.composer.fill('Hello by keyboard');
  await chat.sendButton.focus();
  await page.keyboard.press('Enter');
  await expect(chat.message('Hello by keyboard')).toBeVisible();
  await expect(page.locator('[aria-live="polite"]').first()).toBeAttached();
  await expectAccessible(page);

  // Memory dialog focus trap and Escape return.
  await remember(tuttiBot, aBot.name, 'Prefers morning briefs.');
  await memories.open();
  const correctBtn = memories.correctButton('Prefers morning briefs.');
  await correctBtn.focus();
  await page.keyboard.press('Enter');
  await expect(memories.dialog).toBeVisible();
  for (let i = 0; i < 6; i++) {
    await page.keyboard.press('Tab');
    const stillInside = await memories.dialog.evaluate((d) => d.contains(document.activeElement));
    expect(stillInside).toBe(true);
  }
  await page.keyboard.press('Escape');
  await expect(memories.dialog).toBeHidden();
  await expect(correctBtn).toBeFocused();
  await expectAccessible(page);
});

test('approving and declining actions work by keyboard with polite announcements', async ({ page, tuttiBot }) => {
  const approvals = new ApprovalsPage(page);
  await propose(
    page,
    tuttiBot,
    { kind: 'email.send', values: { ...anEmail, subject: 'Keyboard approve' }, reason: 'Check keyboard approve' },
    { kind: 'email.send', values: { ...anEmail, subject: 'Keyboard decline' }, reason: 'Check keyboard decline' },
  );
  await approvals.open();

  await approvals.row('Keyboard approve').focus();
  await page.keyboard.press('Enter');
  await expect(approvals.approve).toBeEnabled();
  await approvals.approve.focus();
  await page.keyboard.press('Enter');
  await expect(approvals.toast('Approved')).toBeVisible();

  await expect(approvals.decline).toBeEnabled();
  await approvals.decline.focus();
  await page.keyboard.press('Enter');
  await expect(approvals.toast('Declined')).toBeVisible();
  await expectAccessible(page);
});
