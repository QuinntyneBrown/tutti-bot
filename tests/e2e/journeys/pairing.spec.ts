// Traces to: L2-046
import { ChannelsPage } from '../pages/channels-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const NUMBER = '+44 7700 900456';

test('the code is shown and then the connected state, with the fake sidecar', async ({ page, tuttiBot }) => {
  const channels = new ChannelsPage(page);
  await channels.open();
  await expect(channels.whatsApp).toContainText('Not linked');
  await expect(channels.whatsApp).toContainText('Messages from any other number or a group are dropped.');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [channels.number, channels.showCode]);

  await channels.startPairing(NUMBER);
  await expect(channels.code).toBeVisible();
  await expect(channels.whatsApp).toContainText('Open Linked devices and choose Link a device.');
  await expect(channels.whatsApp).toContainText('Waiting for your phone');
  await expect(channels.whatsApp).toBeFocused();
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [channels.code, channels.cancel]);

  await tuttiBot.whatsApp('connect');
  await expect(channels.whatsApp).toContainText('Connected');
  await expect(channels.whatsApp).toContainText('+447700900456');
  await expect(channels.code).toHaveCount(0);
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [channels.linkAgain]);

  // The link outlives the page, and linking again starts over.
  await page.reload();
  await channels.linkAgain.click();
  await expect(channels.code).toBeVisible();
  await channels.cancel.click();
  await expect(channels.number).toHaveValue('+447700900456');
});

test('a wrong number is refused, and an expired code can be replaced', async ({ page, tuttiBot }) => {
  const channels = new ChannelsPage(page);
  await channels.open();
  await channels.startPairing('07700 900456');
  await expect(channels.whatsApp).toContainText('Enter the number with its country code, like +44 7700 900456.');
  await expect(channels.number).toBeFocused();
  await expectAccessible(page);

  await channels.startPairing(NUMBER);
  await expect(channels.code).toBeVisible();
  await tuttiBot.whatsApp('disconnect');
  await expect(channels.whatsApp).toContainText('The code expired. Nothing was linked.');
  await expect(channels.whatsApp).toContainText('Not linked');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [channels.newCode]);
  await channels.newCode.click();
  await expect(channels.code).toBeVisible();
});

test('a helper that stops says so and is started again by hand', async ({ page, tuttiBot }) => {
  const channels = new ChannelsPage(page);
  await channels.open();
  await channels.startPairing(NUMBER);
  await expect(channels.code).toBeVisible();
  // Each stop doubles the wait before the next start.
  for (const wait of [1, 2, 4, 8]) {
    await tuttiBot.stopWhatsAppHelper();
    if (wait === 8) await expect(channels.alert).toBeVisible();
    await tuttiBot.passTime(wait);
    await expect(channels.showCode).toBeVisible();
  }
  await tuttiBot.stopWhatsAppHelper();
  await expect(channels.alert).toContainText(
    /The WhatsApp helper stopped\. It restarts by itself within \d+ s\. Your bots keep working in this app\./,
  );
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [channels.tryNow]);

  let go = (): void => undefined;
  const held = new Promise<void>((resolve) => (go = resolve));
  await page.route('**/api/whatsapp/pair', async (route) => {
    await held;
    await route.continue();
  });
  await channels.tryNow.click();
  await expect(channels.starting).toBeVisible();
  await expectAccessible(page);
  go();
  await expect(channels.code).toBeVisible();
});

test('a failed load can be tried again', async ({ page }) => {
  const channels = new ChannelsPage(page);
  await page.route('**/api/whatsapp', (route) => route.fulfill({ status: 500 }));
  await channels.open();
  await expect(channels.alert).toHaveText('Channels didn’t load. The host returned an error. Nothing was changed.');
  await expectAccessible(page);
  await page.unroute('**/api/whatsapp');
  await channels.tryAgain.click();
  await expect(channels.showCode).toBeVisible();
});

// Traces to: L2-063
test('a disconnected link shows when it stopped and clears on reconnect', async ({ page, tuttiBot }) => {
  const channels = new ChannelsPage(page);
  await channels.open();
  await channels.startPairing(NUMBER);
  await expect(channels.code).toBeVisible();
  await tuttiBot.whatsApp('connect');
  await expect(channels.whatsApp).toContainText('Connected');
  await tuttiBot.whatsApp('disconnect');
  await expect(channels.whatsApp).toContainText(/Disconnected since .*\d\d:\d\d/);
  await expectUsableAtEveryWidth(page, [channels.linkAgain]);
  await expectAccessible(page);
  await tuttiBot.whatsApp('connect');
  await expect(channels.whatsApp).toContainText('Connected');
  await expect(channels.whatsApp).not.toContainText('Disconnected since');
});
