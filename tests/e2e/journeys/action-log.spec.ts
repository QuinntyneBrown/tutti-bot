// Traces to: L2-040
import { aBot } from '../data/a-bot';
import { type Logged, log } from '../data/logged';
import { ActionLogPage } from '../pages/action-log-page';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('the log filters by bot, kind and outcome, 50 a page', async ({ page, tuttiBot }) => {
  const [bots, actions] = [new BotsPage(page), new ActionLogPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.create('Finch', 'Watches synthetic birds');
  await actions.open();
  await expect(actions.empty).toBeVisible();
  await expectAccessible(page);

  const goals = Array.from({ length: 48 }, (): Logged => ({ bot: aBot.name, kind: 'goal.change', policy: 'Ask', outcome: 'Done' }));
  await log(
    tuttiBot,
    ...goals,
    { kind: 'email.send', policy: 'Ask', decision: 'Expired', outcome: 'Expired' },
    { bot: 'Finch', kind: 'calendar.book', outcome: 'Rejected', detail: 'The kind is not registered' },
    { bot: 'Finch', kind: 'email.send', values: { subject: 'unbroken'.repeat(14) }, policy: 'Ask', decision: 'Approved', channel: 'Ui', outcome: 'Done' },
  );
  await actions.open();
  await expect(actions.rows).toHaveCount(50);
  await expect(actions.range).toHaveText('1–50 of 51');
  await expect(actions.rows.first()).toContainText(/Send an email: unbroken.*Finch · today \d\d:\d\d · Ask.*email\.send.*Done/s);
  await expect(actions.row('calendar.book')).toContainText(/Rejected: “calendar\.book” isn’t a known kind.*Rejected before policy.*unknown/s);
  await expect(actions.row('Redacted')).toContainText(/Deleted bot.*Expired/s);
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [actions.bot, actions.kind, actions.outcome, actions.next]);
  await actions.next.click();
  await expect(actions.range).toHaveText('51–51 of 51');
  await expect(actions.next).toBeFocused();

  // Narrowing starts at the first page again.
  await actions.filter({ bot: 'Finch' });
  await expect(actions.rows).toHaveCount(2);
  await actions.filter({ kind: 'email.send', outcome: 'Done' });
  await expect(actions.rows).toHaveCount(1);
  await actions.filter({ outcome: 'Failed' });
  await expect(actions.noMatch).toContainText('No email.send action of Finch has finished as Failed.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [actions.clear, actions.outcome]);
  await actions.clear.click();
  await expect(actions.rows).toHaveCount(50);
  await expect(actions.bot).toHaveValue('');
});

test('what a bot does is in the log at once, and a failed load can be tried again', async ({ page }) => {
  const [bots, chat, actions] = [new BotsPage(page), new ChatPage(page), new ActionLogPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await chat.send('Hello');
  await expect(chat.messages).toHaveCount(2);

  await page.route('**/api/log?*', (route) => route.fulfill({ status: 500 }));
  await actions.open();
  await expect(actions.failure).toBeVisible();
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [actions.tryAgain]);
  await page.unroute('**/api/log?*');
  await actions.tryAgain.click();
  await expect(actions.rows).toHaveCount(1);
  await expect(actions.rows).toContainText(/Send you a message.*Run.*message\.owner.*Done/s);
});
