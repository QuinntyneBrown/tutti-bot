import { type Locator, type Page } from '@playwright/test';

export class SettingsPage {
  readonly heading: Locator;
  /** The connection to Tutti. */
  readonly tutti: Locator;
  readonly profiles: Locator;
  readonly data: Locator;
  readonly howTo: Locator;
  readonly instructions: Locator;
  /** Records the owner's check of the research profile. */
  readonly recordCheck: Locator;
  readonly containment: Locator;
  readonly recordAsPassed: Locator;
  readonly defaultBot: Locator;
  readonly savePreferences: Locator;
  readonly preferences: Locator;
  readonly failure: Locator;
  readonly tryAgain: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1, name: 'Settings' });
    this.tutti = page.getByRole('region', { name: 'Tutti' });
    this.profiles = page.getByRole('region', { name: 'Agent profiles' });
    this.data = page.getByRole('region', { name: 'Your data' });
    this.howTo = page.getByText('How to configure a profile');
    this.instructions = this.profiles.locator('pre');
    this.recordCheck = page.getByRole('button', { name: 'Record check…' });
    this.containment = page.getByRole('dialog', { name: 'Record the containment check' });
    this.recordAsPassed = this.containment.getByRole('button', { name: 'Record as passed' });
    this.preferences = page.getByRole('region', { name: 'Preferences' });
    this.defaultBot = this.preferences.getByLabel('Default bot');
    this.savePreferences = this.preferences.getByRole('button', { name: 'Save preferences' });
    this.failure = page.getByRole('alert').filter({ hasText: 'Settings didn’t load' });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
  }

  async open(): Promise<void> {
    await this.page.goto(new URL('/settings', this.page.url()).href);
  }

  async tickChecks(count: number): Promise<void> {
    for (const check of (await this.containment.getByRole('checkbox').all()).slice(0, count)) await check.check();
  }

  async recordContainmentCheck(cli: string): Promise<void> {
    await this.recordCheck.click();
    await this.containment.getByLabel('Agent CLI you checked').selectOption(cli);
    await this.tickChecks(4);
    await this.recordAsPassed.click();
  }

  profile(name: string): Locator {
    return this.profiles.getByRole('listitem').filter({ hasText: name });
  }
}
