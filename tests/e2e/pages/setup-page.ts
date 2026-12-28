import { type Locator, type Page } from '@playwright/test';

export class SetupPage {
  readonly step: Locator;
  readonly address: Locator;
  readonly token: Locator;
  readonly connectButton: Locator;
  readonly continueButton: Locator;
  readonly connected: Locator;
  readonly failure: Locator;
  readonly loading: Locator;

  constructor(private readonly page: Page) {
    this.step = page.getByText(/^Step \d of 4/);
    this.address = page.getByRole('textbox', { name: 'Tutti address' });
    this.token = page.getByLabel('Client token');
    this.connectButton = page.getByRole('button', { name: /^Connect/ });
    this.continueButton = page.getByRole('button', { name: 'Continue' });
    this.connected = page.getByRole('status').filter({ hasText: 'Connected.' });
    this.failure = page.getByRole('alert');
    this.loading = page.getByRole('status', { name: 'Loading setup' });
  }

  async open(): Promise<void> {
    await this.page.goto(new URL('/setup', this.page.url()).href);
  }

  async connect(address: string, token: string): Promise<void> {
    await this.address.fill(address);
    await this.token.fill(token);
    await this.connectButton.click();
  }
}
