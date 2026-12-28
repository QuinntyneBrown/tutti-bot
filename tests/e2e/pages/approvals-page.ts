import { type Locator, type Page } from '@playwright/test';
import { SendAgainDialog } from './send-again-dialog';

export class ApprovalsPage {
  readonly heading: Locator;
  readonly list: Locator;
  readonly rows: Locator;
  readonly detail: Locator;
  readonly failed: Locator;
  readonly tryAgain: Locator;

  readonly summary: Locator;
  readonly approve: Locator;
  readonly approving: Locator;
  readonly decline: Locator;
  readonly declining: Locator;
  /** What became of the last answer, or why the request asks. */
  readonly notice: Locator;
  readonly failedAnswer: Locator;
  /** Says that nobody knows whether an email was sent. */
  readonly failedSend: Locator;
  readonly trySendAgain: Locator;
  readonly retry: SendAgainDialog;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1, name: 'Approvals' });
    this.list = page.getByRole('list', { name: 'Requests' });
    this.rows = this.list.getByRole('button');
    this.detail = page.getByRole('region', { name: 'Chosen request' });
    this.failed = page.getByRole('alert').filter({ hasText: 'Approval requests didn’t load.' });
    this.summary = page.locator('.page-subtitle');
    this.approve = this.detail.getByRole('button', { name: /^Approve/ });
    this.approving = this.detail.getByRole('button', { name: 'Approving…' });
    this.decline = this.detail.getByRole('button', { name: 'Decline' });
    this.declining = this.detail.getByRole('button', { name: 'Declining…' });
    this.notice = this.detail.getByRole('status');
    this.failedAnswer = this.detail
      .getByRole('alert')
      .filter({ hasText: 'Your answer wasn’t saved. The request is still waiting. Try again.' });
    this.failedSend = this.detail.getByRole('alert').filter({ hasText: 'Failed: outcome unclear.' });
    this.trySendAgain = this.detail.getByRole('button', { name: 'Try again…' });
    this.retry = new SendAgainDialog(page);
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
  }

  async open(id = ''): Promise<void> {
    await this.page.goto(new URL(`/approvals/${id}`, this.page.url()).href);
    await this.heading.waitFor();
  }

  row(title: string): Locator {
    return this.rows.filter({ hasText: title });
  }

  toast(title: string): Locator {
    return this.page.locator('tutti-toast').filter({ hasText: title });
  }

  /** Holds answers until the returned function lets them go. */
  async holdAnswers(): Promise<() => void> {
    let release = () => {};
    const released = new Promise<void>((resolve) => (release = resolve));
    await this.page.route(/\/api\/approvals\/[^/]+\/(approve|decline)$/, async (route) => {
      await released;
      await route.continue();
    });
    return release;
  }

  async failAnswerOnce(): Promise<void> {
    await this.page.route('**/api/approvals/*/approve', (route) => route.abort(), { times: 1 });
  }

  /** Holds the next wish to send again until the returned function lets it fail. */
  async failRetryOnce(): Promise<() => void> {
    let release = () => {};
    const released = new Promise<void>((resolve) => (release = resolve));
    await this.page.route(
      '**/api/actions/*/retry',
      async (route) => {
        await released;
        await route.abort();
      },
      { times: 1 },
    );
    return release;
  }

  /** The value beside a term of the chosen request. */
  fact(term: string): Locator {
    return this.detail
      .locator('dt')
      .filter({ hasText: new RegExp(`^${term}$`) })
      .locator('xpath=following-sibling::dd[1]');
  }

  /** Makes every read of the requests fail until the returned function is called. */
  async failReads(): Promise<() => Promise<void>> {
    await this.page.route('**/api/approvals', (route) => route.fulfill({ status: 500 }));
    return () => this.page.unroute('**/api/approvals');
  }
}
