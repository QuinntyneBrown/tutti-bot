// Traces to: L2-053
import { aBot } from '../data/a-bot';
import { screens } from '../data/screens';
import { BotsPage } from '../pages/bots-page';
import { ShellPage } from '../pages/shell-page';
import { expect, test } from '../support/tutti-bot-fixture';

test('every screen works with the internet cut off and asks no one else for anything', async ({ page, context }) => {
  const [shell, bots] = [new ShellPage(page), new BotsPage(page)];
  const own = new URL(page.url()).host;
  const outside: string[] = [];
  await context.route(
    (url) => url.host !== own,
    (route) => route.abort('internetdisconnected'),
  );
  page.on('request', (request) => {
    const url = new URL(request.url());
    if (/^(https?|wss?):$/.test(url.protocol) && url.host !== own) outside.push(url.href);
  });
  page.on('websocket', (socket) => outside.push(socket.url()));

  await bots.create(aBot.name, aBot.purpose);
  await bots.chatLink(aBot.name).click();
  await page.waitForURL(/\/chat$/);
  const botId = page.url().split('/').at(-2)!;
  for (const [address, heading] of screens) {
    await shell.open(address.replace(':botId', botId).replace(':id', '1').replace(':kind', 'contacts'));
    await expect(shell.heading, address).toHaveText(heading);
  }

  // The design system's own typeface came from this computer too.
  const loaded = await page.evaluate(async () => {
    await document.fonts.ready;
    return [...document.fonts].filter((font) => font.status === 'loaded').length;
  });
  expect(loaded).toBeGreaterThan(0);
  expect(outside).toEqual([]);
});
