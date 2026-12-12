import { expect } from '@playwright/test';
import { Given, Then, When } from '../../support/bdd';

const STORED_SETTINGS = {
  refreshMinSeconds: 60,
  refreshMaxSeconds: 3600,
  retentionDays: 7,
  idleMessage: 'Nothing scheduled',
  timeZone: 'Europe/Amsterdam',
  baseUrl: 'https://eink.example.test',
};

Given('the server has stored settings', async ({ page }) => {
  await page.route('**/mgmt/settings', async (route) => {
    if (route.request().method() === 'PUT') {
      await route.fulfill({
        json: { ...STORED_SETTINGS, ...(route.request().postDataJSON() as Record<string, unknown>) },
      });
    } else {
      await route.fulfill({ json: STORED_SETTINGS });
    }
  });
});

When('I set the maximum refresh to {string}', async ({ page }, value: string) => {
  await page.getByLabel('Maximum refresh (seconds)').fill(value);
});

When('I save the settings', async ({ page }) => {
  await page.getByRole('button', { name: 'Save changes' }).click();
});

Then('I see the settings error {string}', async ({ page }, message: string) => {
  await expect(page.getByRole('alert').filter({ hasText: message })).toBeVisible();
});

Then('I see the settings confirmation {string}', async ({ page }, message: string) => {
  await expect(page.getByRole('status').filter({ hasText: message })).toBeVisible();
});
