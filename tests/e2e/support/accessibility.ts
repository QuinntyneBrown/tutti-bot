import AxeBuilder from '@axe-core/playwright';
import { expect, type Page } from '@playwright/test';

/** The automated WCAG 2.2 AA check, in both themes, which follow the system while none is chosen. */
export async function expectAccessible(page: Page): Promise<void> {
  for (const colorScheme of ['dark', 'light'] as const) {
    await page.emulateMedia({ colorScheme, reducedMotion: 'reduce' });
    const results = await new AxeBuilder({ page })
      .withTags(['wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa', 'wcag22aa'])
      .analyze();
    const found = results.violations.map(
      ({ id, nodes }) => `${colorScheme} ${id}: ${nodes.map((node) => node.target).join(', ')}`,
    );
    expect(found).toEqual([]);
  }
}
