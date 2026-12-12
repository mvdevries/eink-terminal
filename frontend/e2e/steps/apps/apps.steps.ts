import { expect } from '@playwright/test';
import { Then } from '../../support/bdd';

Then('I see the button {string}', async ({ page }, name: string) => {
  await expect(page.getByRole('button', { name })).toBeVisible();
});
