import { expect } from '@playwright/test';
import { mockSchedulingApi } from '../../support/scheduling-mock';
import { Given, Then, When } from '../../support/bdd';

Given('the schedule has a day plan {string} with a block from 08:00 to 09:00', async ({ page }) => {
  await mockSchedulingApi(page);
});

When('I open the block {string} in the grid', async ({ page }, label: string) => {
  await page.getByRole('button', { name: label }).first().click();
});

When('I choose the action {string}', async ({ page }, name: string) => {
  await page.getByRole('button', { name, exact: true }).click();
});

When('I fill in {string} with {string}', async ({ page }, label: string, value: string) => {
  await page.getByLabel(label, { exact: true }).fill(value);
});

When('I pick the view {string}', async ({ page }, name: string) => {
  await page.getByText(name, { exact: true }).click();
});

Then('I see the text {string}', async ({ page }, text: string) => {
  await expect(page.getByText(text).first()).toBeVisible();
});
