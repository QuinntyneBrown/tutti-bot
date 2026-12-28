import { type Locator, type Page } from '@playwright/test';

export class PolicyPage {
  readonly kinds: Locator;
  readonly appliesTo: Locator;
  readonly lifetime: Locator;
  readonly save: Locator;
  readonly discard: Locator;
  readonly saved: Locator;
  readonly alert: Locator;
  readonly tryAgain: Locator;
  readonly loading: Locator;

  constructor(private readonly page: Page) {
    this.kinds = page.getByRole('list', { name: 'Action kinds' }).getByRole('listitem');
    this.appliesTo = page.getByRole('combobox', { name: 'Applies to' });
    this.lifetime = page.getByLabel('Requests expire after (hours)');
    this.save = page.getByRole('button', { name: 'Save policy' });
    this.discard = page.getByRole('button', { name: 'Discard changes' });
    this.saved = page.locator('tutti-toast').filter({ hasText: 'Policy saved' });
    this.alert = page.getByRole('main').getByRole('alert');
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
    this.loading = page.getByRole('status', { name: 'Loading the policy' });
  }

  /** The field that says how long a request waits, with what is wrong with it. */
  get lifetimeCard(): Locator {
    return this.page.getByRole('region', { name: 'Approval lifetime' });
  }

  /** The choice for a kind, by its words. */
  choice(kind: string): Locator {
    return this.page.getByRole('combobox', { name: `${kind}: policy` });
  }

  async set(kind: string, choice: string): Promise<void> {
    await this.choice(kind).selectOption(choice);
    await this.save.click();
  }

  async open(): Promise<void> {
    await this.page.goto(new URL('/policy', this.page.url()).href);
  }
}
