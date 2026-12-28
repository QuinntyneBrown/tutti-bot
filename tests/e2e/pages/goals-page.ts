import { type Locator, type Page } from '@playwright/test';

export class GoalsPage {
  readonly heading: Locator;
  readonly addGoal: Locator;
  readonly empty: Locator;
  readonly goals: Locator;
  readonly failure: Locator;
  readonly tryAgain: Locator;
  readonly dialog: Locator;
  readonly title: Locator;
  readonly description: Locator;
  readonly status: Locator;
  readonly followUpOn: Locator;
  readonly place: Locator;
  /** Says that the bot wants to change a goal. */
  readonly changeWaiting: Locator;
  readonly review: Locator;
  readonly save: Locator;
  readonly delete: Locator;
  /** Asks before a goal is deleted. */
  readonly question: Locator;
  /** Why the dialog did not save. */
  readonly refusal: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1 });
    this.addGoal = page.getByRole('button', { name: 'Add goal', exact: true });
    this.empty = page.getByText('No goals yet');
    this.goals = page.getByRole('list', { name: 'Goals' }).getByRole('listitem');
    this.failure = page.getByRole('main').getByRole('alert').filter({ hasText: 'Goals didn’t load' });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
    this.dialog = page.getByRole('dialog', { name: /^(Add a|Edit) goal$/ });
    this.title = this.dialog.getByRole('textbox', { name: 'Title' });
    this.description = this.dialog.getByRole('textbox', { name: 'Description' });
    this.status = this.dialog.getByLabel('Status');
    this.followUpOn = this.dialog.getByLabel('Follow-up date (optional)');
    this.place = this.dialog.getByLabel('Place in the list');
    this.delete = this.dialog.getByRole('button', { name: 'Delete…' });
    this.question = page.getByRole('dialog', { name: /^Delete .*\?$/ });
    this.changeWaiting = page.locator('tutti-banner').filter({ hasText: 'wants to change' }).locator('p');
    this.review = page.getByRole('main').getByRole('button', { name: 'Review' });
    this.save = this.dialog.getByRole('button', { name: 'Save goal' });
    this.refusal = this.dialog.getByRole('alert');
  }

  /** The warning that a goal came from outside text. */
  unconfirmed(title: string): Locator {
    return this.page.locator('tutti-inline-message').filter({ hasText: `“${title}”` });
  }

  async confirm(title: string): Promise<void> {
    await this.unconfirmed(title).getByRole('button', { name: 'Confirm goal' }).click();
  }

  async open(botName: string): Promise<void> {
    await this.page.getByRole('region', { name: botName }).getByRole('link', { name: 'Set up' }).click();
    await this.page.getByRole('tab', { name: 'Goals' }).click();
  }

  /** Returns the ID the host gave the goal. */
  async add(title: string, description = ''): Promise<string> {
    await this.addGoal.click();
    await this.title.fill(title);
    await this.description.fill(description);
    const [added] = await Promise.all([
      this.page.waitForResponse(
        (response) => response.request().method() === 'POST' && response.url().endsWith('/goals'),
      ),
      this.save.click(),
    ]);
    await this.dialog.waitFor({ state: 'hidden' });
    return (await added.json()).id;
  }

  async edit(title: string, change: { title?: string; status?: string }): Promise<void> {
    await this.goal(title).getByRole('button').click();
    if (change.title !== undefined) await this.title.fill(change.title);
    if (change.status !== undefined) await this.status.selectOption(change.status);
    await this.save.click();
  }

  /** `place` counts from 1. */
  async move(title: string, place: number): Promise<void> {
    await this.goal(title).getByRole('button').click();
    await this.place.selectOption(`${place}`);
    await this.save.click();
    await this.dialog.waitFor({ state: 'hidden' });
  }

  async remove(title: string): Promise<void> {
    await this.goal(title).getByRole('button').click();
    await this.delete.click();
    await this.question.getByRole('button', { name: 'Delete goal' }).click();
  }

  goal(title: string): Locator {
    return this.goals.filter({ hasText: title });
  }
}
