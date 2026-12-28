// Traces to: L2-026
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { WatchlistPage } from '../pages/watchlist-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const jacket = 'Waterproof jacket, size M';

test('the owner adds an item, keeps what was typed after a refusal, and stops watching', async ({ page }) => {
  const [bots, watchlist] = [new BotsPage(page), new WatchlistPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await watchlist.open();

  await watchlist.add.click();
  await expect(watchlist.description).toBeFocused();
  await watchlist.description.fill(jacket);
  await watchlist.url.fill('peakstore/jacket');
  await watchlist.target.fill('-5');
  await watchlist.save.click();
  await expect(watchlist.url).toBeFocused();
  await expect(watchlist.url).toHaveAccessibleDescription('Enter a full address starting with https://');
  await expect(watchlist.target).toHaveAccessibleDescription('Enter a price above 0, or leave it empty.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [
    watchlist.description,
    watchlist.url,
    watchlist.interval,
    watchlist.currency,
    watchlist.target,
    watchlist.save,
  ]);

  await watchlist.url.fill('https://peakstore.example/jacket-m');
  await watchlist.target.fill('60.00');
  await page.route('**/watchlist', (route) => route.abort(), { times: 1 });
  await watchlist.save.click();
  await expect(watchlist.refusal).toHaveText('Not added. Your entries are still here. Try again.');
  await expect(watchlist.description).toHaveValue(jacket);
  await watchlist.save.click();
  await expect(watchlist.dialog).toHaveCount(0);
  await expect(watchlist.toast('Added to the watchlist')).toContainText('First check today');
  await expect(watchlist.items).toHaveCount(1);
  await watchlist.item(jacket).click();
  await expect(watchlist.fact(jacket, 'Target')).toHaveText('£60.00');
  await page.keyboard.press('Escape');

  await watchlist.askToStop(jacket);
  await expect(watchlist.question).toContainText(`“${jacket}” and its saved prices are removed from Scout’s watchlist.`);
  await expect(watchlist.keep).toBeFocused();
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [watchlist.keep, watchlist.stop]);
  await watchlist.keep.click();
  await expect(watchlist.question).toHaveCount(0);
  await page.keyboard.press('Escape');

  await watchlist.askToStop(jacket);
  await page.route('**/watchlist/*', (route) => route.abort(), { times: 1 });
  await watchlist.stop.click();
  await expect(watchlist.question).toContainText('The item wasn’t removed. Scout is still watching it. Try again.');
  await watchlist.stop.click();
  await expect(watchlist.toast('Stopped watching')).toBeVisible();
  await expect(watchlist.empty).toBeVisible();
  await expect(watchlist.heading).toBeFocused();
  await expectAccessible(page);
});
