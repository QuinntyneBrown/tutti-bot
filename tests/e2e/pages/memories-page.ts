import { type Locator, type Page } from '@playwright/test';

export class MemoriesPage {
  readonly heading: Locator;
  readonly items: Locator;
  readonly bot: Locator;
  readonly range: Locator;
  readonly next: Locator;
  readonly previous: Locator;
  readonly empty: Locator;
  readonly loading: Locator;
  readonly failure: Locator;
  readonly tryAgain: Locator;
  readonly dialog: Locator;
  readonly text: Locator;
  readonly save: Locator;
  readonly question: Locator;
  readonly keep: Locator;
  readonly confirmDelete: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1, name: 'Memories' });
    this.items = page.getByRole('list', { name: /’s memories$/ }).getByRole('listitem');
    this.bot = page.getByRole('combobox', { name: 'Bot' });
    this.range = page.getByRole('status').filter({ hasText: /^\s*\d+–\d+ of \d+\s*$/ });
    this.next = page.getByRole('button', { name: 'Next page' });
    this.previous = page.getByRole('button', { name: 'Previous page' });
    this.empty = page.getByText('Nothing remembered yet');
    this.loading = page.getByRole('status', { name: 'Loading memories' });
    this.failure = page.getByRole('main').getByRole('alert').filter({ hasText: 'Memories didn’t load.' });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
    this.dialog = page.getByRole('dialog', { name: 'Correct this memory' });
    this.text = this.dialog.getByRole('textbox', { name: 'Memory' });
    this.save = this.dialog.getByRole('button', { name: 'Save correction' });
    this.question = page.getByRole('dialog', { name: 'Delete this memory?' });
    this.keep = this.question.getByRole('button', { name: 'Keep it' });
    this.confirmDelete = this.question.getByRole('button', { name: 'Delete memory' });
  }

  correctButton(text: string): Locator {
    return this.page.getByRole('button', { name: `Correct: ${text}` });
  }

  async correct(from: string, to: string): Promise<void> {
    await this.correctButton(from).click();
    await this.text.fill(to);
    await this.save.click();
  }

  deleteButton(text: string): Locator {
    return this.page.getByRole('button', { name: `Delete: ${text}` });
  }

  async delete(text: string): Promise<void> {
    await this.deleteButton(text).click();
    await this.confirmDelete.click();
  }

  item(text: string): Locator {
    return this.items.filter({ hasText: text });
  }

  /** Of the first bot. */
  async open(): Promise<void> {
    await this.page.goto(new URL('/memories', this.page.url()).href);
    await this.heading.waitFor();
  }
}
