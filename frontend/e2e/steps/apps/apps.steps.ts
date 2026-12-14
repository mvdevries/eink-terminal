import { expect } from '@playwright/test';
import { Then, When } from '../../support/bdd';

Then('I see the button {string}', async ({ page }, name: string) => {
  await expect(page.getByRole('button', { name })).toBeVisible();
});

When('I open the app {string}', async ({ page }, name: string) => {
  await page.getByRole('link', { name, exact: true }).click();
});
