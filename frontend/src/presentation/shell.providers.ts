import { EnvironmentProviders, Provider } from '@angular/core';
import { TitleStrategy } from '@angular/router';
import { EinkTitleStrategy } from './shell/page/eink-title-strategy';

export const shellProviders: (Provider | EnvironmentProviders)[] = [
  { provide: TitleStrategy, useExisting: EinkTitleStrategy },
];
