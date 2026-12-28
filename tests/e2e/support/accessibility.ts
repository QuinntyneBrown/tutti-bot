import AxeBuilder from '@axe-core/playwright';
import { expect, type Page } from '@playwright/test';

/** The automated WCAG 2.2 AA check, in both themes, which follow the system while none is chosen. */
export async function expectAccessible(page: Page): Promise<void> {
  for (const colorScheme of ['dark', 'light'] as const) {
    await page.emulateMedia({ colorScheme, reducedMotion: 'reduce' });
    await settled(page);
    const results = await new AxeBuilder({ page })
      .withTags(['wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa', 'wcag22aa'])
      .analyze();
    const found = results.violations.map(
      ({ id, nodes }) => `${colorScheme} ${id}: ${nodes.map((node) => node.target).join(', ')}`,
    );
    expect(found).toEqual([]);
  }
}

/** Colours read half way through a fade are not the screen's colours, so entrances and theme changes end first. */
async function settled(page: Page): Promise<void> {
  await page.evaluate(async () => {
    const frame = () => new Promise((done) => requestAnimationFrame(done));
    await frame();
    await frame();
    // Force a style recalc so theme-switch transitions register before we await them.
    void getComputedStyle(document.documentElement).backgroundColor;
    const finite = document.getAnimations({ subtree: true }).filter((animation) => animation.effect?.getTiming().iterations !== Infinity);
    await Promise.all(finite.map((animation) => animation.finished.catch(() => undefined)));
    await document.fonts.ready;
    await new Promise((done) => setTimeout(done, 150));
    await frame();
  });
}
