import { type Locator, type Page } from '@playwright/test';

export class ChannelsPage {
  readonly email: Locator;
  readonly password: Locator;
  readonly saveEmail: Locator;
  readonly testEmail: Locator;
  readonly whatsApp: Locator;
  readonly number: Locator;
  readonly showCode: Locator;
  readonly newCode: Locator;
  readonly linkAgain: Locator;
  readonly tryNow: Locator;
  readonly cancel: Locator;
  readonly code: Locator;
  readonly starting: Locator;
  readonly alert: Locator;
  readonly tryAgain: Locator;
  readonly loading: Locator;

  constructor(private readonly page: Page) {
    this.email = page.getByRole('region', { name: 'Email' });
    this.password = this.email.getByLabel('Password');
    this.saveEmail = this.email.getByRole('button', { name: 'Save email settings' });
    this.testEmail = this.email.getByRole('button', { name: 'Send test email' });
    this.whatsApp = page.getByRole('region', { name: 'WhatsApp' });
    this.number = this.whatsApp.getByLabel('Your WhatsApp number');
    this.showCode = this.whatsApp.getByRole('button', { name: 'Show pairing code' });
    this.newCode = this.whatsApp.getByRole('button', { name: 'Show a new code' });
    this.linkAgain = this.whatsApp.getByRole('button', { name: 'Link again' });
    this.tryNow = this.whatsApp.getByRole('button', { name: 'Try now' });
    this.cancel = this.whatsApp.getByRole('button', { name: 'Cancel' });
    this.code = this.whatsApp.getByRole('img', { name: 'QR code to link WhatsApp' });
    this.starting = this.whatsApp.getByText('Starting the WhatsApp helper…');
    this.alert = page.getByRole('main').getByRole('alert');
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
    this.loading = page.getByRole('status', { name: 'Loading the channels' });
  }

  async fillEmail(server: string): Promise<void> {
    await this.email.getByLabel('SMTP server').fill(server);
    await this.email.getByLabel('User name').fill('bot@example.com');
    await this.password.fill('synthetic-mail-password');
    await this.email.getByLabel('Send notices to').fill('owner@example.com');
  }

  async open(): Promise<void> {
    await this.page.goto(new URL('/channels', this.page.url()).href);
  }

  async startPairing(number: string): Promise<void> {
    await this.number.fill(number);
    await this.showCode.click();
  }
}
