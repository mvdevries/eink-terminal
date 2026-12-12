import { createBdd, test as base } from 'playwright-bdd';

export const test = base;

export const { Given, When, Then } = createBdd(test);
