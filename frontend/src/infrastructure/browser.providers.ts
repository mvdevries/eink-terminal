import { EnvironmentProviders, Provider } from '@angular/core';
import { Clock } from '../application/interfaces/clock';
import { SystemClock } from './browser/system-clock';

export const browserProviders: (Provider | EnvironmentProviders)[] = [
  { provide: Clock, useClass: SystemClock },
];
