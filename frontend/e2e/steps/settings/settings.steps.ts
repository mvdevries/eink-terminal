import { Locator, Page, Route, expect } from '@playwright/test';
import { Given, Then, When } from '../../support/bdd';

interface StoredSettings {
  refreshMinSeconds: number;
  refreshMaxSeconds: number;
  retentionHours: number;
  timeZone: string;
  sleepScreenViewId: string | null;
  nothingScheduledScreenViewId: string | null;
  baseUrl: string;
}

const APP_PATH = /^\/mgmt\/apps(\/([^/]+))?$/;
const MAIN_BUNDLE = /\/main[^/]*\.js(\?.*)?$/;

function aStoredSettings(): StoredSettings {
  return {
    refreshMinSeconds: 60,
    refreshMaxSeconds: 3600,
    retentionHours: 1,
    timeZone: 'Europe/Amsterdam',
    sleepScreenViewId: null,
    nothingScheduledScreenViewId: null,
    baseUrl: 'https://eink.example.test',
  };
}

function respond(route: Route, body: unknown): Promise<void> {
  return route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify(body) });
}

function appSummary(appName: string): Record<string, unknown> {
  return {
    id: 'app-sample',
    slug: 'sample',
    name: appName,
    version: '1.0.0',
    status: 'ok',
    lastError: null,
    viewCount: 1,
    usedInCount: 0,
  };
}

function appDetail(appName: string, viewName: string): Record<string, unknown> {
  return {
    ...appSummary(appName),
    dataTtlSeconds: null,
    files: [],
    secretKeysSet: [],
    secretsSchema: [],
    settings: null,
    settingsSchema: [],
    source: { type: 'zip', originalFileName: 'sample.zip', importedAt: '2026-01-01T00:00:00Z' },
    usedIn: [],
    views: [{ id: 'view-sample', key: 'full', name: viewName, template: 'full' }],
  };
}

function screenChoice(page: Page, screenLabel: string): Locator {
  return page.locator('eink-screen-choice').filter({ has: page.getByLabel(screenLabel, { exact: true }) });
}

Given('the server has stored settings', async ({ page }) => {
  let stored = aStoredSettings();
  await page.route('**/mgmt/settings', async (route) => {
    if (route.request().method() === 'PUT') {
      stored = { ...stored, ...(route.request().postDataJSON() as Partial<StoredSettings>) };
    }
    await respond(route, stored);
  });
});

Given(
  'the server has an app named {string} with the view {string}',
  async ({ page }, appName: string, viewName: string) => {
    await page.route(/\/mgmt\/apps(\/[^/?]+)?$/, async (route) => {
      const path = new URL(route.request().url()).pathname;
      const isDetail = APP_PATH.exec(path)?.[2] !== undefined;
      await respond(route, isDetail ? appDetail(appName, viewName) : [appSummary(appName)]);
    });
  },
);

When('I set the maximum refresh to {string}', async ({ page }, value: string) => {
  await page.getByLabel('Maximum refresh (seconds)').fill(value);
});

When(
  'I choose the app {string} with the view {string} for {string}',
  async ({ page }, appName: string, viewName: string, screenLabel: string) => {
    const choice = screenChoice(page, screenLabel);
    await choice.getByLabel(screenLabel, { exact: true }).selectOption({ label: 'App' });
    await choice.getByLabel('App', { exact: true }).selectOption({ label: appName });
    await choice.getByLabel('View', { exact: true }).selectOption({ label: viewName });
  },
);

When('I choose the theme {string}', async ({ page }, theme: string) => {
  await page.getByLabel('Theme', { exact: true }).selectOption({ label: theme });
});

When('I save the settings', async ({ page }) => {
  await page.getByRole('button', { name: 'Save changes' }).click();
});

When('I reload the page', async ({ page }) => {
  await page.reload();
});

When('I reload the page and the application does not start', async ({ page }) => {
  await page.route(MAIN_BUNDLE, (route) => route.abort());
  const blockedBundle = page.waitForEvent('requestfailed', (request) => MAIN_BUNDLE.test(request.url()));
  await page.reload();
  await blockedBundle;
});

Then('I see the settings confirmation {string}', async ({ page }, message: string) => {
  await expect(page.getByRole('status').filter({ hasText: message })).toBeVisible();
});

Then('the interface is shown in the dark theme', async ({ page }) => {
  await expect(page.locator('html')).toHaveCSS('color-scheme', 'dark');
});

Then('the browser bar has the dark colour', async ({ page }) => {
  await expect(page.locator('meta[data-theme-color="dark"]')).toHaveAttribute('media', 'all');
  await expect(page.locator('meta[data-theme-color="light"]')).toHaveAttribute('media', 'not all');
});

Then('the save button is disabled', async ({ page }) => {
  await expect(page.getByRole('button', { name: 'Save changes' })).toBeDisabled();
});

Then('the save button is enabled', async ({ page }) => {
  await expect(page.getByRole('button', { name: 'Save changes' })).toBeEnabled();
});

Then(
  'the screen {string} shows the app {string} with the view {string}',
  async ({ page }, screenLabel: string, appName: string, viewName: string) => {
    const choice = screenChoice(page, screenLabel);
    await expect(choice.getByLabel(screenLabel, { exact: true })).toHaveValue('app');
    await expect(choice.getByLabel('App', { exact: true }).locator('option:checked')).toHaveText(appName);
    await expect(choice.getByLabel('View', { exact: true }).locator('option:checked')).toHaveText(viewName);
  },
);

Then('the screen {string} shows the default screen', async ({ page }, screenLabel: string) => {
  const choice = screenChoice(page, screenLabel);
  await expect(choice.getByLabel(screenLabel, { exact: true })).toHaveValue('default');
});
