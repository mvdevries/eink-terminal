import { Provider } from '@angular/core';
import { Clock } from '../application/interfaces/clock';
import { LanguageProvider } from '../application/interfaces/language-provider';
import { FakeClock } from './fakes/fake-clock';
import { FakeLanguageProvider } from './fakes/fake-language-provider';

export interface TestDoubles {
  readonly clock: FakeClock;
  readonly languageProvider: FakeLanguageProvider;
}

export function createTestDoubles(): TestDoubles {
  return {
    clock: new FakeClock(),
    languageProvider: new FakeLanguageProvider(),
  };
}

export function provideTestDoubles(doubles: TestDoubles = createTestDoubles()): Provider[] {
  return [
    { provide: Clock, useValue: doubles.clock },
    { provide: LanguageProvider, useValue: doubles.languageProvider },
  ];
}
