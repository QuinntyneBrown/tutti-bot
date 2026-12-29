// Traces to: L2-027
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('replacing a rejected Tutti token in Settings resumes waiting work', async ({
  page,
  tuttiBot,
}) => {
  const [bots, chat, shell] = [new BotsPage(page), new ChatPage(page), new ShellPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();

  await tuttiBot.tutti('fault', { kind: 'status', status: 401 });
  await chat.send('Wait for new token');

  const banner = shell.condition('tutti');
  await expect(banner).toContainText(/token/i);
  await shell.navigate('Settings');
  await expect(shell.heading).toHaveText('Settings');
  await expect(page.getByText('Token rejected')).toBeVisible();

  const replaceButton = page.getByRole('region', { name: 'Tutti' }).getByRole('button', { name: 'Replace token' });
  await expectUsableAtEveryWidth(page, [replaceButton]);
  await expectAccessible(page);

  await replaceButton.click();
  const dialog = page.getByRole('dialog', { name: 'Replace Tutti token' });
  const tokenField = dialog.getByLabel('Client token');
  await expect(dialog).toBeVisible();
  await expectAccessible(page);

  await tokenField.fill('synthetic-wrong-token');
  await dialog.getByRole('button', { name: 'Save token' }).click();
  await expect(tokenField).toHaveAttribute('aria-invalid', 'true');
  await expect(dialog).toContainText('Tutti rejected this token (401)');

  await tokenField.fill(tuttiBot.tuttiToken);
  await dialog.getByRole('button', { name: 'Save token' }).click();
  await expect(dialog).toBeHidden();
  await expect(page.getByText('Connected')).toBeVisible();
  await expect(banner).toHaveCount(0);

  await tuttiBot.passTime(10);
  await expect.poll(async () => (await tuttiBot.tutti<unknown[]>('jobs')).length).toBeGreaterThan(0);
});
