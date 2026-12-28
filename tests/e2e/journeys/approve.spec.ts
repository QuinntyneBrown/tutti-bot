// Traces to: L2-035, L2-036, L2-042
import { anEmail } from '../data/an-email';
import { ApprovalsPage } from '../pages/approvals-page';
import { expectAccessible } from '../support/accessibility';
import { propose } from '../support/propose';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const FIRST = { kind: 'email.send', values: { ...anEmail, subject: 'First' }, reason: 'Test' };
const SECOND = { ...FIRST, values: { ...anEmail, subject: 'Second' } };

test('approving runs once and changed content shows the new request', async ({ page, tuttiBot }) => {
  const approvals = new ApprovalsPage(page);
  await propose(page, tuttiBot, FIRST, SECOND);
  await approvals.open();
  await expect(approvals.summary).toHaveText('2 waiting · requests expire after 24 hours');
  await approvals.row('First').click();
  await expect(approvals.approve).toBeEnabled();
  await expectUsableAtEveryWidth(page, [approvals.approve, approvals.decline]);
  await expectAccessible(page);

  const release = await approvals.holdAnswers();
  await approvals.approve.dblclick();
  await expect(approvals.approving).toBeDisabled();
  await expect(approvals.decline).toBeDisabled();
  await expectAccessible(page);
  release();

  await expect(approvals.toast('Approved')).toBeVisible();
  await expect(approvals.summary).toHaveText('1 waiting · requests expire after 24 hours');
  await expect(approvals.detail).toBeFocused();
  expect(await tuttiBot.executed()).toEqual([
    { kind: 'email.send', values: expect.stringContaining('"First"') },
  ]);

  // The content changes after it is shown. A double click must not approve what was not read.
  await expect(approvals.approve).toBeEnabled();
  await tuttiBot.sql(`UPDATE actions SET "values" = replace("values", '412.60', '431.10') WHERE state = 'Waiting'`);
  await approvals.approve.dblclick();

  await expect(approvals.notice).toHaveText(
    'Nothing was done. Body changed while you were reading. Check this new request.',
  );
  await expect(approvals.fact('Body')).toContainText('£431.10');
  expect(await tuttiBot.executed()).toHaveLength(1);
  await expectAccessible(page);

  await approvals.approve.click();
  await expect(page.getByText('Nothing needs you')).toBeVisible();
  expect((await tuttiBot.executed())[1].values).toContain('431.10');
});

test('an answer that fails keeps the request, and Approve then works', async ({ page, tuttiBot }) => {
  const approvals = new ApprovalsPage(page);
  await propose(page, tuttiBot, FIRST);
  await approvals.open();
  await approvals.failAnswerOnce();

  await approvals.approve.click();
  await expect(approvals.failedAnswer).toBeVisible();
  await expectAccessible(page);
  expect(await tuttiBot.executed()).toHaveLength(0);

  await approvals.approve.click();
  await expect(page.getByText('Nothing needs you')).toBeVisible();
  expect(await tuttiBot.executed()).toHaveLength(1);
});
