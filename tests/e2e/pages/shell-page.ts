import { type Locator, type Page } from '@playwright/test';

export class ShellPage {
  /** The one title of the open screen. */
  readonly heading: Locator;
  readonly themeToggle: Locator;
  readonly menuButton: Locator;
  readonly drawer: Locator;
  readonly offlineBanner: Locator;

  /** The number of waiting requests, in the top bar. */
  readonly approvalCount: Locator;
  readonly toasts: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1 });
    this.themeToggle = page.getByRole('button', { name: /Switch to (light|dark) theme/ });
    this.offlineBanner = this.banner('Tutti Bot’s host isn’t answering.');
    this.menuButton = page.getByRole('button', { name: 'Open navigation' });
    this.approvalCount = page.getByRole('banner').getByRole('link', { name: /approvals? waiting$/ });
    this.toasts = page.locator('tutti-toast');
    this.drawer = page.getByRole('dialog', { name: 'Navigation' });
  }

  link(name: string): Locator {
    return this.page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name, exact: true });
  }

  async navigate(name: string): Promise<void> {
    await this.link(name).click();
  }

  async open(address: string): Promise<void> {
    await this.page.goto(new URL(address, this.page.url()).href);
  }

  /** The banners of one kind of system condition. */
  condition(kind: string): Locator {
    return this.page.locator(`app-system-banners [data-kind="${kind}"]`);
  }

  toast(title: string): Locator {
    return this.toasts.filter({ hasText: title });
  }

  banner(text: string): Locator {
    return this.page.getByRole('alert').filter({ hasText: text });
  }
}
