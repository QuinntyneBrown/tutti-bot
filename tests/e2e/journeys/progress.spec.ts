// Traces to: L2-014
import { aBot } from '../data/a-bot';
import { anEmail } from '../data/an-email';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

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
