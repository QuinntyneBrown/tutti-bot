import { readFile, writeFile } from 'node:fs/promises';
import path from 'node:path';
import { expect, test } from '@playwright/test';
import { fixtures } from './support/fixtures.mjs';
import { IssueDetailPage } from './support/issue-detail-page.mjs';
import { IssuesListPage } from './support/issues-list-page.mjs';
import { repoRoot, serveSite } from './support/site.mjs';

let site;
test.afterEach(async () => {
  await site?.close();
  site = undefined;
});

async function open(page, files) {
  site = await serveSite(files);
  const list = new IssuesListPage(page);
  await list.goto(site.url);
  return { list, detail: new IssueDetailPage(page) };
}

test.describe('empty state', () => {
  test('says there are no issues and shows the index', async ({ page }) => {
    const { list, detail } = await open(page, {});

    await expect(page).toHaveTitle(/Tutti Bot Issues/);
    await expect(list.rail.getByText('No issues yet.')).toBeVisible();
    await expect(detail.heading).toHaveText('Tutti Bot issues');
    await expect(list.figure('Issues complete')).toHaveText('0 / 0 (0%)');
  });

  test('still says there are no issues under a status filter', async ({ page }) => {
    const { list } = await open(page, {});

    await list.filterBy('Open');

    await expect(list.rows).toHaveText(['No issues yet.']);
  });
});

test.describe('issue detail', () => {
  test('shows the title, each meta field on its own line and the path', async ({ page }) => {
    const { list, detail } = await open(page, fixtures);

    await list.select('Second slice');

    await expect(detail.heading).toHaveText('003 Second slice');
    await expect(detail.path).toHaveText('docs/issues/003-second-slice.md');
    const meta = detail.line('Status:');
    await expect(meta).toHaveText(/Status: Open\s+Type: Slice\s+Journey: Check progress\s+Effort: 3/);
    await expect(meta.locator('br')).toHaveCount(3);
    const row = list.row('Second slice');
    await expect(row).toContainText('#003');
    await expect(row).not.toContainText('003 Second');
    await expect(row).toContainText('Check progress');
    await expect(row).toContainText('3d');
  });

  test('labels epics and bugs, and can hide epics', async ({ page }) => {
    const { list } = await open(page, fixtures);

    await expect(list.row('Synthetic epic').getByText('Epic', { exact: true })).toBeVisible();
    await expect(list.row('Broken reply').getByText('Bug', { exact: true })).toBeVisible();
    await list.hideEpics.check();
    await expect(list.row('Synthetic epic')).toHaveCount(0);
  });
});

test.describe('dependencies', () => {
  test('opens a prerequisite and the parent epic, then returns', async ({ page }) => {
    const { list, detail } = await open(page, fixtures);
    await list.select('Second slice');

    await detail.follow('004');
    await expect(detail.heading).toHaveText('004 Broken reply');

    await detail.back.click();
    await detail.follow('001 — Synthetic epic');
    await expect(detail.heading).toHaveText('001 Synthetic epic');

    await detail.back.click();
    await expect(detail.heading).toHaveText('003 Second slice');
  });
});

test.describe('status', () => {
  test('filters by status', async ({ page }) => {
    const { list } = await open(page, fixtures);

    await list.filterBy('Completed');
    await expect(list.rows).toHaveCount(1);
    await expect(list.row('First slice')).toContainText('Completed');

    await list.filterBy('Open');
    await expect(list.row('First slice')).toHaveCount(0);
    await expect(list.rows).toHaveCount(3);
  });

  test('follows a change to the file without a reload', async ({ page }) => {
    const { list } = await open(page, fixtures);
    await expect(list.row('Broken reply')).toContainText('Open');
    const name = 'docs/issues/004-broken-reply.md';

    await expect(async () => {
      await writeFile(path.join(site.root, name), fixtures[name].replace('**Status:** Open', '**Status:** Completed'));
      await expect(list.row('Broken reply')).toContainText('Completed', { timeout: 1000 });
    }).toPass();
  });
});

test.describe('completion', () => {
  test('counts issues other than epics, their effort and their checklists', async ({ page }) => {
    const { list, detail } = await open(page, fixtures);

    await expect(list.figure('Issues complete')).toHaveText('1 / 3 (33%)');
    await expect(list.completion).toHaveAttribute('aria-valuenow', '33');
    await expect(list.figure('Effort done')).toHaveText('2 / 5.5 days');
    await expect(list.figure('Checklist')).toHaveText('3 / 4');
    await expect(list.figure('Epics')).toHaveText('1');
    await expect(list.row('Second slice')).toContainText('1/2');

    await list.select('Second slice');
    await expect(detail.done).toHaveCount(1);
    await expect(detail.notDone).toHaveCount(1);
  });
});

test('local folder mode reads the same fields from disk', async ({ page }) => {
  site = await serveSite(fixtures);
  await page.route('**/api/**', (route) => route.abort());
  const list = new IssuesListPage(page);
  await list.goto(site.url);

  await page.locator('input[type="file"]').setInputFiles(path.join(site.root, 'docs'));

  await expect(list.row('Second slice')).toContainText('Check progress');
  await expect(list.row('Broken reply')).toContainText('Bug');
  await expect(list.figure('Effort done')).toHaveText('2 / 5.5 days');
});

test('lists an issue filled in from TEMPLATE.md', async ({ page }) => {
  const template = await readFile(path.join(repoRoot, 'docs/issues/TEMPLATE.md'), 'utf8');
  const filled = template
    .replace('# NNN Title', '# 001 Filled from the template')
    .replace('<exact name in docs/journeys.md>', 'Manage memory')
    .replace('<days>', '2')
    .replace(/^- (Parent epic|Depends on) .*\n/gm, '');

  const { list } = await open(page, { 'docs/issues/001-filled.md': filled });

  const row = list.row('Filled from the template');
  await expect(row).toContainText('Open');
  await expect(row).toContainText('Manage memory');
  await expect(row).toContainText('2d');
  await expect(row).toContainText('0/1');
});

test('serves no document outside docs/', async ({ request }) => {
  site = await serveSite({ 'secret.md': '# Not a document' });

  for (const target of ['../../secret.md', 'docs/../secret.md']) {
    const response = await request.get(`${site.url}api/doc?path=${encodeURIComponent(target)}`);
    expect(response.status(), target).toBe(400);
  }
});
