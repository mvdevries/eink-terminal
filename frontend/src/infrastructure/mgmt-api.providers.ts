import { EnvironmentProviders, Provider } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { ApiTokenRepository } from '../domain/repositories/api-token-repository';
import { AppRepository } from '../domain/repositories/app-repository';
import { ShowcaseRepository } from '../domain/repositories/showcase-repository';
import { AuthRepository } from '../domain/repositories/auth-repository';
import { DeviceRepository } from '../domain/repositories/device-repository';
import { QuickCycleRepository } from '../domain/repositories/quick-cycle-repository';
import { RenderRepository } from '../domain/repositories/render-repository';
import { ScheduleRepository } from '../domain/repositories/schedule-repository';
import { SettingsRepository } from '../domain/repositories/settings-repository';
import { provideApiConfiguration } from './mgmt-api/generated/api-configuration';
import { MgmtApiTokenRepository } from './mgmt-api/mgmt-api-token-repository';
import { MgmtAppRepository } from './mgmt-api/mgmt-app-repository';
import { MgmtShowcaseRepository } from './mgmt-api/mgmt-showcase-repository';
import { MgmtAuthRepository } from './mgmt-api/mgmt-auth-repository';
import { MgmtDeviceRepository } from './mgmt-api/mgmt-device-repository';
import { MgmtQuickCycleRepository } from './mgmt-api/mgmt-quick-cycle-repository';
import { MgmtRenderRepository } from './mgmt-api/mgmt-render-repository';
import { MgmtScheduleRepository } from './mgmt-api/mgmt-schedule-repository';
import { MgmtSettingsRepository } from './mgmt-api/mgmt-settings-repository';

export const mgmtApiProviders: (Provider | EnvironmentProviders)[] = [
  provideHttpClient(),
  provideApiConfiguration(''),
  { provide: AuthRepository, useClass: MgmtAuthRepository },
  { provide: ApiTokenRepository, useClass: MgmtApiTokenRepository },
  { provide: DeviceRepository, useClass: MgmtDeviceRepository },
  { provide: QuickCycleRepository, useClass: MgmtQuickCycleRepository },
  { provide: ScheduleRepository, useClass: MgmtScheduleRepository },
  { provide: AppRepository, useClass: MgmtAppRepository },
  { provide: ShowcaseRepository, useClass: MgmtShowcaseRepository },
  { provide: RenderRepository, useClass: MgmtRenderRepository },
  { provide: SettingsRepository, useClass: MgmtSettingsRepository },
];
