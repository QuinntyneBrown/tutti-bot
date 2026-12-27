import { type Locator, type Page } from '@playwright/test';

export class ShellPage {
  readonly themeToggle: Locator;
  readonly menuButton: Locator;
  readonly drawer: Locator;

  constructor(private readonly page: Page) {
    this.themeToggle = page.getByRole('button', { name: /Switch to (light|dark) theme/ });
    this.menuButton = page.getByRole('button', { name: 'Open navigation' });
    this.drawer = page.getByRole('dialog', { name: 'Navigation' });
  }

  link(name: string): Locator {
    return this.page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name, exact: true });
  }

  async navigate(name: string): Promise<void> {
    await this.link(name).click();
  }

  banner(text: string): Locator {
    return this.page.getByRole('alert').filter({ hasText: text });
  }
}
