import { expect, type Locator, type Page } from '@playwright/test';

export const WIDTHS = [360, 576, 768, 992, 1200];

/** The viewport check of docs/detailed-designs/testing.md: no sideways scroll, every control usable. */
export async function expectUsableAtEveryWidth(page: Page, controls: Locator[]): Promise<void> {
  for (const width of WIDTHS) {
    await page.setViewportSize({ width, height: 800 });
    const overflow = await page.evaluate(
      () => document.documentElement.scrollWidth - document.documentElement.clientWidth,
    );
    expect(overflow, `sideways scroll at ${width} px`).toBeLessThanOrEqual(0);
    for (const control of controls) {
      await control.scrollIntoViewIfNeeded();
      await expect(control, `at ${width} px`).toBeInViewport();
      await control.click({ trial: true });
    }
  }
}
