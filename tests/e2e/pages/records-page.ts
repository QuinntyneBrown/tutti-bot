import { type Page } from '@playwright/test';

export class RecordsPage {
  constructor(readonly page: Page) {}

  open() {
    return this.page.goto(new URL('/records/contacts', this.page.url()).href);
  }

  button(name: string) {
    return this.page.getByRole('button', { name, exact: true });
  }

  field(label: string) {
    return this.page.getByLabel(label, { exact: true });
  }

  row(name: string) {
    return this.page.getByRole('list', { name: 'Shared records' }).getByRole('button').filter({ hasText: name });
  }

  tab(name: string) {
    return this.page.getByRole('tab', { name }).click();
  }
}
