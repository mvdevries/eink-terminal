import { Page, expect } from '@playwright/test';
import { Given, Then, When } from '../../support/bdd';

const PIXEL_PNG = Buffer.from(
  'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==',
  'base64',
);

function renderSummary(id: string, minute: number) {
  return {
    id,
    viewId: 'view-1',
    appName: 'Sample app',
    viewName: 'Sample view',
    status: 'ok',
    durationMs: 120,
    createdAt: `2026-01-01T10:${String(minute).padStart(2, '0')}:00Z`,
  };
}

function renderDetail(id: string, filename: string, previousId: string | null, nextId: string | null) {
  return {
    id,
    viewId: 'view-1',
    slideViewId: 'slide-view-1',
    width: 800,
    height: 480,
    contentHash: `hash-${id}`,
    filename,
    durationMs: 120,
    status: 'ok',
    error: null,
    createdAt: '2026-01-01T10:00:00Z',
    expiresAt: '2026-01-08T10:00:00Z',
    previousId,
    nextId,
    previousCreatedAt: previousId === null ? null : '2026-01-01T09:55:00Z',
    nextCreatedAt: nextId === null ? null : '2026-01-01T10:05:00Z',
    appName: null,
    viewName: null,
    placementDayPlanName: null,
    placementStart: null,
    placementEnd: null,
  };
}

async function mockRenders(page: Page): Promise<void> {
  await page.route(/\/mgmt\/renders(\/[^?]*)?(\?.*)?$/, async (route) => {
    const path = new URL(route.request().url()).pathname;
    if (path === '/mgmt/renders') {
      await route.fulfill({
        json: { items: [renderSummary('render-2', 5), renderSummary('render-1', 0)], nextCursor: null },
      });
    } else if (path.endsWith('/image')) {
      await route.fulfill({ body: PIXEL_PNG, contentType: 'image/png' });
    } else if (path === '/mgmt/renders/render-2') {
      await route.fulfill({ json: renderDetail('render-2', 'file-2.png', 'render-1', null) });
    } else {
      await route.fulfill({ json: renderDetail('render-1', 'file-1.png', null, 'render-2') });
    }
  });
}

Given('the server has two renders', async ({ page }) => {
  await mockRenders(page);
});

Then('the history lists {int} renders', async ({ page }, count: number) => {
  await expect(page.locator('eink-render-card')).toHaveCount(count);
});

When('I open the first render in the history', async ({ page }) => {
  await page.locator('eink-render-card button').first().click();
});

Then('the render detail shows the file {string}', async ({ page }, filename: string) => {
  await expect(page.getByText(filename, { exact: true })).toBeVisible();
});

Then('the render detail offers a previous render', async ({ page }) => {
  await expect(page.getByRole('button', { name: /^← / })).toBeEnabled();
});
