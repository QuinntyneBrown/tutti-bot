import { chromium } from 'playwright';
import { pathToFileURL } from 'node:url';
import { fileURLToPath } from 'node:url';
import { join } from 'node:path';
import assert from 'node:assert/strict';

const folder = fileURLToPath(new URL('.', import.meta.url));
const browser = await chromium.launch();
try {
  const page = await browser.newPage({viewport:{width:1920,height:1080}, offline:true});
  await page.goto(pathToFileURL(join(folder,'report.html')).href);
  await page.evaluate(() => document.fonts.ready);
  const buttons = page.getByRole('button');
  assert.equal(await buttons.count(),9);
  for (let i=0;i<9;i++) {
    const button=buttons.nth(i);
    await button.click();
    assert.equal(await button.getAttribute('aria-current'),'true');
    assert.equal(await page.locator('section:visible').getAttribute('data-name'),await button.innerText());
    assert.equal(await page.evaluate(()=>document.body.scrollHeight),1080);
    const box=await button.boundingBox();
    console.log(i, (box.x+box.width/2)/1920,(box.y+box.height/2)/1080,await page.evaluate(()=>document.body.scrollHeight));
    await page.screenshot({path:join(folder,'tab-'+i+'.png')});
  }
} finally {await browser.close()}
