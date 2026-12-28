// Traces to: L2-030
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { JobsPage } from '../pages/jobs-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth, WIDTHS } from '../support/viewports';

test('a running job changes to done without a reload at every width', async ({ page, tuttiBot }) => {
  const [bots, chat, jobs] = [new BotsPage(page), new ChatPage(page), new JobsPage(page)];
  await jobs.open();
  await expect(jobs.none).toBeVisible();
  await expectAccessible(page);
  await page.getByRole('link', { name: 'Bots' }).first().click();
  await bots.create(aBot.name, aBot.purpose);
  const chatUrl = await bots.chatLink(aBot.name).getAttribute('href');

  for (const width of WIDTHS) {
    await page.setViewportSize({ width, height: 800 });
    await page.goto(new URL(chatUrl!, page.url()).href);
    await tuttiBot.tutti('hold');
    await chat.send(`Hello at ${width}`);
    await expect(chat.pending).toBeVisible();
    await jobs.open();
    const newest = jobs.rows.first();
    await expect(newest).toContainText(/think\s*Think about what to do next\s*Scout · Running for less than a minute\s*Running/);

    await tuttiBot.tutti('release');
    await expect(newest).toContainText(/Scout · Ended today \d\d:\d\d\s*Succeeded\s*\d+s/);
    await expect(newest).toBeInViewport();
  }

  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [jobs.tab('All'), jobs.tab('Unfinished'), jobs.tab('Done'), jobs.rows.last()]);
  await jobs.tab('Unfinished').click();
  await expect(page.getByText('No job is waiting or running.')).toBeVisible();
  await jobs.tab('Done').click();
  await expect(jobs.rows).toHaveCount(WIDTHS.length);
});

test('a waiting job gives Tutti’s reason, and the list is current after a failed load and a lost host', async ({
  page,
  tuttiBot,
}) => {
  const [bots, chat, jobs, shell] = [new BotsPage(page), new ChatPage(page), new JobsPage(page), new ShellPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await tuttiBot.tutti('wait', { reason: 'no-computer', message: 'Waiting for a free slot on this computer' });
  await chat.send('Hello');
  await expect(chat.pending).toBeVisible();

  let answer = (): void => undefined;
  const asked = new Promise<void>((resolve) => (answer = resolve));
  await page.route('**/api/work', async (route) => {
    await asked;
    await route.fulfill({ status: 500 });
  });
  await jobs.open();
  await expect(jobs.loading).toBeVisible();
  answer();
  await expect(jobs.failed).toHaveText('Jobs didn’t load. The host returned an error. Nothing was changed.');
  await expectAccessible(page);
  await page.unroute('**/api/work');
  await jobs.tryAgain.click();
  await expect(jobs.rows).toHaveText([/Scout · Waiting for a free slot on this computer\s*Queued/]);

  await tuttiBot.stopHost();
  await expect(shell.offlineBanner).toBeVisible({ timeout: 11_000 });
  await expect(jobs.rows).toHaveCount(1);
  await tuttiBot.tutti('wait');
  await tuttiBot.startHost();
  await expect(shell.offlineBanner).toBeHidden();
  await expect(jobs.rows).toHaveText([/Succeeded/], { timeout: 15_000 });
});

test('the screen says what was not sent', async ({ page, tuttiBot }) => {
  const [bots, chat, jobs] = [new BotsPage(page), new ChatPage(page), new JobsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await chat.send('Hello');
  await expect(chat.message('Scripted reply to: Hello')).toBeVisible();
  await tuttiBot.tutti('stop');
  await chat.send('Are you there?');
  await expect(chat.reason).toContainText('Tutti isn’t answering');
  await tuttiBot.sql(`UPDATE engine_requests SET state = 'Refused', body = '' WHERE state = 'Succeeded'`);
  await tuttiBot.sql(
    `UPDATE engine_requests SET state = 'Unknown', first_sent_at = strftime('%Y-%m-%dT%H:%M:%f0000+00:00', 'now', '-30 hours') WHERE job_id IS NULL`,
  );

  await jobs.open();
  await expect(jobs.notResent).toHaveText(
    'Nothing is being resent. Tutti’s job list can’t be read, so 1 unsent job waits until it can.',
  );
  await expect(jobs.notSent).toHaveText(
    'Not sent: the job is too large. “Think about what to do next” is over the 128 KiB limit even after shortening. Split the request and ask again.',
  );
  await expect(jobs.rows).toHaveText([/Tutti’s answer was lost\s*Queued/, /Not sent: the job is too large\s*Failed/]);
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [jobs.rows.first(), jobs.tab('Done')]);
});
