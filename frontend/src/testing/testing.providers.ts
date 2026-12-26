import { Provider } from '@angular/core';
import { Clock } from '../application/interfaces/clock';
import { LanguageProvider } from '../application/interfaces/language-provider';
import { ThemeProvider } from '../application/interfaces/theme-provider';
import { FakeClock } from './fakes/fake-clock';
import { FakeLanguageProvider } from './fakes/fake-language-provider';
import { FakeShowcaseRepository } from './fakes/fake-showcase-repository';
import { FakeThemeProvider } from './fakes/fake-theme-provider';
import { ShowcaseRepository } from '../domain/repositories/showcase-repository';

export interface TestDoubles {
  readonly clock: FakeClock;
  readonly languageProvider: FakeLanguageProvider;
  readonly showcase: FakeShowcaseRepository;
  readonly themeProvider: FakeThemeProvider;
}

export function createTestDoubles(): TestDoubles {
  return {
    clock: new FakeClock(),
    languageProvider: new FakeLanguageProvider(),
    showcase: new FakeShowcaseRepository(),
    themeProvider: new FakeThemeProvider(),
  };
}

export function provideTestDoubles(doubles: TestDoubles = createTestDoubles()): Provider[] {
  return [
    { provide: Clock, useValue: doubles.clock },
    { provide: LanguageProvider, useValue: doubles.languageProvider },
    { provide: ShowcaseRepository, useValue: doubles.showcase },
    { provide: ThemeProvider, useValue: doubles.themeProvider },
  ];
}
