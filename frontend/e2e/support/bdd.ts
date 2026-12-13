import { createBdd, test as base } from 'playwright-bdd';

const realStack = Boolean(process.env['EINK_REAL_STACK']);

export const test = base.extend<{ isolateFromBackend: undefined }>({
  isolateFromBackend: [
    async ({ page }, use) => {
      if (!realStack) {
        await page.route('**/mgmt/**', (route) => route.abort('connectionrefused'));
      }
      await use(undefined);
    },
    { auto: true },
  ],
});

export const { Given, When, Then } = createBdd(test);
