// Traces to: L2-021
import { aBot } from '../data/a-bot';
import { remember } from '../data/remembered';
import { BotsPage } from '../pages/bots-page';
import { MemoriesPage } from '../pages/memories-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('the owner reads what each bot remembers, 50 at a time', async ({ page, tuttiBot }) => {
  const [bots, memories] = [new BotsPage(page), new MemoriesPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.create('Finch', 'Watches synthetic birds');
  await memories.open();
  await expect(memories.empty).toBeVisible();
  await expectAccessible(page);

  const long = `See ${'unbroken'.repeat(30)}`;
  await remember(tuttiBot, aBot.name, ...Array.from({ length: 50 }, (_, index) => `Synthetic memory ${index + 1}.`), long);
  await remember(tuttiBot, 'Finch', 'Only Finch knows this.');
  await memories.open();
  await memories.bot.selectOption(aBot.name);
  await expect(memories.items).toHaveCount(50);
  await expect(memories.items.first()).toContainText(long);
  await expect(memories.items.first()).toContainText(/From a message that is gone · created \d+ \w+ · updated \d+ \w+/);
  await expect(memories.items.first()).toContainText('preference');
  await expect(memories.range).toHaveText('1–50 of 51');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [memories.bot, memories.next]);

  await memories.next.click();
  await expect(memories.range).toHaveText('51–51 of 51');
  await expect(memories.items).toContainText(['Synthetic memory 1.']);
  await expect(memories.next).toBeFocused();
  await expect(memories.heading).toBeInViewport();

  // Another bot's list starts at its first page and holds nothing of this one.
  await memories.bot.selectOption('Finch');
  await expect(memories.items).toHaveCount(1);
  await expect(memories.items).toContainText('Only Finch knows this.');
  await expect(memories.next).toHaveCount(0);
});

test('memories that did not load can be tried again', async ({ page, tuttiBot }) => {
  const [bots, memories] = [new BotsPage(page), new MemoriesPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await remember(tuttiBot, aBot.name, 'Tea at four.');
  const reads = /\/memories\?page=/;
  let asked = 0;
  await page.route(reads, async (route) => {
    asked++;
    await route.fulfill({ status: 500 });
  });
  await memories.open();
  await expect(memories.failure).toBeVisible();
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [memories.tryAgain]);

  await page.unroute(reads);
  asked = 0;
  await page.route(reads, async (route) => {
    asked++;
    await new Promise((resolve) => setTimeout(resolve, 500));
    await route.continue();
  });
  await memories.tryAgain.dblclick();
  await expect(memories.item('Tea at four.')).toBeVisible();
  expect(asked).toBe(1);
});

test('memories that take long say that they are loading', async ({ page }) => {
  const [bots, memories] = [new BotsPage(page), new MemoriesPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  let answer = (): void => undefined;
  const answered = new Promise<void>((resolve) => (answer = resolve));
  await page.route(/\/memories\?page=/, async (route) => {
    await answered;
    await route.continue();
  });
  await memories.open();
  await expect(memories.loading).toBeVisible();
  await expectAccessible(page);
  answer();
  await expect(memories.empty).toBeVisible();
});
