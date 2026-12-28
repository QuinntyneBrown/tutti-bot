// Traces to: L2-021
import { aBot } from '../data/a-bot';
import { remember } from '../data/remembered';
import { BotsPage } from '../pages/bots-page';
import { MemoriesPage } from '../pages/memories-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const WRONG = 'Ana parks at the harbour.';
const RIGHT = 'Ana parks behind the bakery.';

test('the owner corrects a memory, also after an empty text and a failed save', async ({ page, tuttiBot }) => {
  const [bots, memories] = [new BotsPage(page), new MemoriesPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await remember(tuttiBot, aBot.name, WRONG, 'Tea at four.');
  await memories.open();
  await expectUsableAtEveryWidth(page, [memories.correctButton(WRONG)]);

  await memories.correct(WRONG, '');
  await expect(memories.dialog).toContainText('A memory can’t be empty. To remove it, delete it instead.');
  await expect(memories.text).toBeFocused();
  await expectAccessible(page);

  await page.route('**/memories/*', (route) => route.fulfill({ status: 500 }), { times: 1 });
  await memories.text.fill(RIGHT);
  await memories.save.click();
  await expect(memories.dialog.getByRole('alert')).toHaveText('Not saved. The memory is unchanged. Try again.');
  await expect(memories.text).toHaveValue(RIGHT);
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [memories.text, memories.save]);
  await expect(memories.item(WRONG)).toHaveCount(1);

  await memories.save.click();
  await expect(memories.dialog).toBeHidden();
  await expect(page.locator('tutti-toast')).toContainText('Memory corrected');
  await expect(memories.item(RIGHT)).toContainText('Corrected by you');
  await expect(memories.item(WRONG)).toHaveCount(0);
  await expect(memories.correctButton(RIGHT)).toBeFocused();
  await expect(memories.item('Tea at four.')).not.toContainText('Corrected by you');
  await expectAccessible(page);

  // What was typed and not saved is not offered again.
  await memories.correctButton(RIGHT).click();
  await memories.text.fill('Never saved');
  await memories.dialog.getByRole('button', { name: 'Cancel' }).click();
  await memories.correctButton(RIGHT).click();
  await expect(memories.text).toHaveValue(RIGHT);
});
