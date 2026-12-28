// Traces to: L2-024, L2-044
import { ApprovalsPage } from '../pages/approvals-page';
import { expectAccessible } from '../support/accessibility';
import { propose } from '../support/propose';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const id = '6f1f2f0e-7f63-4c0e-9d5e-0a4b6e6f0001';

test('a deletion shows the record and waits for the owner', async ({ page, tuttiBot }) => {
  const approvals = new ApprovalsPage(page);
  await tuttiBot.sql(
    `INSERT INTO contacts (id, name, notes, written_by, source, written_at) VALUES
     ('${id}', 'Priya R.', 'Class teacher', 'owner', 'This app', '2026-12-02T10:00:00.0000000+00:00')`,
  );
  await propose(page, tuttiBot, {
    kind: 'records.delete',
    values: { type: 'contact', id },
    reason: 'Two records have the same phone number.',
  });

  // The answer that proposes it can still be on its way, and the list follows it.
  await approvals.open();
  await approvals.row('Delete a record').click();
  await expect(approvals.fact('Record')).toHaveText('Contact: Priya R.');
  await expect(approvals.fact('Note')).toHaveText('Class teacher');
  await expect(approvals.fact('Written by')).toContainText('You, 2 December');
  await expect(approvals.approve).toHaveText('Approve deletion');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [approvals.approve, approvals.decline]);

  await approvals.approve.click();
  await expect(approvals.rows).toHaveCount(0);
});
