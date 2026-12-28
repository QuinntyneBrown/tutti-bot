import { type Locator, type Page } from '@playwright/test';

export class SettingsPage {
  readonly heading: Locator;
  /** The connection to Tutti. */
  readonly tutti: Locator;
  readonly profiles: Locator;
  readonly data: Locator;
  readonly howTo: Locator;
  readonly instructions: Locator;
  readonly failure: Locator;
  readonly tryAgain: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1, name: 'Settings' });
    this.tutti = page.getByRole('region', { name: 'Tutti' });
    this.profiles = page.getByRole('region', { name: 'Agent profiles' });
    this.data = page.getByRole('region', { name: 'Your data' });
    this.howTo = page.getByText('How to configure a profile');
    this.instructions = this.profiles.locator('pre');
    this.failure = page.getByRole('alert').filter({ hasText: 'Settings didn’t load' });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
  }

  async open(): Promise<void> {
    await this.page.goto(new URL('/settings', this.page.url()).href);
  }

  profile(name: string): Locator {
    return this.profiles.getByRole('listitem').filter({ hasText: name });
  }
}
