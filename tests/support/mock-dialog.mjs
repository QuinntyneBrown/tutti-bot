/** Page object for the open dialog or drawer: the topmost one that is not inert. */
export class MockDialog {
  constructor(page) {
    this.page = page;
    this.panel = page.locator('[role="dialog"]:not([inert] *)').last();
    this.close = this.panel.getByRole('button', { name: 'Close', exact: true });
  }

  holdsFocus() {
    return this.panel.evaluate((panel) => panel === document.activeElement || panel.contains(document.activeElement));
  }

  /** How many elements outside the open panel can still take focus, leaving the mock bar aside. */
  reachableBehind() {
    return this.panel.evaluate(
      (panel) =>
        [...document.querySelectorAll('.app button, .app a[href], .app input, .app select, .app textarea')].filter(
          (element) => !panel.contains(element) && !element.closest('[inert]'),
        ).length,
    );
  }

  stops() {
    return this.panel.locator('a[href], button:enabled, input:enabled, select:enabled, textarea:enabled').count();
  }

  async press(key) {
    await this.page.keyboard.press(key);
  }
}
