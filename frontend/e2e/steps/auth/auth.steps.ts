import { Page, Route, expect } from '@playwright/test';
import { Given, Then, When } from '../../support/bdd';

interface MockToken {
  id: string;
  name: string;
  keyId: string;
  createdAt: string;
  lastUsedAt: string | null;
}

interface MockServer {
  account: { username: string; password: string } | undefined;
  signedIn: boolean;
  tokens: MockToken[];
}

function jsonResponse(route: Route, body: unknown, status = 200): Promise<void> {
  return route.fulfill({ status, contentType: 'application/json', body: JSON.stringify(body) });
}

function readJson(route: Route): Record<string, string> {
  return route.request().postDataJSON() as Record<string, string>;
}

function handleAuth(server: MockServer, route: Route, path: string): Promise<void> | undefined {
  if (path === '/mgmt/auth/status') {
    return jsonResponse(route, {
      setupRequired: server.account === undefined,
      authenticated: server.signedIn,
      username: server.signedIn ? (server.account?.username ?? null) : null,
    });
  }
  if (path === '/mgmt/auth/setup') {
    const body = readJson(route);
    server.account = { username: body['username'] ?? '', password: body['password'] ?? '' };
    server.signedIn = true;
    return route.fulfill({ status: 204 });
  }
  if (path === '/mgmt/auth/login') {
    const body = readJson(route);
    const valid =
      body['username'] === server.account?.username && body['password'] === server.account?.password;
    server.signedIn = valid;
    return valid ? route.fulfill({ status: 204 }) : jsonResponse(route, { code: 'invalid_credentials' }, 401);
  }
  if (path === '/mgmt/auth/password') {
    return route.fulfill({ status: 204 });
  }
  return undefined;
}

function handleTokens(server: MockServer, route: Route, path: string): Promise<void> | undefined {
  if (path !== '/mgmt/api-tokens') {
    return undefined;
  }
  if (route.request().method() === 'POST') {
    const body = readJson(route);
    const token: MockToken = {
      id: `token-${String(server.tokens.length + 1)}`,
      name: body['name'] ?? '',
      keyId: `key-${String(server.tokens.length + 1)}`,
      createdAt: '2030-01-01T00:00:00Z',
      lastUsedAt: null,
    };
    server.tokens.push(token);
    return jsonResponse(route, {
      id: token.id,
      name: token.name,
      keyId: token.keyId,
      secret: 'generic-secret',
    });
  }
  return jsonResponse(route, server.tokens);
}

function handleSettings(route: Route, path: string): Promise<void> | undefined {
  if (path === '/mgmt/settings') {
    return jsonResponse(route, {
      refreshMinSeconds: 60,
      refreshMaxSeconds: 3600,
      retentionHours: 1,
      timeZone: 'Europe/Amsterdam',
      sleepScreenViewId: null,
      nothingScheduledScreenViewId: null,
      baseUrl: 'https://eink.example.test',
    });
  }
  if (path === '/mgmt/apps') {
    return jsonResponse(route, []);
  }
  return undefined;
}

async function mockServer(page: Page, server: MockServer): Promise<void> {
  await page.route('**/mgmt/**', (route) => {
    const path = new URL(route.request().url()).pathname;
    const handled =
      handleAuth(server, route, path) ?? handleTokens(server, route, path) ?? handleSettings(route, path);
    return handled ?? jsonResponse(route, {}, 404);
  });
}

Given('the server has no account yet', async ({ page }) => {
  await mockServer(page, { account: undefined, signedIn: false, tokens: [] });
});

Given(
  'the server has the account {string} with password {string}',
  async ({ page }, username: string, password: string) => {
    await mockServer(page, { account: { username, password }, signedIn: false, tokens: [] });
  },
);

Given(
  'I am signed in as {string} with password {string}',
  async ({ page }, username: string, password: string) => {
    await mockServer(page, { account: { username, password }, signedIn: true, tokens: [] });
  },
);

When('I fill in {string} with {string}', async ({ page }, label: string, value: string) => {
  await page.getByLabel(label, { exact: true }).fill(value);
});

When('I press {string}', async ({ page }, name: string) => {
  await page.getByRole('button', { name, exact: true }).click();
});

Then('I see the text {string}', async ({ page }, text: string) => {
  await expect(page.getByText(text, { exact: true }).first()).toBeVisible();
});

Then('I do not see the text {string}', async ({ page }, text: string) => {
  await expect(page.getByText(text, { exact: true })).toHaveCount(0);
});

Then('the token list shows {string}', async ({ page }, name: string) => {
  await expect(page.getByRole('table').getByRole('cell', { name, exact: true })).toBeVisible();
});
