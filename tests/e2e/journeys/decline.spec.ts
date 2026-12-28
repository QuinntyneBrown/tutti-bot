// Traces to: L2-035, L2-036
import { anEmail } from '../data/an-email';
import { ApprovalsPage } from '../pages/approvals-page';
import { expectAccessible } from '../support/accessibility';
import { propose } from '../support/propose';
import { expect, test } from '../support/tutti-bot-fixture';

test('a declined request leaves the list and never runs, also from a stale tab', async ({ context, page, tuttiBot }) => {
  const approvals = new ApprovalsPage(page);
  await propose(page, tuttiBot, { kind: 'email.send', values: anEmail, reason: 'Test' });
  await approvals.open();
  await expect(approvals.approve).toBeEnabled();
  // A second tab that hears of no change.
  const other = await context.newPage();
  await other.route('**/api/events', (route) => route.abort());
  await other.goto(page.url());
  const stale = new ApprovalsPage(other);
  await expect(stale.approve).toBeEnabled();

  const release = await approvals.holdAnswers();
  await approvals.decline.click();
  await expect(approvals.declining).toBeDisabled();
  await expectAccessible(page);
  release();
  await expect(approvals.toast('Declined')).toBeVisible();
  await expect(page.getByText('Nothing needs you')).toBeVisible();

  await stale.approve.click();
  await expect(stale.toast('Nothing was done')).toBeVisible();
  expect(await tuttiBot.executed()).toEqual([]);
});
