import { Provider } from '@angular/core';
import { Clock } from '../application/interfaces/clock';
import { LanguageProvider } from '../application/interfaces/language-provider';
import { FakeClock } from './fakes/fake-clock';
import { FakeLanguageProvider } from './fakes/fake-language-provider';
import { FakeShowcaseRepository } from './fakes/fake-showcase-repository';
import { ShowcaseRepository } from '../domain/repositories/showcase-repository';

export interface TestDoubles {
  readonly clock: FakeClock;
  readonly languageProvider: FakeLanguageProvider;
  readonly showcase: FakeShowcaseRepository;
}

export function createTestDoubles(): TestDoubles {
  return {
    clock: new FakeClock(),
    languageProvider: new FakeLanguageProvider(),
    showcase: new FakeShowcaseRepository(),
  };
}

export function provideTestDoubles(doubles: TestDoubles = createTestDoubles()): Provider[] {
  return [
    { provide: Clock, useValue: doubles.clock },
    { provide: LanguageProvider, useValue: doubles.languageProvider },
    { provide: ShowcaseRepository, useValue: doubles.showcase },
  ];
}
