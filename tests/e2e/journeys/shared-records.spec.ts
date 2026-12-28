// Traces to: L2-023, L2-009
import { aBot } from '../data/a-bot';
import { BotsPage } from '../pages/bots-page';
import { RecordsPage } from '../pages/records-page';
import { expectAccessible } from '../support/accessibility';
import { expect, test } from '../support/tutti-bot-fixture';
import { expectUsableAtEveryWidth } from '../support/viewports';

test('edit a shared contact, search notes and confirm deletion', async ({ page }) => {
  await new BotsPage(page).create(aBot.name, aBot.purpose);
  const records = new RecordsPage(page);
  await records.open();
  await records.button('New contact').click();
  await records.field('Name').fill('Ada');
  await records.field('Note').fill('Teacher');
  await records.field('Follow-up date (optional)').fill('2032-05-01');
  await expect(page.getByRole('checkbox', { name: aBot.name })).toBeChecked();
  await expectAccessible(page);
  await records.button('Save').click();
  await expect(records.row('Ada')).toContainText('2032-05-01');
  await records.field('Search contacts').fill('Teacher');
  await records.row('Ada').click();
  await expect(page.getByRole('dialog')).toContainText('This app');
  await records.button('Edit').click();
  await records.field('Name').fill('Grace');
  await records.button('Save').click();
  await expect(records.row('Grace')).toBeVisible();
  await expectUsableAtEveryWidth(page, [records.row('Grace'), records.button('New contact')]);
  await expectAccessible(page);
  await records.row('Grace').click();
  await records.button('Delete').click();
  await records.button('Delete contact').click();
  await expect(records.row('Grace')).toHaveCount(0);
});

test('organisations and annual events survive a reload and link to contacts', async ({ page, tuttiBot }) => {
  await tuttiBot.sql("INSERT INTO contacts(id,name,notes,written_by,source,written_at) VALUES ('c730d99f-c555-44c2-96a5-5d1a32bcbfda','Ada','','owner','This app','2026-12-02T10:00:00.0000000Z')");
  const records = new RecordsPage(page);
  await records.open();
  await records.tab('Entities');
  await records.button('New entity').click();
  await records.field('Name').fill('Library');
  await records.field('Kind').fill('Community');
  await records.button('Save').click();
  await expect(records.row('Library')).toBeVisible();
  await records.tab('Life events');
  await records.button('New life event').click();
  await records.field('Title').fill('Birthday');
  await records.field('Date').fill('2001-06-01');
  await page.getByRole('checkbox', { name: 'Ada' }).check();
  await page.getByRole('checkbox', { name: 'Every year' }).check();
  await records.button('Save').click();
  await expect(records.row('Birthday')).toBeVisible();
  await page.reload();
  await records.row('Birthday').click();
  await expect(page.getByRole('dialog')).toContainText('Ada');
  await expect(page.getByRole('dialog')).toContainText('Every year');
  await page.keyboard.press('Escape');
  await records.tab('Contacts');
  await records.row('Ada').click();
  await expect(page.getByRole('dialog')).toContainText('Birthday');
  await expectAccessible(page);
});

test('only an explicit confirmation clears an outside source warning', async ({ page, tuttiBot }) => {
  await tuttiBot.sql("INSERT INTO contacts(id,name,notes,written_by,source,written_at,untrusted) VALUES ('c730d99f-c555-44c2-96a5-5d1a32bcbfda','Ada','','owner','Web page','2026-12-02T10:00:00.0000000Z',1)");
  const records = new RecordsPage(page);
  await records.open();
  await expect(records.row('Ada')).toContainText('Unconfirmed');
  await records.row('Ada').click();
  await expect(page.getByRole('dialog')).toContainText('Web page');
  await records.button('Confirm details').click();
  await expect(records.row('Ada')).not.toContainText('Unconfirmed');
  await page.reload();
  await expect(records.row('Ada')).toBeVisible();
  await expect(records.row('Ada')).not.toContainText('Unconfirmed');
});
