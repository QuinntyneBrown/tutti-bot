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
  readonly checkAgain: Locator;
  /** What to do for a profile that Tutti lacks. */
  readonly addProfiles: Locator;
  /** What leaves the computer. */
  readonly statement: Locator;
  readonly understood: Locator;
  readonly botName: Locator;
  readonly createButton: Locator;
  readonly ready: Locator;
  readonly sayHello: Locator;

  constructor(private readonly page: Page) {
    this.step = page.getByText(/^Step \d of 4/);
    this.address = page.getByRole('textbox', { name: 'Tutti address' });
    this.token = page.getByLabel('Client token');
    this.connectButton = page.getByRole('button', { name: /^Connect/ });
    this.continueButton = page.getByRole('button', { name: 'Continue' });
    this.connected = page.getByRole('status').filter({ hasText: 'Connected.' });
    this.failure = page.getByRole('alert');
    this.loading = page.getByRole('status', { name: 'Loading setup' });
    this.checkAgain = page.getByRole('button', { name: 'Check again' });
    this.addProfiles = page.getByRole('status').filter({ hasText: 'Add them under Tutti:Agents.' });
    this.statement = page.getByText('Prompts, including recalled memories, go to your AI provider.');
    this.understood = page.getByRole('checkbox', { name: 'I understand what leaves this computer' });
    this.botName = page.getByRole('textbox', { name: 'Name' });
    this.createButton = page.getByRole('button', { name: 'Create bot' });
    this.ready = page.getByRole('status').filter({ hasText: 'is ready.' });
    this.sayHello = page.getByRole('link', { name: /^Say hello to/ });
  }

  async open(): Promise<void> {
    await this.page.goto(new URL('/setup', this.page.url()).href);
  }

  profile(name: string): Locator {
    return this.page.getByRole('list', { name: 'Profiles' }).getByRole('listitem').filter({ hasText: name });
  }

  async acknowledge(): Promise<void> {
    await this.understood.check();
    await this.continueButton.click();
  }

  async createFirstBot(name: string, purpose: string): Promise<void> {
    await this.botName.fill(name);
    await this.page.getByRole('textbox', { name: 'Purpose' }).fill(purpose);
    await this.createButton.click();
  }

  async connect(address: string, token: string): Promise<void> {
    await this.address.fill(address);
    await this.token.fill(token);
    await this.connectButton.click();
  }
}
