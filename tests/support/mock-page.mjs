import { mockUrl } from './mock-set.mjs';

/** Page object for any mock: the product screen plus the mock bar around it. */
export class MockPage {
  constructor(page) {
    this.page = page;
    this.heading = page.locator('h1');
    this.main = page.locator('main');
    this.skipLink = page.getByRole('link', { name: 'Skip to content' });
    this.mockBar = page.getByRole('navigation', { name: 'Mock navigation' });
    this.themeButton = page.getByRole('button', { name: 'Switch theme' });
    this.menuButton = page.getByRole('button', { name: 'Open navigation' });
    this.errors = [];
    page.on('pageerror', (error) => this.errors.push(error.message));
    page.on('requestfailed', (request) => this.errors.push(`failed to load ${request.url()}`));
  }

  async open(file, query = '') {
    await this.page.goto(mockUrl(file) + query);
  }

  /** The path of the open mock, relative to docs/mocks. */
  current() {
    return new URL(this.page.url()).pathname.split('/docs/mocks/')[1];
  }

  button(name) {
    return this.page.getByRole('button', { name, exact: true });
  }

  theme() {
    return this.page.locator('html').getAttribute('data-theme');
  }

  overflow() {
    return this.page.evaluate(() => document.documentElement.scrollWidth - window.innerWidth);
  }
}
