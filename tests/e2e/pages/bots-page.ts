import { type Locator, type Page } from '@playwright/test';

export class BotsPage {
  readonly heading: Locator;
  readonly newBot: Locator;
  readonly loading: Locator;
  readonly failure: Locator;
  private readonly dialog: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1, name: 'Bots' });
    this.newBot = page.getByRole('button', { name: 'New bot' });
    this.loading = page.getByRole('status', { name: 'Loading bots' });
    this.failure = page.getByRole('main').getByRole('alert');
    this.dialog = page.getByRole('dialog', { name: 'New bot' });
  }

  async open(): Promise<void> {
    await this.page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name: 'Bots' }).click();
    await this.heading.waitFor();
  }

  async create(name: string, purpose: string): Promise<void> {
    await this.newBot.click();
    await this.dialog.getByRole('textbox', { name: 'Name' }).fill(name);
    await this.dialog.getByRole('textbox', { name: 'Purpose' }).fill(purpose);
    await this.dialog.getByRole('button', { name: 'Create bot' }).click();
    await this.dialog.waitFor({ state: 'hidden' });
  }

  row(name: string): Locator {
    return this.page.getByRole('region', { name });
  }

  setUpLink(name: string): Locator {
    return this.row(name).getByRole('link', { name: 'Set up' });
  }

  chatLink(name: string): Locator {
    return this.page.getByRole('link', { name: `Chat with ${name}` });
  }
}
