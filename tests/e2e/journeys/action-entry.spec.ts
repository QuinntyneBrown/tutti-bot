// Traces to: L2-040
import { aBot } from '../data/a-bot';
import { log } from '../data/logged';
import { ActionLogPage } from '../pages/action-log-page';
import { BotsPage } from '../pages/bots-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const TIME = /^\s*\d{1,2} \w+ \d{4} \d\d:\d\d:\d\d\s*$/;

test('an entry shows reason, decision, channel and times', async ({ page, tuttiBot }) => {
  const actions = new ActionLogPage(page);
  await new BotsPage(page).create(aBot.name, aBot.purpose);
  await log(
    tuttiBot,
    { kind: 'email.send', policy: 'Ask', decision: 'Expired', outcome: 'Expired' },
    {
      bot: aBot.name,
      kind: 'email.send',
      values: { to: 'quotes@shop.example', subject: 'Renewal', body: `<b>${'unbroken'.repeat(20)}</b>` },
      reason: 'The insurance ends soon',
      policy: 'Ask',
      decision: 'Approved',
      channel: 'Ui',
      outcome: 'Done',
    },
  );
  await actions.open();
  await actions.filter({ kind: 'email.send' });

  await actions.open('Renewal');
  await expect(actions.entry.getByRole('heading', { level: 2 })).toHaveText('Send an email: Renewal');
  await expect(actions.entry.locator('header')).toContainText(/email\.send\s*Done/);
  await expect(actions.fact('Bot')).toHaveText(aBot.name);
  await expect(actions.fact('Reason')).toHaveText('The insurance ends soon');
  await expect(actions.fact('Content')).toHaveText(/^To: quotes@shop\.example\nSubject: Renewal\nBody: <b>unbroken/);
  await expect(actions.fact('Policy')).toHaveText('Ask');
  await expect(actions.fact('Your decision')).toHaveText(/^\s*Approved in this app, \d\d:\d\d\s*$/);
  await expect(actions.fact('Proposed')).toHaveText(TIME);
  await expect(actions.fact('Ended')).toHaveText(TIME);
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [actions.entry.getByRole('button', { name: 'Close' }), actions.fact('Ended')]);
  await page.keyboard.press('Escape');
  await expect(actions.entry).toBeHidden();
  await expect(actions.row('Renewal')).toBeFocused();
  await expect(actions.kind).toHaveValue('email.send');

  // Nothing of a deleted bot's action is left but what became of it.
  await actions.open('Redacted');
  await expect(actions.fact('Bot')).toHaveText('Deleted bot');
  await expect(actions.fact('Reason')).toHaveText('Redacted: this bot was deleted.');
  await expect(actions.fact('Content')).toHaveText('Redacted: this bot was deleted.');
  await expect(actions.fact('Your decision')).toHaveText('No answer in time');
  await expectAccessible(page);
});

test('a rejected action says why, and an entry that did not load can be tried again', async ({ page, tuttiBot }) => {
  const actions = new ActionLogPage(page);
  await new BotsPage(page).create(aBot.name, aBot.purpose);
  await log(tuttiBot, { bot: aBot.name, kind: 'calendar.book', outcome: 'Rejected', detail: 'The kind is not registered' });
  await actions.open();
  await page.route(/\/api\/log\/\d+$/, (route) => route.fulfill({ status: 500 }));

  await actions.open('calendar.book');
  await expect(actions.entryFailure).toBeVisible();
  await expectAccessible(page);
  await page.unroute(/\/api\/log\/\d+$/);
  await actions.tryAgain.click();
  await expect(actions.entry.getByRole('heading', { level: 2 })).toHaveText('Rejected: “calendar.book” isn’t a known kind');
  await expect(actions.fact('Policy')).toHaveText('Rejected before policy');
  await expect(actions.fact('Your decision')).toHaveText('Not offered');
  await expect(actions.fact('Why it was rejected')).toHaveText('The kind is not registered');
  await expectAccessible(page);

  await page.goto(new URL('/log/999999', page.url()).href);
  await expect(actions.entry).toContainText('There’s no entry here');
});
