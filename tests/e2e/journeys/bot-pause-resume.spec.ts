// Traces to: L2-001, L2-013
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';

test('the owner pauses and resumes a bot from the bots screen', async ({ page }) => {
  const bots = new BotsPage(page);
  await bots.create(aBot.name, aBot.purpose);

  const card = page.locator('section').filter({ has: page.getByRole('heading', { name: aBot.name }) });
  await expect(card.getByText('Active')).toBeVisible();
  await card.getByRole('button', { name: `Pause ${aBot.name}` }).click();
  await expect(card.getByText('Paused')).toBeVisible();
  await expectAccessible(page);

  await bots.chatLink(aBot.name).click();
  const chat = new ChatPage(page);
  await chat.send('Checking while paused');
  await expect(chat.reason).toHaveText(
    `${aBot.name} is paused. Your message is saved and no reply will follow until you resume.`,
  );

  await page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name: 'Bots', exact: true }).click();
  await card.getByRole('button', { name: `Resume ${aBot.name}` }).click();
  await expect(card.getByText('Active')).toBeVisible();
  await expectAccessible(page);
});
