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
  readonly add: Locator;
  readonly dialog: Locator;
  readonly description: Locator;
  readonly url: Locator;
  readonly interval: Locator;
  readonly currency: Locator;
  readonly target: Locator;
  readonly save: Locator;
  /** Why the dialog did not save. */
  readonly refusal: Locator;
  /** Asks before an item is removed. */
  readonly question: Locator;
  readonly keep: Locator;
  readonly stop: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1, name: 'Watchlist' });
    this.items = page.getByRole('list', { name: 'Watched items' }).getByRole('listitem');
    this.empty = page.getByText('Nothing on the watchlist');
    this.loading = page.getByRole('status', { name: 'Loading the watchlist' });
    this.failure = page.getByRole('main').getByRole('alert').filter({ hasText: 'The watchlist didn’t load.' });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
    this.found = page.locator('tutti-toast').filter({ hasText: 'At or below your' });
    this.add = page.getByRole('button', { name: 'Add item', exact: true }).first();
    this.dialog = page.getByRole('dialog', { name: 'Watch something' });
    this.description = this.dialog.getByRole('textbox', { name: 'What to watch' });
    this.url = this.dialog.getByRole('textbox', { name: 'Web address (optional)' });
    this.interval = this.dialog.getByLabel('Check');
    this.currency = this.dialog.getByLabel('Currency');
    this.target = this.dialog.getByRole('textbox', { name: 'Target price (optional)' });
    this.save = this.dialog.getByRole('button', { name: 'Add item' });
    this.refusal = this.dialog.locator('tutti-inline-message');
    this.question = page.getByRole('dialog', { name: 'Stop watching this?' });
    this.keep = this.question.getByRole('button', { name: 'Keep watching' });
    this.stop = this.question.getByRole('button', { name: 'Stop watching' });
  }

  toast(title: string): Locator {
    return this.page.locator('tutti-toast').filter({ hasText: title });
  }

  async askToStop(description: string): Promise<void> {
    await this.item(description).click();
    await this.drawer(description).getByRole('button', { name: 'Stop watching…' }).click();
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
