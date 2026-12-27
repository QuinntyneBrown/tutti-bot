/** Page object for the rail: the issue list, its filters and the progress figures. */
export class IssuesListPage {
  constructor(page) {
    this.page = page;
    this.rail = page.getByRole('complementary', { name: 'Issues' });
    this.rows = this.rail.getByRole('listitem');
    this.search = this.rail.getByRole('searchbox', { name: 'Search issues' });
    this.hideEpics = this.rail.getByRole('checkbox', { name: 'Hide epics' });
    this.completion = this.rail.getByRole('progressbar', { name: 'Issue completion' });
  }

  async goto(url) {
    await this.page.goto(url);
  }

  row(title) {
    return this.rows.filter({ hasText: title });
  }

  async select(title) {
    await this.row(title).getByRole('button').click();
  }

  async filterBy(status) {
    await this.rail.getByRole('button', { name: status, exact: true }).click();
  }

  figure(label) {
    return this.rail.getByText(label, { exact: true }).locator('xpath=following-sibling::strong');
  }
}
