// Traces to: L2-038
import { anEmail } from '../data/an-email';
import { ApprovalsPage } from '../pages/approvals-page';
import { expectAccessible } from '../support/accessibility';
import { propose } from '../support/propose';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('an unclear send is asked for again, and only that sends nothing', async ({ page, tuttiBot }) => {
  const approvals = new ApprovalsPage(page);
  const { retry } = approvals;
  await propose(page, tuttiBot, { kind: 'email.send', values: anEmail, reason: 'Test' });
  await approvals.open();
  await approvals.approve.click();
  await expect.poll(async () => (await tuttiBot.executed()).length).toBe(1);
  // How a mail server that never answers leaves it (UnclearOutcomeTests).
  const now = new Date().toISOString().replace('Z', '0000+00:00');
  await tuttiBot.sql(`UPDATE actions SET state = 'Failed', ended_at = '${now}' WHERE kind = 'email.send'`);
  await tuttiBot.sql(
    "INSERT INTO outside_attempts SELECT id, bot_id, ended_at, ended_at, 'Unclear' FROM actions WHERE kind = 'email.send'",
  );
  await approvals.open();

  await expect(approvals.row(anEmail.subject)).toContainText('outcome unclear, tried today');
  await expect(approvals.failedSend).toContainText('It won’t be sent again by itself.');
  await expect(approvals.fact('Body')).toContainText(anEmail.body.split('\n')[0]);
  await expect(approvals.approve).toHaveCount(0);
  await expectUsableAtEveryWidth(page, [approvals.failedSend, approvals.trySendAgain]);
  await expectAccessible(page);

  await approvals.trySendAgain.click();
  await expect(retry.dialog).toContainText(anEmail.to);
  await expect(retry.cancel).toBeFocused();
  await expectUsableAtEveryWidth(page, [retry.cancel, retry.confirm]);
  await expectAccessible(page);
  await retry.cancel.click();
  await expect(retry.dialog).toHaveCount(0);
  await expect(approvals.trySendAgain).toBeFocused();

  await approvals.trySendAgain.click();
  const release = await approvals.failRetryOnce();
  await retry.confirm.click();
  await expect(retry.busy).toBeVisible();
  release();
  await expect(retry.dialog).toContainText('No new request was made. Nothing was sent. Try again.');
  await retry.confirm.click();

  await expect(retry.dialog).toHaveCount(0);
  await expect(approvals.approve).toBeEnabled();
  await expect(approvals.rows).toHaveCount(1);
  await expect(approvals.detail).toBeFocused();
  expect(await tuttiBot.executed()).toHaveLength(1);
  await approvals.approve.click();
  await expect.poll(async () => (await tuttiBot.executed()).length).toBe(2);
});
