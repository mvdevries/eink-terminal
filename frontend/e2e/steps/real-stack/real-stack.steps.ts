import { expect } from '@playwright/test';
import { Then } from '../../support/bdd';

Then('the overview has finished loading from the server', async ({ page }) => {
  await expect(page.getByText('No device paired yet', { exact: true })).toBeVisible();
});
