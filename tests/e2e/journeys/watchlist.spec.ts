// Traces to: L2-026
import { aBot } from '../data/a-bot';
import { bag, camera } from '../data/watched';
import { BotsPage } from '../pages/bots-page';
import { WatchlistPage } from '../pages/watchlist-page';
import { expectAccessible } from '../support/accessibility';
import { type TuttiBot } from '../support/tutti-bot';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const stored = (at: Date) => at.toISOString().replace('Z', '0000+00:00');

async function seed(tuttiBot: TuttiBot): Promise<void> {
  const next = stored(new Date(Date.now() + 86_400_000));
  await tuttiBot.sql(
    'INSERT INTO watch_items (id, bot_id, description, url, interval, next_check_at, target_amount, target_currency, untrusted) ' +
      `SELECT '${camera.id}', id, '${camera.description}', '${camera.url}', 'daily', '${next}', '650', 'GBP', 0 FROM bots ` +
      `UNION ALL SELECT '${bag.id}', id, '${bag.description}', NULL, 'weekly', '${next}', NULL, NULL, 1 FROM bots`,
  );
}

async function price(tuttiBot: TuttiBot, amount: string): Promise<void> {
  await tuttiBot.sql(
    'INSERT INTO price_readings (id, bot_id, watch_item_id, amount, currency, read_at, source) ' +
      `SELECT '${crypto.randomUUID()}', bot_id, id, '${amount}', 'GBP', '${stored(new Date())}', '${camera.url}' ` +
      `FROM watch_items WHERE id = '${camera.id}'`,
  );
}

test('a watched item shows its price with source and time at every width', async ({ page, tuttiBot }) => {
  const [bots, watchlist] = [new BotsPage(page), new WatchlistPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await watchlist.open();
  await expect(watchlist.empty).toBeVisible();
  await expectAccessible(page);

  await seed(tuttiBot);
  await price(tuttiBot, '699');
  await price(tuttiBot, '649.5');
  await page.reload();
  const row = watchlist.item(camera.description);
  await expect(row).toContainText(/£649\.50 · seen today \d\d:\d\d on northlight-cameras\.example/);
  await expect(row).toContainText('At target');
  await expect(watchlist.item(bag.description)).toContainText('No price yet · added after reading outside text');
  await expect(watchlist.found).toHaveCount(0);
  await expectUsableAtEveryWidth(page, [row, watchlist.item(bag.description)]);
  await expectAccessible(page);

  await row.click();
  await expect(watchlist.fact(camera.description, 'Address')).toHaveText(camera.url);
  await expect(watchlist.fact(camera.description, 'Next check')).toHaveText(/^Tomorrow \d\d:\d\d$/);
  await expect(watchlist.fact(camera.description, 'Target')).toHaveText('£650.00');
  await expect(watchlist.prices(camera.description)).toHaveCount(2);
  await expect(watchlist.prices(camera.description).first()).toContainText(
    /£649\.50\s*Today \d\d:\d\d · from northlight-cameras\.example\/body-b.*From the web/,
  );
  await expectUsableAtEveryWidth(page, [
    watchlist.prices(camera.description).first(),
    watchlist.drawer(camera.description).getByRole('button', { name: 'Close' }),
  ]);
  await expectAccessible(page);
  await page.keyboard.press('Escape');
  await expect(row).toBeFocused();

  // What came from outside text stays marked until the owner takes it.
  await watchlist.item(bag.description).click();
  const unconfirmed = watchlist.drawer(bag.description);
  await expect(unconfirmed).toContainText('It is left out of research until you confirm it.');
  await expectAccessible(page);
  await page.route('**/confirm', (route) => route.abort(), { times: 1 });
  await unconfirmed.getByRole('button', { name: 'Confirm item' }).click();
  await expect(unconfirmed).toContainText('Not confirmed.');
  await unconfirmed.getByRole('button', { name: 'Confirm item' }).click();
  await expect(unconfirmed).not.toContainText('onfirmed');
  await expect(unconfirmed.getByLabel('About this item')).toBeFocused();
  await page.keyboard.press('Escape');
  await expect(watchlist.item(bag.description)).toContainText('Weekly');
});

test('a watchlist that did not load can be tried again, and a found price is told', async ({ page, tuttiBot }) => {
  const [bots, watchlist] = [new BotsPage(page), new WatchlistPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await seed(tuttiBot);
  const reads = /\/api\/bots\/[^/]+\/watchlist$/;
  await page.route(reads, (route) => route.fulfill({ status: 500 }));
  await watchlist.open();
  await expect(watchlist.failure).toBeVisible();
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [watchlist.tryAgain]);

  await page.unroute(reads);
  await watchlist.tryAgain.click();
  await expect(watchlist.items).toHaveCount(2);
  await expect(watchlist.failure).toHaveCount(0);

  await price(tuttiBot, '640');
  // Any change of the bot makes the page read again.
  await watchlist.item(bag.description).click();
  await watchlist.drawer(bag.description).getByRole('button', { name: 'Confirm item' }).click();
  await expect(watchlist.found).toContainText(`${camera.description} now £640.00`);
  await expect(watchlist.found).toContainText('At or below your £650.00 target.');
  await watchlist.found.getByRole('button', { name: 'See price' }).click();
  await expect(watchlist.prices(camera.description)).toHaveCount(1);
});
