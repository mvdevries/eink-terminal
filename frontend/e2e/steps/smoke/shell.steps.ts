import { expect } from '@playwright/test';
import { Then, When } from '../../support/bdd';

When('I open the address {string}', async ({ page }, address: string) => {
  await page.goto(address);
  await page.locator('eink-root > *').first().waitFor();
});

Then('I am on {string}', async ({ page }, path: string) => {
  await expect(page).toHaveURL((url) => url.pathname === path);
});

Then('I see the heading {string}', async ({ page }, name: string) => {
  await expect(page.getByRole('heading', { level: 1, name })).toBeVisible();
});

Then('the navigation has the link {string}', async ({ page }, name: string) => {
  await expect(page.getByRole('navigation').getByRole('link', { name, exact: true })).toBeVisible();
});

Then('the app offers a web app manifest named {string}', async ({ page }, name: string) => {
  const href = await page.locator('link[rel="manifest"]').getAttribute('href');
  const response = await page.request.get(href ?? '');
  const manifest = (await response.json()) as { name: string; display: string };

  expect(response.ok()).toBe(true);
  expect(manifest.name).toBe(name);
  expect(manifest.display).toBe('standalone');
});

Then('the app offers a home screen icon', async ({ page }) => {
  const href = await page.locator('link[rel="apple-touch-icon"]').getAttribute('href');
  const response = await page.request.get(href ?? '');

  expect(response.ok()).toBe(true);
  expect(response.headers()['content-type']).toContain('image/png');
});
