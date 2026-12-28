import { type Locator, type Page } from '@playwright/test';

export class ActionLogPage {
  readonly rows: Locator;
  readonly bot: Locator;
  readonly kind: Locator;
  readonly outcome: Locator;
  readonly range: Locator;
  readonly next: Locator;
  readonly empty: Locator;
  readonly noMatch: Locator;
  readonly clear: Locator;
  readonly failure: Locator;
  readonly tryAgain: Locator;

  constructor(private readonly page: Page) {
    this.rows = page.getByRole('list', { name: 'Actions' }).getByRole('listitem');
    this.bot = page.getByRole('combobox', { name: 'Bot' });
    this.kind = page.getByRole('combobox', { name: 'Kind' });
    this.outcome = page.getByRole('combobox', { name: 'Outcome' });
    this.range = page.getByRole('status').filter({ hasText: /^\s*[\d,]+–[\d,]+ of [\d,]+\s*$/ });
    this.next = page.getByRole('button', { name: 'Next page' });
    this.empty = page.getByText('No actions yet');
    this.noMatch = page.getByRole('main').filter({ hasText: 'No entries match' });
    this.clear = page.getByRole('button', { name: 'Clear filters' });
    this.failure = page.getByRole('main').getByRole('alert').filter({ hasText: 'The action log didn’t load.' });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
  }

  row(text: string): Locator {
    return this.rows.filter({ hasText: text });
  }

  /** Each by the words of its option. */
  async filter({ bot, kind, outcome }: { bot?: string; kind?: string; outcome?: string }): Promise<void> {
    if (bot) await this.bot.selectOption(bot);
    if (kind) await this.kind.selectOption(kind);
    if (outcome) await this.outcome.selectOption(outcome);
  }

  async open(): Promise<void> {
    await this.page.goto(new URL('/log', this.page.url()).href);
  }
}
