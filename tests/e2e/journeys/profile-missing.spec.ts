// Traces to: L2-051
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

interface Job {
  readonly draft: { readonly requiredCapabilities?: string[] };
  readonly status: string;
}

test('a job waiting for a capability raises a banner that leads to the instructions', async ({ page, tuttiBot }) => {
  const [bots, chat, shell] = [new BotsPage(page), new ChatPage(page), new ShellPage(page)];
  await tuttiBot.tutti('wait', {
    reason: 'missing-capabilities',
    message: 'No computer can take this job. None has agent:tutti-bot-think.',
    capabilities: ['agent:tutti-bot-think'],
  });
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await chat.send('Hello');

  await expect(shell.condition('profile')).toContainText(
    'Jobs are waiting: no computer has the agent profile tutti-bot-think. Tutti Bot won’t run them on any other profile.',
  );
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [shell.condition('profile').getByRole('button')]);

  // It waits as it was sent, also after a restart: once, with its requirement.
  await tuttiBot.stopHost();
  await tuttiBot.startHost();
  await page.reload();
  await expect(shell.condition('profile')).toBeVisible();
  const waiting = await tuttiBot.tutti<Job[]>('jobs');
  expect(waiting.map((job) => [job.draft.requiredCapabilities, job.status])).toEqual([[['agent:tutti-bot-think'], 'Queued']]);

  await shell.condition('profile').getByRole('button', { name: 'How to configure it' }).click();
  await expect(shell.heading).toHaveText('Settings');

  await tuttiBot.tutti('wait');
  await expect(shell.condition('profile')).toHaveCount(0);
  await page.goBack();
  await expect(chat.messages).toHaveCount(2);
  expect(await tuttiBot.tutti<Job[]>('jobs')).toHaveLength(1);
});
