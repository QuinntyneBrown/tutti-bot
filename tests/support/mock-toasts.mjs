/** Page object for the toast region. */
export class MockToasts {
  constructor(page) {
    this.page = page;
    this.region = page.getByRole('status').and(page.locator('.toast-region'));
    this.toasts = this.region.locator('.toast');
  }

  holdsFocus() {
    return this.region.evaluate((region) => region.contains(document.activeElement));
  }

  async dismiss() {
    await this.region.getByRole('button', { name: 'Dismiss' }).first().click();
  }
}
