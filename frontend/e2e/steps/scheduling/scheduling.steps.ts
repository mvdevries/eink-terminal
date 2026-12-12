import { expect } from '@playwright/test';
import { mockSchedulingApi } from '../../support/scheduling-mock';
import { Given, Then, When } from '../../support/bdd';

Given(
  'the schedule has a day plan {string} with a block from 08:00 to 09:00',
  async ({ page }, planName: string) => {
    await mockSchedulingApi(page, planName);
  },
);

When('I open the block {string} in the grid', async ({ page }, label: string) => {
  await page.getByRole('button', { name: label }).first().click();
});

When('I choose the action {string}', async ({ page }, name: string) => {
  await page.getByRole('button', { name, exact: true }).click();
});

When('I pick the view {string}', async ({ page }, name: string) => {
  await page.getByText(name, { exact: true }).click();
});

Then('I see text containing {string}', async ({ page }, text: string) => {
  await expect(page.getByText(text).first()).toBeVisible();
});
