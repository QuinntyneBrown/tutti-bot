import { type Locator, type Page } from '@playwright/test';

export class SignInPage {
  readonly message: Locator;

  constructor(private readonly page: Page) {
    this.message = page.getByRole('heading', { level: 1 });
  }

  async open(link: string): Promise<void> {
    await this.page.goto(link);
  }
}
