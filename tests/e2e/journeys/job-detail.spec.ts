// Traces to: L2-030
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { JobsPage } from '../pages/jobs-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const MARKUP = '<img src=x onerror="document.title=1"> <b>bold</b>';

test('opening a job shows its output as text', async ({ page, tuttiBot }) => {
  const [bots, chat, jobs] = [new BotsPage(page), new ChatPage(page), new JobsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await tuttiBot.sql(`INSERT INTO settings (key, value) VALUES ('research.containment', '{}')`);
  await tuttiBot.tutti('script', [
    { output: { actions: [{ kind: 'research.run', values: { question: 'A price' }, reason: 'Asked' }], more: false } },
    { output: { summary: MARKUP, findings: [] } },
  ]);
  await chat.send('Hello');

  await jobs.open();
  const research = jobs.rows.filter({ hasText: 'Research: A price' });
  await expect(research).toContainText('Succeeded');
  await research.click();
  await expect(jobs.drawer.getByRole('heading', { level: 2 })).toHaveText('Research: A price');
  await expect(jobs.drawer.locator('header')).toContainText('Succeeded');
  await expect(jobs.result).toContainText('<b>bold</b>');
  await expect(jobs.drawer.locator('img, b')).toHaveCount(0);
  await expect(jobs.fact('Started from')).toHaveText(/^\s*Chat with Scout, today \d\d:\d\d\s*$/);
  await expect(jobs.fact('Job ID')).toHaveText(/^\s*[0-9a-f-]{36}\s*$/);
  await expect(jobs.fact('Time limit')).toHaveText(/30 minutes/);
  await expect(jobs.fact('Stays on')).toHaveText(/This computer only/);
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [jobs.drawer.getByRole('button', { name: 'Close' }), jobs.result]);

  await page.reload();
  await expect(jobs.result).toBeVisible();
  await page.keyboard.press('Escape');
  await expect(jobs.drawer).toBeHidden();
  await expect(page).toHaveURL(/\/jobs$/);
  const thinking = jobs.rows.filter({ hasText: 'Think about' }).last();
  await thinking.click();
  await expect(jobs.drawer).toContainText('The host has used the answer and erased it from here.');
  await expect(jobs.fact('Time limit')).toHaveText(/5 minutes/);
  await expect(jobs.fact('Stays on')).toHaveText(/This computer only/);
  await page.keyboard.press('Escape');
  await expect(thinking).toBeFocused();
});

test('a job that failed twice says so, and a failed load can be tried again', async ({ page, tuttiBot }) => {
  const [bots, chat, jobs] = [new BotsPage(page), new ChatPage(page), new JobsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  const failed = { status: 'Failed', summary: 'The output does not match the schema' };
  await tuttiBot.tutti('script', [failed, failed]);
  await chat.send('Hello');
  await expect(chat.messages.filter({ hasText: 'I couldn’t get a usable answer' })).toBeVisible();

  await page.route(/\/api\/work\/.+/, (route) => route.fulfill({ status: 500 }));
  await jobs.open();
  await jobs.rows.first().click();
  await expect(jobs.drawer.getByRole('alert')).toHaveText(
    'This job didn’t load. The host returned an error. Nothing was changed.',
  );
  await expectAccessible(page);
  await page.unroute(/\/api\/work\/.+/);
  await jobs.drawer.getByRole('button', { name: 'Try again' }).click();
  await expect(jobs.drawer.getByRole('alert')).toHaveText(
    'Failed. The output does not match the schema. It was retried once and failed again, so no action ran.',
  );
  await expect(jobs.result).toHaveCount(0);
  await expectAccessible(page);
});

test('an open job goes from waiting to running, and an unknown job says that nothing is there', async ({
  page,
  tuttiBot,
}) => {
  const [bots, chat, jobs] = [new BotsPage(page), new ChatPage(page), new JobsPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await tuttiBot.tutti('wait', { reason: 'no-computer', message: 'Waiting for a free slot on this computer' });
  await chat.send('Hello');
  await expect(chat.pending).toBeVisible();
  await jobs.open();
  await jobs.rows.click();
  await expect(jobs.fact('Status')).toHaveText(/Waiting for a free slot on this computer/);
  await tuttiBot.tutti('hold');
  await tuttiBot.tutti('wait');
  await expect(jobs.fact('Status')).toHaveText(/Running for less than a minute/);

  await page.goto(new URL('/jobs/00000000-0000-0000-0000-000000000000', page.url()).href);
  await expect(jobs.drawer).toContainText('There’s no job here');
  await expectAccessible(page);
});
