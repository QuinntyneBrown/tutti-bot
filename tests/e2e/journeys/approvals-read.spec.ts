// Traces to: L2-042, L2-044
import { aBot } from '../data/a-bot';
import { anEmail } from '../data/an-email';
import { ApprovalsPage } from '../pages/approvals-page';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { WIDTHS, expectUsableAtEveryWidth } from '../support/viewports';

test('a waiting email request shows recipient, subject and body in full', async ({ page, tuttiBot }) => {
  const bots = new BotsPage(page);
  const chat = new ChatPage(page);
  const approvals = new ApprovalsPage(page);
  await approvals.open();
  await expect(page.getByText('Nothing needs you')).toBeVisible();
  await expectAccessible(page);

  await page.goBack();
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await tuttiBot.propose(
    { kind: 'email.send', values: anEmail, reason: 'The insurance ends on 31 December.' },
    { kind: 'email.send', values: { ...anEmail, subject: 'A second email' }, reason: 'Test' },
  );
  await chat.send('Renew my insurance');
  await expect(chat.message('Renew my insurance')).toBeVisible();

  await approvals.open();
  await expect(approvals.rows).toHaveCount(2);
  await approvals.rows.filter({ hasText: anEmail.subject }).click();

  await expect(approvals.fact('Bot')).toHaveText(aBot.name);
  await expect(approvals.fact('Why')).toHaveText('The insurance ends on 31 December.');
  await expect(approvals.fact('Expires')).toContainText('Expires tomorrow');
  for (const [term, value] of [['To', anEmail.to], ['Subject', anEmail.subject], ['Body', anEmail.body]]) {
    expect((await approvals.fact(term).innerText()).trim()).toBe(value);
  }

  for (const width of WIDTHS) {
    await page.setViewportSize({ width, height: 800 });
    // Nothing of the content is cut off or ends in an ellipsis.
    const cut = await approvals.detail.locator('dd, dd *').evaluateAll((values) =>
      values.filter((v) => v.scrollWidth > v.clientWidth + 1 && getComputedStyle(v).display !== 'inline').length,
    );
    expect(cut, `cut off at ${width} px`).toBe(0);
    const [list, detail] = [(await approvals.list.boundingBox())!, (await approvals.detail.boundingBox())!];
    expect(detail.x > list.x + list.width - 1, `side by side at ${width} px`).toBe(width >= 992);
  }
  await expectUsableAtEveryWidth(page, [approvals.rows.first(), approvals.rows.last()]);
  await expectAccessible(page);
});

test('requests that do not load can be read after Try again', async ({ page }) => {
  const approvals = new ApprovalsPage(page);
  await approvals.failOnce();
  await approvals.open();
  await expect(approvals.failed).toBeVisible();
  await expectAccessible(page);

  await approvals.tryAgain.click();

  await expect(page.getByText('Nothing needs you')).toBeVisible();
});
