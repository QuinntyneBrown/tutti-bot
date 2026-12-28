import { type Locator, type Page } from '@playwright/test';

export class SendAgainDialog {
  readonly dialog: Locator;
  readonly cancel: Locator;
  readonly confirm: Locator;
  readonly busy: Locator;

  constructor(page: Page) {
    this.dialog = page.getByRole('dialog', { name: 'Try sending again?' });
    this.cancel = this.dialog.getByRole('button', { name: 'Don’t send' });
    this.confirm = this.dialog.getByRole('button', { name: 'Make a new request' });
    this.busy = this.dialog.getByRole('button', { name: 'Making the request…' });
  }
}
