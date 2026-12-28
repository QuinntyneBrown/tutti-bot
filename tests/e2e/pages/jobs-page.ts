import { type Locator, type Page } from '@playwright/test';

export class JobsPage {
  readonly rows: Locator;
  readonly none: Locator;
  readonly loading: Locator;
  readonly failed: Locator;
  readonly tryAgain: Locator;
  /** Says what is not sent and why. */
  readonly notSent: Locator;
  readonly notResent: Locator;

  readonly drawer: Locator;
  readonly result: Locator;

  constructor(private readonly page: Page) {
    this.rows = page.getByRole('list', { name: 'Jobs' }).getByRole('button');
    this.drawer = page.getByRole('dialog');
    this.result = this.drawer.locator('pre');
    this.none = page.getByText('No jobs yet');
    this.loading = page.getByRole('status', { name: 'Loading jobs' });
    this.failed = page.getByRole('main').getByRole('alert').filter({ hasText: 'Jobs didn’t load.' });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
    this.notSent = page.getByRole('main').getByRole('alert').filter({ hasText: 'the job is too large' });
    this.notResent = page.getByRole('main').getByRole('status').filter({ hasText: 'Nothing is being resent.' });
  }

  /** One value in the drawer, by its term. */
  fact(term: string): Locator {
    return this.drawer.locator('.facts__term', { hasText: term }).locator('xpath=following-sibling::*[1]');
  }

  async open(): Promise<void> {
    await this.page.goto(new URL('/jobs', this.page.url()).href);
  }

  /** `name` as "Unfinished". */
  tab(name: string): Locator {
    return this.page.getByRole('tab', { name });
  }
}
