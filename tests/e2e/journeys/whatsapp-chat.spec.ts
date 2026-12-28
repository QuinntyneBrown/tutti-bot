// Traces to: L2-047, L2-045
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChannelsPage } from '../pages/channels-page';
import { ChatPage } from '../pages/chat-page';
import { SettingsPage } from '../pages/settings-page';
import { ShellPage } from '../pages/shell-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const owner = '+447700900456';
const message = (id: string, text: string, from = owner) => ({
  type: 'message',
  id,
  from,
  chat: from,
  fromMe: false,
  group: false,
  text,
  at: new Date().toISOString(),
});

test('the chosen default bot answers on WhatsApp and in the app', async ({ page, tuttiBot }) => {
  const [bots, channels, chat] = [new BotsPage(page), new ChannelsPage(page), new ChatPage(page)];
  const [settings, shell] = [new SettingsPage(page), new ShellPage(page)];
  await settings.open();
  await expect(settings.preferences).toContainText('Add a bot first.');
  await bots.open();
  await bots.create(aBot.name, aBot.purpose);
  await bots.create('Finch', 'Keeps the photo library tidy.');

  await settings.open();
  await expect(settings.defaultBot).toHaveValue(/./);
  await page.route('**/api/settings/default-bot', (route) =>
    route.request().method() === 'PUT' ? route.fulfill({ status: 500 }) : route.fallback(),
  );
  await settings.defaultBot.selectOption('Finch');
  await settings.savePreferences.click();
  await expect(settings.preferences).toContainText('Not saved. Your choice is still here.');
  await expectAccessible(page);
  await page.unroute('**/api/settings/default-bot');
  await settings.savePreferences.click();
  await expect(shell.toast('Settings saved')).toBeVisible();
  await expectUsableAtEveryWidth(page, [settings.defaultBot, settings.savePreferences]);

  await channels.open();
  await channels.startPairing(owner);
  await expect(channels.code).toBeVisible();
  await tuttiBot.whatsApp('connect');
  await expect(channels.whatsApp).toContainText('None yet');
  await tuttiBot.tutti('script', [
    {
      output: {
        actions: [{ kind: 'message.owner', values: { text: 'The prints are here.' }, reason: 'Test' }],
        more: false,
      },
    },
  ]);
  await tuttiBot.whatsApp('receive', message('A', 'Buy now', '+447700900999'));
  await tuttiBot.whatsApp('receive', message('B', 'How are the prints?'));

  await expect(channels.whatsApp).toContainText(/Today \d\d:\d\d/);
  await expect(channels.whatsApp).toContainText('1 message, text not stored');
  await expect(channels.whatsApp).toContainText(
    /Start with its name, like “Scout: any news\?” Otherwise\s+Finch answers\./,
  );
  await expect
    .poll(async () => (await tuttiBot.whatsApp()).sent.map(({ text }) => text))
    .toEqual(['Finch: The prints are here.']);
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [channels.linkAgain]);

  await bots.open();
  await bots.chatLink('Finch').click();
  await expect(chat.message('How are the prints?')).toContainText('WhatsApp');
  await expect(chat.message('The prints are here.')).toContainText('WhatsApp');
});
