import { defineConfig, devices } from '@playwright/test';
import { defineBddConfig } from 'playwright-bdd';

const bddTestDir = defineBddConfig({
  features: 'e2e/features/**/*.feature',
  steps: ['e2e/steps/**/*.ts', 'e2e/support/bdd.ts'],
  outputDir: 'e2e/.features-gen',
});

const baseUrl = process.env['EINK_BASE_URL'] ?? 'http://localhost:4200/';

const widths = [
  { name: 'wide', viewport: { width: 1440, height: 900 }, touch: false },
  { name: 'narrow', viewport: { width: 390, height: 844 }, touch: true },
] as const;

const realStack = Boolean(process.env['EINK_REAL_STACK']);

const anyWidthTag = widths.map((width) => `@${width.name}`).join('|');

function runsOnWidth(widthName: (typeof widths)[number]['name']): RegExp {
  return new RegExp(`^(?!.*(?:${anyWidthTag})(?![\\w-]))|@${widthName}(?![\\w-])`);
}

export default defineConfig({
  fullyParallel: true,
  forbidOnly: Boolean(process.env['CI']),
  retries: process.env['CI'] ? 1 : 0,
  reporter: process.env['CI'] ? [['list'], ['html', { open: 'never' }]] : 'list',
  use: {
    baseURL: baseUrl,
    trace: 'retain-on-failure',
    screenshot: 'only-on-failure',
  },
  ...(process.env['EINK_BASE_URL'] || realStack
    ? {}
    : {
        webServer: {
          command: 'npm start',
          url: baseUrl,
          reuseExistingServer: !process.env['CI'],
          timeout: 180_000,
        },
      }),
  projects: realStack
    ? [
        {
          name: 'real-stack-chromium',
          testDir: bddTestDir,
          grep: /@real-stack(?![\w-])/,
          fullyParallel: false,
          workers: 1,
          use: { ...devices['Desktop Chrome'], viewport: widths[0].viewport },
        },
      ]
    : widths.map((width) => ({
        name: `${width.name}-chromium`,
        testDir: bddTestDir,
        grep: runsOnWidth(width.name),
        grepInvert: /@real-stack(?![\w-])/,
        use: {
          ...devices['Desktop Chrome'],
          viewport: width.viewport,
          hasTouch: width.touch,
        },
      })),
});
