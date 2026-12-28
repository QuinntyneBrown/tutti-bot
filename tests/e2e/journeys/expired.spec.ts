// Traces to: L2-037
import { anEmail } from '../data/an-email';
import { ApprovalsPage } from '../pages/approvals-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { propose } from '../support/propose';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('an expired request says so and offers no Approve', async ({ context, page, tuttiBot }) => {
  const [approvals, shell] = [new ApprovalsPage(page), new ShellPage(page)];
  await propose(
    page,
    tuttiBot,
    { kind: 'email.send', values: anEmail, reason: 'Test' },
    { kind: 'email.send', values: { ...anEmail, subject: 'Still open' }, reason: 'Test' },
  );
  await approvals.open();
  await approvals.row(anEmail.subject).click();
  await expect(approvals.approve).toBeEnabled();
  // A second tab that hears of no change.
  const other = await context.newPage();
  await other.route('**/api/events', (route) => route.abort());
  await other.goto(page.url());
  const stale = new ApprovalsPage(other);
  await expect(stale.approve).toBeEnabled();
  await page.bringToFront();

  const yesterday = new Date(Date.now() - 86_400_000).toISOString().replace('Z', '0000+00:00');
  await tuttiBot.sql(`UPDATE approvals SET expires_at = '${yesterday}' WHERE content LIKE '%${anEmail.subject}%'`);
  await tuttiBot.passTime(61);

  const row = approvals.row(anEmail.subject);
  await expect(row).toContainText('Expired');
  await expect(row).toContainText('expired yesterday');
  await expect(approvals.summary).toHaveText('1 waiting · requests expire after 24 hours');
  await row.click();
  await expect(approvals.notice).toHaveText(
    /This request expired\. It was older than 24 hours, so nothing ran and it can’t be approved\./,
  );
  await expect(approvals.fact('Expires')).toHaveText(/^Expired yesterday/);
  await expect(approvals.fact('Body')).toContainText(anEmail.body.split('\n')[0]);
  await expect(approvals.approve).toHaveCount(0);
  await expect(approvals.decline).toHaveCount(0);
  await expectUsableAtEveryWidth(page, [row, approvals.notice]);
  await expectAccessible(page);

  await other.bringToFront();
  await stale.approve.click();
  await expect(stale.toast('Nothing was done')).toContainText('This request expired.');
  await expect(stale.notice).toContainText('This request expired.');
  expect(await tuttiBot.executed()).toEqual([]);

  await page.reload();
  await expect(row).toContainText('expired yesterday');
  await expect(approvals.approve).toHaveCount(0);
  await expect(shell.heading).toHaveText('Approvals');
});
