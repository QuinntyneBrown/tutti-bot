// Traces to: L2-053, L2-027
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { SetupPage } from '../pages/setup-page';
import { SignInPage } from '../pages/sign-in-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('setup states what leaves the computer, then the first bot answers', async ({ page, tuttiBot }) => {
  const [setup, chat] = [new SetupPage(page), new ChatPage(page)];
  await tuttiBot.sql('DELETE FROM settings');
  await new SignInPage(page).open(await tuttiBot.signInLink());
  await setup.connect(tuttiBot.tuttiUrl, tuttiBot.tuttiToken);
  await setup.connected.waitFor();
  await setup.continueButton.click();

  await expect(setup.step).toHaveText('Step 2 of 4 · Agent profiles');
  await expect(setup.profile('tutti-bot-think')).toContainText('Checked with the first job');
  await expect(setup.profile('tutti-bot-research')).toContainText('Research off');
  await expectUsableAtEveryWidth(page, [setup.checkAgain, setup.continueButton]);
  await expectAccessible(page);
  await setup.continueButton.click();

  await expect(setup.step).toHaveText('Step 3 of 4 · Your data');
  await expect(setup.statement).toBeVisible();
  await setup.continueButton.click();
  await expect(setup.failure).toContainText('Tick the box to continue.');
  await expect(setup.understood).toBeFocused();
  await expectUsableAtEveryWidth(page, [setup.understood, setup.continueButton]);
  await expectAccessible(page);
  await setup.acknowledge();

  await expect(setup.step).toHaveText('Step 4 of 4 · First bot');
  await setup.createFirstBot('', aBot.purpose);
  await expect(setup.botName).toBeFocused();
  await expect(setup.botName).toHaveAccessibleDescription(/name/i);
  await expectUsableAtEveryWidth(page, [setup.botName, setup.createButton]);
  await expectAccessible(page);

  await page.route('**/api/bots', (route) => route.abort(), { times: 1 });
  await setup.createFirstBot(aBot.name, aBot.purpose);
  await expect(setup.failure).toContainText('Your text is still here.');
  await setup.createButton.click();

  await expect(setup.ready).toContainText(`${aBot.name} is ready. It is your default bot.`);
  await expectUsableAtEveryWidth(page, [setup.ready, setup.sayHello]);
  await expectAccessible(page);
  await setup.sayHello.click();
  await chat.send('Hello');
  await expect(chat.messages).toHaveCount(2);
});

test('a message sent before the acknowledgement waits and leads to setup', async ({ page, tuttiBot }) => {
  const [setup, chat] = [new SetupPage(page), new ChatPage(page)];
  const { url } = tuttiBot;
  await tuttiBot.sql(`DELETE FROM settings WHERE key = 'data.acknowledged-at'`);
  await new BotsPage(page).create(aBot.name, aBot.purpose);
  await page.goto(`${url}/chat`);
  await chat.send('Hello');
  await expect(chat.reason).toContainText('Your message is saved. No job is sent until');
  await expectAccessible(page);

  await chat.finishSetup.click();
  await setup.connect(tuttiBot.tuttiUrl, '');
  await setup.connected.waitFor();
  await setup.continueButton.click();
  await setup.checkAgain.waitFor();
  await setup.continueButton.click();
  await setup.acknowledge();
  await expect(setup.step).toHaveText('Step 4 of 4 · First bot');

  await page.goto(`${url}/chat`);
  await expect(chat.messages).toHaveCount(2);
});

test('profiles that Tutti lacks are named with what to do', async ({ page }) => {
  const setup = new SetupPage(page);
  let state = 'Missing';
  await page.route('**/api/settings/profiles', (route) =>
    route.fulfill({ json: [{ name: 'tutti-bot-think', purpose: 'Writes its output file, nothing else', state }] }));
  await setup.open();
  await setup.address.waitFor();
  await setup.connectButton.click();
  await setup.connected.waitFor();
  await setup.continueButton.click();

  await expect(setup.profile('tutti-bot-think')).toContainText('Not found');
  await expect(setup.addProfiles).toBeVisible();
  await expectUsableAtEveryWidth(page, [setup.addProfiles, setup.checkAgain]);
  await expectAccessible(page);
  state = 'Available';
  await setup.checkAgain.click();
  await expect(setup.profile('tutti-bot-think')).toContainText('Available');
  await expect(setup.addProfiles).toHaveCount(0);
});
