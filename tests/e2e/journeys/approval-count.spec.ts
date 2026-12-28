// Traces to: L2-041, L2-067
import { aBot } from '../data/a-bot';
import { anEmail } from '../data/an-email';
import { ApprovalsPage } from '../pages/approvals-page';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const EMAIL = { kind: 'email.send', values: { ...anEmail, subject: 'Renewal' }, reason: 'Test' };

test('a new request raises the count on the bots screen and announces it', async ({ page, tuttiBot }) => {
  const [bots, chat, shell] = [new BotsPage(page), new ChatPage(page), new ShellPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await expect(shell.approvalCount).toBeHidden();
  await tuttiBot.tutti('hold');
  await tuttiBot.propose(EMAIL);
  await chat.send('Do it');
  await expect(chat.message('Do it')).toBeVisible();
  await shell.navigate('Bots');
  await bots.newBot.focus();

  await tuttiBot.tutti('release');

  await expect(shell.approvalCount).toHaveAccessibleName('1 approval waiting');
  await expect(shell.toast('needs your approval')).toContainText('Scout needs your approval');
  await expect(shell.toast('needs your approval')).toContainText('Send an email: Renewal');
  await expect(bots.newBot).toBeFocused();
  await expect(shell.link('Approvals 1 waiting')).toBeVisible();
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [shell.approvalCount]);

  await shell.approvalCount.click();
  await expect(page).toHaveURL(/\/approvals$/);
  await expect(new ApprovalsPage(page).rows).toHaveCount(1);
});

test('the last count stays while the host is down and is read again after', async ({ page, tuttiBot }) => {
  const [bots, chat, shell] = [new BotsPage(page), new ChatPage(page), new ShellPage(page)];
  await tuttiBot.propose(EMAIL);
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await chat.send('Do it');
  await expect(shell.approvalCount).toBeVisible();

  await tuttiBot.stopHost();
  await expect(shell.offlineBanner).toBeVisible({ timeout: 15_000 });
  await expect(shell.approvalCount).toHaveAccessibleName('1 approval waiting');

  await tuttiBot.startHost();
  await tuttiBot.sql("UPDATE approvals SET state = 'Declined'");
  await page.reload();
  await expect(shell.approvalCount).toBeHidden();
});
