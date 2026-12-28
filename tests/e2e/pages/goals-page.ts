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
  readonly save: Locator;
  /** Why the dialog did not save. */
  readonly refusal: Locator;

  constructor(private readonly page: Page) {
    this.heading = page.getByRole('heading', { level: 1 });
    this.addGoal = page.getByRole('button', { name: 'Add goal', exact: true });
    this.empty = page.getByText('No goals yet');
    this.goals = page.getByRole('list', { name: 'Goals' }).getByRole('listitem');
    this.failure = page.getByRole('main').getByRole('alert').filter({ hasText: 'Goals didn’t load' });
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
    this.dialog = page.getByRole('dialog', { name: 'Add a goal' });
    this.title = this.dialog.getByRole('textbox', { name: 'Title' });
    this.description = this.dialog.getByRole('textbox', { name: 'Description' });
    this.status = this.dialog.getByLabel('Status');
    this.followUpOn = this.dialog.getByLabel('Follow-up date (optional)');
    this.save = this.dialog.getByRole('button', { name: 'Save goal' });
    this.refusal = this.dialog.getByRole('alert');
  }

  async open(botName: string): Promise<void> {
    await this.page.getByRole('region', { name: botName }).getByRole('link', { name: 'Set up' }).click();
    await this.page.getByRole('tab', { name: 'Goals' }).click();
  }

  async add(title: string, description = ''): Promise<void> {
    await this.addGoal.click();
    await this.title.fill(title);
    await this.description.fill(description);
    await this.save.click();
    await this.dialog.waitFor({ state: 'hidden' });
  }

  goal(title: string): Locator {
    return this.goals.filter({ hasText: title });
  }
}
