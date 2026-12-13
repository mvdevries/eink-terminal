import { Provider } from '@angular/core';
import { Clock } from '../application/interfaces/clock';
import { LanguageProvider } from '../application/interfaces/language-provider';
import { OverviewViewPreference } from '../application/interfaces/overview-view-preference';
import { FakeClock } from './fakes/fake-clock';
import { FakeLanguageProvider } from './fakes/fake-language-provider';
import { FakeOverviewViewPreference } from './fakes/fake-overview-view-preference';

export interface TestDoubles {
  readonly clock: FakeClock;
  readonly languageProvider: FakeLanguageProvider;
  readonly overviewViewPreference: FakeOverviewViewPreference;
}

export function createTestDoubles(): TestDoubles {
  return {
    clock: new FakeClock(),
    languageProvider: new FakeLanguageProvider(),
    overviewViewPreference: new FakeOverviewViewPreference(),
  };
}

export function provideTestDoubles(doubles: TestDoubles = createTestDoubles()): Provider[] {
  return [
    { provide: Clock, useValue: doubles.clock },
    { provide: LanguageProvider, useValue: doubles.languageProvider },
    { provide: OverviewViewPreference, useValue: doubles.overviewViewPreference },
  ];
}
