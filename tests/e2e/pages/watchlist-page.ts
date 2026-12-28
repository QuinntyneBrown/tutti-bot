import { type Locator, type Page } from '@playwright/test';

export class WatchlistPage {
  readonly heading: Locator;
  readonly items: Locator;
  readonly empty: Locator;
  readonly loading: Locator;
  readonly failure: Locator;
  readonly tryAgain: Locator;
  /** Says that a price at its target was found. */
  readonly found: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1, name: 'Watchlist' });
    this.items = page.getByRole('list', { name: 'Watched items' }).getByRole('listitem');
    this.empty = page.getByText('Nothing on the watchlist');
    this.loading = page.getByRole('status', { name: 'Loading the watchlist' });
    this.failure = page.getByRole('main').getByRole('alert').filter({ hasText: 'The watchlist didn’t load.' });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
    this.found = page.locator('tutti-toast').filter({ hasText: 'At or below your' });
  }

  async open(): Promise<void> {
    await this.page.goto(new URL('/watchlist', this.page.url()).href);
    await this.heading.waitFor();
  }

  item(description: string): Locator {
    return this.items.filter({ hasText: description }).getByRole('button');
  }

  drawer(description: string): Locator {
    return this.page.getByRole('dialog', { name: description });
  }

  fact(description: string, term: string): Locator {
    return this.drawer(description)
      .locator('dt')
      .filter({ hasText: new RegExp(`^${term}$`) })
      .locator('xpath=following-sibling::dd[1]');
  }

  prices(description: string): Locator {
    return this.drawer(description).getByRole('list', { name: 'Prices found' }).getByRole('listitem');
  }
}
