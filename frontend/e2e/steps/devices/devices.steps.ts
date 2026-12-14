import { Page, Route, expect } from '@playwright/test';
import { Given, Then, When } from '../../support/bdd';

interface DeviceRecord {
  id: string;
  macAddress: string;
  name: string | null;
  model: string;
  friendlyId: string;
  pairingStatus: 'pending' | 'claimed';
  batteryPercent: number | null;
  wifiRssi: number | null;
  firmwareVersion: string | null;
  refreshRateSeconds: number | null;
  lastSeenAt: string | null;
  sleepUntil: string | null;
  scheduleId: string | null;
}

interface QuickCycleRecord {
  enabled: boolean;
  viewIds: string[];
  timeoutSeconds: number;
}

interface MgmtState {
  devices: DeviceRecord[];
  quickCycle: QuickCycleRecord;
}

interface CatalogApp {
  id: string;
  name: string;
  views: { id: string; name: string }[];
}

const DEVICE_PATH = /^\/mgmt\/devices\/([^/]+)(\/(logs|current|claim|quick-cycle))?$/;
const APP_PATH = /^\/mgmt\/apps\/([^/]+)$/;

const CATALOG: readonly CatalogApp[] = [
  { id: 'app-weather', name: 'Weather', views: [{ id: 'view-today', name: 'Today' }] },
  { id: 'app-clock', name: 'Clock', views: [{ id: 'view-large', name: 'Large' }] },
];

function aRecord(overrides: Partial<DeviceRecord>): DeviceRecord {
  return {
    id: 'device-one',
    macAddress: '00:00:00:00:00:01',
    name: 'Test device',
    model: 'test-model',
    friendlyId: 'ABC123',
    pairingStatus: 'claimed',
    batteryPercent: 80,
    wifiRssi: -60,
    firmwareVersion: '1.0.0',
    refreshRateSeconds: 600,
    lastSeenAt: new Date().toISOString(),
    sleepUntil: null,
    scheduleId: 'schedule-one',
    ...overrides,
  };
}

function respond(route: Route, body: unknown, status = 200): Promise<void> {
  return route.fulfill({ status, contentType: 'application/json', body: JSON.stringify(body) });
}

function anEmptyQuickCycle(): QuickCycleRecord {
  return { enabled: false, viewIds: [], timeoutSeconds: 30 };
}

function appSummary(app: CatalogApp): Record<string, unknown> {
  return {
    id: app.id,
    slug: app.id,
    name: app.name,
    version: '1.0.0',
    status: 'ok',
    lastError: null,
    viewCount: app.views.length,
    usedInCount: 0,
  };
}

function appDetail(app: CatalogApp): unknown {
  return {
    ...appSummary(app),
    dataTtlSeconds: null,
    files: [],
    secretKeysSet: [],
    secretsSchema: [],
    settings: null,
    settingsSchema: [],
    source: { type: 'zip', originalFileName: `${app.id}.zip`, importedAt: '2026-01-01T00:00:00Z' },
    usedIn: [],
    views: app.views.map((view) => ({ id: view.id, key: view.id, name: view.name, template: 'full' })),
  };
}

function handleAppRoute(route: Route, path: string): Promise<void> {
  const app = CATALOG.find((candidate) => candidate.id === APP_PATH.exec(path)?.[1]);
  if (app === undefined) {
    return respond(route, { code: 'app.not_found' }, 404);
  }
  return respond(route, appDetail(app));
}

function handleQuickCycleRoute(route: Route, state: MgmtState): Promise<void> {
  if (route.request().method() === 'PUT') {
    state.quickCycle = route.request().postDataJSON() as QuickCycleRecord;
  }
  return respond(route, state.quickCycle);
}

function handleDeviceRoute(route: Route, state: MgmtState, path: string): Promise<void> {
  const match = DEVICE_PATH.exec(path);
  const device = state.devices.find((candidate) => candidate.id === match?.[1]);
  const kind = match?.[3];
  const method = route.request().method();
  if (device === undefined) {
    return respond(route, { code: 'device.notFound' }, 404);
  }
  if (kind === 'logs') {
    return respond(route, [
      { id: 'log-one', timestamp: new Date().toISOString(), level: 'info', message: 'Display refreshed' },
    ]);
  }
  if (kind === 'quick-cycle') {
    return handleQuickCycleRoute(route, state);
  }
  if (kind === 'current') {
    return respond(route, {
      renderId: null,
      filename: null,
      renderedAt: null,
      refreshRateSeconds: 600,
      kind: 'nothingScheduled',
      sleepUntil: null,
    });
  }
  if (method === 'POST' || method === 'PUT') {
    const body = route.request().postDataJSON() as { name: string };
    device.name = body.name;
    device.pairingStatus = 'claimed';
  }
  return respond(route, device);
}

async function installMgmt(page: Page, state: MgmtState): Promise<void> {
  await page.route('**/mgmt/**', (route) => {
    const path = new URL(route.request().url()).pathname;
    if (path === '/mgmt/auth/status') {
      return respond(route, { setupRequired: false, authenticated: true, username: 'owner' });
    }
    if (path === '/mgmt/devices') {
      return respond(route, state.devices);
    }
    if (path === '/mgmt/apps') {
      return respond(route, CATALOG.map(appSummary));
    }
    if (APP_PATH.test(path)) {
      return handleAppRoute(route, path);
    }
    if (path === '/mgmt/settings') {
      return respond(route, {
        baseUrl: 'http://localhost:5080',
        nothingScheduledScreenViewId: null,
        refreshMaxSeconds: 3600,
        refreshMinSeconds: 60,
        retentionHours: 1,
        sleepScreenViewId: null,
        timeZone: 'UTC',
      });
    }
    return handleDeviceRoute(route, state, path);
  });
}

Given('a paired device named {string}', async ({ page }, name: string) => {
  await installMgmt(page, { devices: [aRecord({ name })], quickCycle: anEmptyQuickCycle() });
});

Given('a pending device with the address {string}', async ({ page }, address: string) => {
  await installMgmt(page, {
    devices: [aRecord({ id: 'device-pending', macAddress: address, name: null, pairingStatus: 'pending' })],
    quickCycle: anEmptyQuickCycle(),
  });
});

Then('I see the device card {string}', async ({ page }, name: string) => {
  await expect(page.getByRole('article', { name, exact: true })).toBeVisible();
});

When('I open the device {string}', async ({ page }, name: string) => {
  await page.getByRole('article', { name, exact: true }).click();
});

Then('I am on the detail screen of {string}', async ({ page }, name: string) => {
  await expect(page).toHaveURL((url) => url.pathname.startsWith('/device/'));
  await expect(page.getByRole('heading', { level: 1, name })).toBeVisible();
});

Then('I see the log line {string}', async ({ page }, message: string) => {
  await expect(page.getByRole('cell', { name: message })).toBeVisible();
});

When('I rename the device to {string}', async ({ page }, name: string) => {
  await page.getByLabel('Name', { exact: true }).fill(name);
  await page.getByRole('button', { name: 'Rename' }).click();
});

Then('I see the pending device {string}', async ({ page }, address: string) => {
  await expect(page.getByText(address)).toBeVisible();
});

When('I claim the pending device as {string}', async ({ page }, name: string) => {
  await page.getByLabel('Name', { exact: true }).fill(name);
  await page.getByRole('button', { name: 'Claim' }).click();
});

Then('I see the claim confirmation for {string}', async ({ page }, name: string) => {
  await expect(page.getByRole('status').filter({ hasText: name })).toBeVisible();
});

When('I turn on {string}', async ({ page }, label: string) => {
  await page.getByRole('checkbox', { name: label }).check();
});

When('I add the screen {string} to the button cycle', async ({ page }, screen: string) => {
  await page.getByLabel('Add a screen', { exact: true }).selectOption({ label: screen });
});

Then('the button cycle shows {string} then {string}', async ({ page }, first: string, second: string) => {
  const list = page.getByRole('list', { name: 'Screens in the button cycle, in order' });
  const screens = list.getByRole('listitem');
  await expect(screens).toHaveCount(2);
  await expect(screens.nth(0)).toContainText(first);
  await expect(screens.nth(1)).toContainText(second);
});
