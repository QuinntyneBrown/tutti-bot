// Traces to: L2-014
import { aBot } from '../data/a-bot';
import { anEmail } from '../data/an-email';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const NOTHING = 'Nothing is running or waiting, and nothing ended in the last 24 hours.';

test('asking how it is going lists each job with its state, also with Tutti stopped', async ({
  page,
  tuttiBot,
}) => {
  const [bots, chat, shell] = [new BotsPage(page), new ChatPage(page), new ShellPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await tuttiBot.propose({
    kind: 'email.send',
    values: { ...anEmail, subject: 'Renewal' },
    reason: 'Test',
  });
  await chat.send('Email the broker');
  await expect(shell.approvalCount).toBeVisible();
  await tuttiBot.tutti('wait', {
    reason: 'no-computer',
    message: 'Waiting for a free slot on this computer',
  });
  await chat.send('Anything else?');
  await expect(chat.pending).toBeVisible();

  await chat.send('hows it going');

  await expect(chat.progress).toHaveCount(1);
  await expect(chat.progress.getByRole('listitem')).toHaveText([
    /Think about what to do next\s*Waiting for a free slot on this computer\s*Queued/,
    /Send an email: Renewal\s*Waiting for your approval\s*Blocked/,
  ]);
  await expect(chat.source.last()).toHaveText('from saved job states · no model call');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [chat.progress.getByText('Blocked')]);

  await tuttiBot.tutti('stop');
  await expect(chat.reason).toContainText('Tutti isn’t answering');
  await chat.send('How’s it going?');
  await expect(chat.source.last()).toHaveText(
    /^from saved job states · no model call · Tutti is stopped, read at \d\d:\d\d$/,
  );
  await expectAccessible(page);
});

test('the progress button lists jobs without a model call and announces the answer', async ({
  page,
  tuttiBot,
}) => {
  const [bots, chat, shell] = [new BotsPage(page), new ChatPage(page), new ShellPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await chat.progressButton.click();
  await expect(chat.message(NOTHING)).toBeVisible();
  await expect(chat.live).toHaveAttribute('aria-live', 'polite');

  await tuttiBot.tutti('wait', {
    reason: 'no-computer',
    message: 'Waiting for a free slot on this computer',
  });
  await chat.send('Compare the quotes');
  await expect(chat.replyStatus).toHaveText(
    /^Still waiting in Tutti’s queue since \d\d:\d\d: “Waiting for a free slot on this computer”$/,
  );
  await tuttiBot.tutti('wait', { reason: 'all-busy', message: 'Every computer is busy' });
  await expect(chat.replyStatus).toContainText('“Every computer is busy”');
  const jobs = (await tuttiBot.tutti<unknown[]>('jobs')).length;

  await chat.progressButton.focus();
  await page.keyboard.press('Enter');

  await expect(chat.progress).toHaveCount(1);
  await expect(chat.progressButton).toBeFocused();
  expect(await tuttiBot.tutti<unknown[]>('jobs')).toHaveLength(jobs);
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [chat.progressButton]);

  await tuttiBot.stopHost();
  await expect(shell.banner('Host not answering')).toBeVisible({ timeout: 15_000 });
  await expect(chat.progressButton).toBeDisabled();
  await tuttiBot.startHost();
  await expect(chat.progressButton).toBeEnabled({ timeout: 15_000 });
  await chat.progressButton.click();
  await expect(chat.progress).toHaveCount(2);
});

test('a progress question that fails can be asked again', async ({ page }) => {
  const [bots, chat] = [new BotsPage(page), new ChatPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await chat.failProgressOnce();
  await chat.progressButton.click();
  await expect(page.getByRole('alert')).toContainText('The progress wasn’t read. Try again.');

  await chat.progressButton.click();
  await expect(chat.message(NOTHING)).toBeVisible();
  await expect(page.getByRole('alert')).toBeHidden();
});
