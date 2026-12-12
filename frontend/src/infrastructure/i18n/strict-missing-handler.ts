import { TranslocoMissingHandler } from '@jsverse/transloco';

export class StrictMissingHandler implements TranslocoMissingHandler {
  handle(key: string): never {
    throw new Error(`Missing translation for key ${key}`);
  }
}
