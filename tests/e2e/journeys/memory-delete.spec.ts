// Traces to: L2-022
import { aBot } from '../data/a-bot';
import { remember } from '../data/remembered';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { MemoriesPage } from '../pages/memories-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const GONE = 'Ana parks at the harbour.';

test('a deleted memory leaves the list after confirmation', async ({ page, tuttiBot }) => {
  const [bots, chat, memories] = [new BotsPage(page), new ChatPage(page), new MemoriesPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await remember(tuttiBot, aBot.name, 'Tea at four.', GONE);
  await memories.open();

  await memories.deleteButton(GONE).click();
  await expect(memories.question).toContainText(`“${GONE}”`);
  await expect(memories.question).toContainText(
    'The chat message it came from stays in the chat. ' +
      'Prompts already sent stay in Tutti’s history and with your AI provider.',
  );
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [memories.keep, memories.confirmDelete]);
  await memories.keep.click();
  await expect(memories.deleteButton(GONE)).toBeFocused();
  await expect(memories.items).toHaveCount(2);

  await page.route('**/memories/*', (route) => route.abort(), { times: 1 });
  await memories.delete(GONE);
  await expect(memories.question.getByRole('alert')).toHaveText('Not deleted. The memory is still there. Try again.');
  await expect(memories.item(GONE)).toHaveCount(1);
  await expectAccessible(page);

  await memories.confirmDelete.click();
  await expect(memories.question).toBeHidden();
  await expect(page.locator('tutti-toast')).toContainText('Memory deleted');
  await expect(page.locator('tutti-toast')).toContainText('It won’t be recalled or extracted again.');
  await expect(memories.items).toHaveCount(1);
  await expect(memories.heading).toBeFocused();

  await bots.open();
  await bots.chatLink(aBot.name).click();
  await chat.send('Where does Ana park?');
  await expect
    .poll(async () => JSON.stringify(await tuttiBot.tutti('jobs')))
    .toContain('Where does Ana park?');
  expect(JSON.stringify(await tuttiBot.tutti('jobs'))).not.toContain('harbour');
});
