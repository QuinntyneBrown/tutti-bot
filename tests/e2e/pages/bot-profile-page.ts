import { type Locator, type Page } from '@playwright/test';

export class BotProfilePage {
  readonly heading: Locator;
  readonly name: Locator;
  readonly purpose: Locator;
  readonly agentsFile: Locator;
  readonly discard: Locator;
  readonly save: Locator;
  readonly alert: Locator;
  readonly saved: Locator;
  readonly missing: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1 });
    this.name = page.getByRole('textbox', { name: 'Name' });
    this.purpose = page.getByRole('textbox', { name: 'Purpose' });
    this.agentsFile = page.getByRole('textbox', { name: 'Standing instructions (Markdown)' });
    this.discard = page.getByRole('button', { name: 'Discard changes' });
    this.save = page.getByRole('button', { name: 'Save' });
    this.alert = page.getByRole('main').getByRole('alert');
    this.saved = page.getByText('next prompt uses the new text');
    this.missing = page.getByText('There’s no bot here');
  }

  async rename(name: string): Promise<void> {
    await this.name.fill(name);
    await this.save.click();
  }

  async openTab(name: string): Promise<void> {
    await this.page.getByRole('tab', { name }).click();
  }
}
