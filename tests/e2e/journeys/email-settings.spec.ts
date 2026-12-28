// Traces to: L2-048, L2-050
import { ChannelsPage } from '../pages/channels-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('save email, test the saved account and never display its password again', async ({ page }) => {
  const channels = new ChannelsPage(page);
  await channels.open();
  await channels.fillEmail('mail.example.com');
  await channels.email.getByRole('radio', { name: 'Email' }).check();
  await channels.saveEmail.click();
  await expect(channels.email.getByText('Email settings saved.')).toBeVisible();
  await expect(channels.password).toHaveValue('');
  await page.reload();
  await expect(channels.email.getByRole('radio', { name: 'Email' })).toBeChecked();
  await expect(channels.password).toHaveValue('');
  await channels.testEmail.click();
  await expect(channels.email.getByText('Test email sent.')).toBeVisible();
  await expectUsableAtEveryWidth(page, [channels.password, channels.saveEmail, channels.testEmail]);
  await expectAccessible(page);
});

test('keep refused values and report an untrusted certificate without sending', async ({ page }) => {
  const channels = new ChannelsPage(page);
  await channels.open();
  await channels.fillEmail('untrusted.example.com');
  const address = channels.email.getByLabel('Send notices to');
  await address.fill('invalid');
  await channels.saveEmail.click();
  await expect(address).toHaveAccessibleDescription(/Enter an email address/);
  await expect(channels.password).toHaveValue('synthetic-mail-password');
  await address.fill('owner@example.com');
  await channels.saveEmail.click();
  await expect(channels.email.getByText('Email settings saved.')).toBeVisible();
  await channels.testEmail.click();
  await expect(channels.email.getByRole('alert')).toContainText('didn’t present a valid TLS certificate');
  await expectAccessible(page);
});
