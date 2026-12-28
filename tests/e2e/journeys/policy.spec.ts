// Traces to: L2-034, L2-037
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { ChatPage } from '../pages/chat-page';
import { PolicyPage } from '../pages/policy-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

const MESSAGE = 'Send you a message';
const EMAIL = 'Send email';

test('the owner sets what asks for every bot and for one', async ({ page }) => {
  const [bots, chat, policy] = [new BotsPage(page), new ChatPage(page), new PolicyPage(page)];
  await bots.create(aBot.name, aBot.purpose);
  await bots.create('Finch', 'Watches synthetic birds');
  await policy.open();
  await expect(policy.kinds.first()).toContainText('message.owner');
  await expect(policy.choice(MESSAGE)).toHaveValue('Run');
  await expect(policy.choice(EMAIL)).toHaveValue('Ask');
  await expect(policy.kinds.filter({ hasText: EMAIL })).toContainText('Outside action');
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [policy.appliesTo, policy.choice(EMAIL), policy.lifetime, policy.save]);

  await policy.lifetime.fill('48');
  await policy.set(MESSAGE, 'Ask');
  await expect(policy.saved).toContainText('It applies to actions proposed from now on.');

  await policy.appliesTo.selectOption(aBot.name);
  await expect(page.getByRole('main')).toContainText(`Overrides for ${aBot.name}. “Default” follows the setting for all bots.`);
  await expect(policy.choice(MESSAGE).locator('option:checked')).toHaveText('Default (ask)');
  await policy.choice(EMAIL).selectOption('Run');
  await expect(page.getByRole('main')).toContainText(
    `Outside text still asks. ${aBot.name} may send email on its own, except when it was proposed after reading a web page, a file or someone else’s message.`,
  );
  await expectAccessible(page);
  await expectUsableAtEveryWidth(page, [policy.choice(EMAIL), policy.save]);
  const saved = page.waitForResponse((answer) => answer.request().method() === 'PUT');
  await policy.set(MESSAGE, 'Run');
  await saved;

  await page.reload();
  await expect(policy.choice(EMAIL)).toHaveValue('Run');
  await expect(policy.choice(MESSAGE)).toHaveValue('Run');
  await expect(policy.lifetime).toHaveValue('48');
  await policy.set(EMAIL, 'Default (ask)');
  await expect(policy.saved).toBeVisible();
  await policy.appliesTo.selectOption('Finch');
  await expect(policy.choice(MESSAGE)).toHaveValue('Default');

  // The next proposal follows it: one bot answers and the other asks first.
  await bots.open();
  await bots.chatLink(aBot.name).click();
  await chat.send('Hello');
  await expect(chat.messages).toHaveCount(2);
  await bots.open();
  await bots.chatLink('Finch').click();
  await chat.send('Hello');
  await expect(page.getByRole('link', { name: 'Approvals' })).toContainText('1');
  await page.getByRole('link', { name: 'Approvals' }).first().click();
  await expect(page.getByRole('main')).toContainText('1 waiting · requests expire after 48 hours');
  await page.goBack();
  await expect(chat.messages).toHaveCount(1);
});

test('a refused or failed save keeps the choices, and a failed load can be tried again', async ({ page }) => {
  const policy = new PolicyPage(page);
  await new BotsPage(page).open();
  await page.route('**/api/policy', (route) => route.fulfill({ status: 500 }), { times: 1 });
  await policy.open();
  await expect(policy.alert).toHaveText('The policy didn’t load. The host returned an error. Nothing was changed.');
  await expectAccessible(page);
  await policy.tryAgain.click();
  await expect(policy.choice(MESSAGE)).toHaveValue('Run');

  await policy.lifetime.fill('400');
  await policy.set(MESSAGE, 'Ask');
  await expect(policy.lifetimeCard).toContainText('Enter a number of hours from 1 to 168.');
  await expect(policy.lifetime).toBeFocused();
  await expect(policy.choice(MESSAGE)).toHaveValue('Ask');
  await expectAccessible(page);

  await policy.lifetime.fill('24');
  let answer = (): void => undefined;
  const answered = new Promise<void>((resolve) => (answer = resolve));
  await page.route('**/api/policy', async (route) => {
    await answered;
    await route.fulfill({ status: 500 });
  }, { times: 1 });
  await policy.save.click();
  await expect(policy.choice(MESSAGE)).toBeDisabled();
  await expect(page.getByRole('button', { name: 'Saving…' })).toBeFocused();
  await expectAccessible(page);
  answer();
  await expect(policy.alert).toHaveText('Not saved. The old policy still applies. Try again.');
  await expect(policy.choice(MESSAGE)).toHaveValue('Ask');
  await expectAccessible(page);

  await policy.discard.click();
  await expect(policy.alert).toHaveCount(0);
  await expect(policy.choice(MESSAGE)).toHaveValue('Run');
  await policy.set(MESSAGE, 'Ask');
  await expect(policy.saved).toBeVisible();
  await page.reload();
  await expect(policy.choice(MESSAGE)).toHaveValue('Ask');
});
