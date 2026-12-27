import { defineConfig, devices } from '@playwright/test';

// Every test serves its own site or starts its own host on free ports, so two runs can share a computer.
export default defineConfig({
  testDir: 'tests',
  fullyParallel: true,
  forbidOnly: true,
  reporter: 'list',
  projects: [
    // The mocks and the issues viewer, over tests/support/site.mjs.
    { name: 'chromium', testMatch: '*.spec.mjs', use: { ...devices['Desktop Chrome'] } },
    // The product's browser journeys, against TuttiBot.TestHost.
    { name: 'journeys', testDir: 'tests/e2e/journeys', use: { ...devices['Desktop Chrome'] } },
  ],
});
