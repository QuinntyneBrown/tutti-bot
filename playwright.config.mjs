import { defineConfig, devices } from '@playwright/test';

// Each test serves its own temporary site on a free port; see tests/support/site.mjs.
export default defineConfig({
  testDir: 'tests',
  fullyParallel: true,
  forbidOnly: true,
  reporter: 'list',
  projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'] } }],
});
