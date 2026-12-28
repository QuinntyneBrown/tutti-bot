import { type Locator, type Page } from '@playwright/test';

export class LimitsPage {
  readonly times: Locator;
  readonly noTimes: Locator;
  readonly newTime: Locator;
  readonly addTime: Locator;
  readonly folders: Locator;
  readonly noFolders: Locator;
  readonly newFolder: Locator;
  readonly addFolderButton: Locator;
  readonly subtitle: Locator;
  readonly limitReached: Locator;
  readonly refused: Locator;
  readonly discard: Locator;
  readonly save: Locator;
  readonly saved: Locator;
  readonly alert: Locator;
  readonly tryAgain: Locator;

  constructor(private readonly page: Page) {
    this.times = page.getByRole('list', { name: 'Research times' }).getByRole('listitem');
    this.noTimes = page.getByText('No research times.');
    this.newTime = page.getByLabel('New research time');
    this.addTime = page.getByRole('button', { name: 'Add time' });
    this.folders = page.getByRole('list', { name: 'Watched folders' }).getByRole('listitem');
    this.noFolders = page.getByText('No folders are watched.');
    this.newFolder = page.getByLabel('Folder path');
    this.addFolderButton = page.getByRole('button', { name: 'Watch folder' });
    this.subtitle = page.locator('.page-subtitle').first();
    this.limitReached = page.getByRole('main').getByRole('alert').filter({ hasText: 'call limit' });
    this.refused = page.getByRole('main').getByRole('alert').filter({ hasText: 'Nothing was saved.' });
    this.discard = page.getByRole('button', { name: 'Discard changes' });
    this.save = page.getByRole('button', { name: 'Save' });
    this.saved = page.locator('tutti-toast').filter({ hasText: 'Limits saved' });
    this.alert = page.getByRole('main').getByRole('alert');
    this.tryAgain = page.getByRole('button', { name: 'Try again' });
  }

  /** From the bots screen. */
  async open(botName: string): Promise<void> {
    await this.page.getByRole('region', { name: botName }).getByRole('link', { name: 'Set up' }).click();
    await this.page.getByRole('tab', { name: 'Schedule and limits' }).click();
  }

  /** By its label, such as "Calls a day". */
  number(label: string): Locator {
    return this.page.getByRole('spinbutton', { name: label });
  }

  /** `time` as "08:00". It is not saved yet. */
  async addResearchTime(time: string): Promise<void> {
    await this.newTime.fill(time);
    await this.addTime.click();
  }

  /** It is checked at once and not saved yet. */
  async addFolder(path: string): Promise<void> {
    await this.newFolder.fill(path);
    await this.addFolderButton.click();
  }

  removeFolder(path: string): Locator {
    return this.page.getByRole('button', { name: `Stop watching ${path}` });
  }

  removeTime(time: string): Locator {
    return this.page.getByRole('button', { name: `Remove ${time}` });
  }
}
