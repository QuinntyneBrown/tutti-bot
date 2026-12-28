// Traces to: L2-030
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { JobsPage } from '../pages/jobs-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('the owner cancels a job after confirming, also after a failed try', async ({ page, tuttiBot }) => {
  const [bots, chat, jobs] = [new BotsPage(page), new ChatPage(page), new JobsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await tuttiBot.tutti('hold');
  await chat.send('Think for a long time');
  await expect(chat.pending).toBeVisible();
  await jobs.open();
  await jobs.rows.click();

  await jobs.cancelButton.click();
  await expect(jobs.question).toContainText('Tutti stops the agent. Anything it has already written stays on disk.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [jobs.keep, jobs.confirmCancel]);
  await jobs.keep.click();
  await expect(jobs.question).toBeHidden();
  await expect(jobs.cancelButton).toBeFocused();
  await expect(jobs.rows).toContainText('Running');

  await page.route('**/cancel', (route) => route.fulfill({ status: 500 }), { times: 1 });
  await jobs.cancel();
  await expect(jobs.question.getByRole('alert')).toHaveText('The job wasn’t cancelled. It is still running. Try again.');
  await expectAccessible(page);

  // The host's word on the end is held back, so that the wait for it shows.
  let tell = (): void => undefined;
  const told = new Promise<void>((resolve) => (tell = resolve));
  await page.route(/\/api\/work/, async (route) => {
    if (route.request().method() === 'GET') await told;
    await route.continue();
  });
  await jobs.confirmCancel.click();
  await expect(jobs.cancelling).toBeFocused();
  await expectAccessible(page);
  tell();
  await expect(page.locator('tutti-toast')).toContainText('Job cancelled');
  await expect(page.locator('tutti-toast')).toContainText('Tutti confirmed it stopped.');
  await expect(jobs.cancelling).toBeHidden();
  await expect(jobs.drawer.getByLabel('About this job')).toBeFocused();
  await expect(jobs.rows).toContainText('Cancelled');
  expect(await tuttiBot.tutti<{ cancelled: boolean }[]>('jobs')).toMatchObject([{ cancelled: true }]);
});
