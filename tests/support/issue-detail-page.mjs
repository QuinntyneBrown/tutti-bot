/** Page object for the document pane: the open issue or linked document. */
export class IssueDetailPage {
  constructor(page) {
    this.page = page;
    this.pane = page.getByRole('main');
    this.heading = this.pane.getByRole('heading', { level: 1 });
    this.path = this.pane.locator('.toolbar__path');
    this.back = this.pane.getByRole('button', { name: 'Back to issue' });
    this.done = this.pane.getByRole('checkbox', { name: 'Done', exact: true });
    this.notDone = this.pane.getByRole('checkbox', { name: 'Not done' });
  }

  line(text) {
    return this.pane.getByRole('paragraph').filter({ hasText: text });
  }

  async follow(linkName) {
    await this.pane.getByRole('link', { name: linkName }).click();
  }
}
