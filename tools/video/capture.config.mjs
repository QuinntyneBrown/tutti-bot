import { fileURLToPath } from 'node:url';
import root from '../../playwright.config.mjs';

const journeys = root.projects.find(project => project.name === 'journeys');
export default {
  ...root,
  testDir: fileURLToPath(new URL('../../tests', import.meta.url)),
  workers: 1,
  outputDir: fileURLToPath(new URL('./.cache/results', import.meta.url)),
  projects: [{
    ...journeys,
    testDir: fileURLToPath(new URL('../../tests/e2e/journeys', import.meta.url)),
    use: {
      ...journeys.use,
      viewport: { width: 1920, height: 1080 },
      deviceScaleFactor: 1.5,
      screenshot: 'on',
    },
  }],
};
