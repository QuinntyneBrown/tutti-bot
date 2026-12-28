import { type Locator, type Page } from '@playwright/test';

export class SignInPage {
  readonly message: Locator;
  /** What to run in a terminal. */
  readonly command: Locator;
  readonly tryAgain: Locator;

  constructor(private readonly page: Page) {
    this.message = page.getByRole('heading', { level: 1 });
    this.command = page.getByText('tutti-bot open', { exact: true });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
  }

  async open(link: string): Promise<void> {
    await this.page.goto(link);
  }
}
