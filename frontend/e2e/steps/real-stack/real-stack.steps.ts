import { expect } from '@playwright/test';
import { sampleAppZip } from '../../support/sample-app-zip';
import { Then, When } from '../../support/bdd';

Then('the overview has finished loading from the server', async ({ page }) => {
  await expect(page.getByText('No device paired yet', { exact: true })).toBeVisible();
});

When(
  'I upload a sample app named {string} with the view {string}',
  async ({ page }, appName: string, viewName: string) => {
    await page.locator('input[type="file"]').setInputFiles({
      name: 'sample-screen-app.zip',
      mimeType: 'application/zip',
      buffer: sampleAppZip(appName, viewName),
    });
    await expect(page.getByText(appName, { exact: true }).first()).toBeVisible();
  },
);
