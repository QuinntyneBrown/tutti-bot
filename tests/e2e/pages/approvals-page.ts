import { type Locator, type Page } from '@playwright/test';

export class ApprovalsPage {
  readonly heading: Locator;
  readonly list: Locator;
  readonly rows: Locator;
  readonly detail: Locator;
  readonly failed: Locator;
  readonly tryAgain: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1, name: 'Approvals' });
    this.list = page.getByRole('list', { name: 'Requests' });
    this.rows = this.list.getByRole('button');
    this.detail = page.getByRole('region', { name: 'Chosen request' });
    this.failed = page.getByRole('alert').filter({ hasText: 'Approval requests didn’t load.' });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
  }

  async open(id = ''): Promise<void> {
    await this.page.goto(new URL(`/approvals/${id}`, this.page.url()).href);
    await this.heading.waitFor();
  }

  /** The value beside a term of the chosen request. */
  fact(term: string): Locator {
    return this.detail
      .locator('dt')
      .filter({ hasText: new RegExp(`^${term}$`) })
      .locator('xpath=following-sibling::dd[1]');
  }

  async failOnce(): Promise<void> {
    await this.page.route('**/api/approvals', (route) => route.fulfill({ status: 500 }), { times: 1 });
  }
}
