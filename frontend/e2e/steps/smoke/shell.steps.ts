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
