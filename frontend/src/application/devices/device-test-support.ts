import { Provider } from '@angular/core';
import { Result, failure, success } from '../../domain/common/result';
import { MgmtError } from '../../domain/common/mgmt-error';
import { EntityId } from '../../domain/common/values';
import { CurrentDisplay, Device, DeviceLog } from '../../domain/devices/device';
import { DeviceRepository } from '../../domain/repositories/device-repository';
import { RenderRepository } from '../../domain/repositories/render-repository';
import { SettingsRepository } from '../../domain/repositories/settings-repository';
import { Settings } from '../../domain/settings/settings';
import { Render, RenderPage } from '../../domain/rendering/render';
import { quickCycleProviders } from '../quick-cycle/quick-cycle-test-support';

export const UNAVAILABLE: MgmtError = { kind: 'unavailable', code: 'unavailable' };

export function aDevice(overrides: Partial<Device> = {}): Device {
  return {
    id: 'device-1',
    macAddress: '00:00:00:00:00:01',
    name: 'Test device',
    model: 'test-model',
    friendlyId: 'ABC123',
    pairingStatus: 'claimed',
    batteryPercent: 80,
    wifiRssi: -60,
    firmwareVersion: '1.0.0',
    refreshRateSeconds: 600,
    lastSeenAt: '2026-01-01T12:00:00.000Z',
    sleepUntil: null,
    scheduleId: 'schedule-1',
    ...overrides,
  };
}

export function aLog(overrides: Partial<DeviceLog> = {}): DeviceLog {
  return {
    id: 'log-1',
    timestamp: '2026-01-01T12:00:00.000Z',
    level: 'info',
    message: 'Test message',
    ...overrides,
  };
}

export function aDisplay(overrides: Partial<CurrentDisplay> = {}): CurrentDisplay {
  return {
    renderId: 'render-1',
    filename: 'render-1.png',
    renderedAt: '2026-01-01T11:55:00.000Z',
    refreshRateSeconds: 600,
    kind: 'content',
    sleepUntil: null,
    ...overrides,
  };
}

export class FakeDeviceRepository extends DeviceRepository {
  devices: readonly Device[] = [];
  logs: readonly DeviceLog[] = [];
  display: Result<CurrentDisplay> = success(aDisplay());
  listResult: Result<readonly Device[]> | undefined;
  getResult: Result<Device> | undefined;
  logsResult: Result<readonly DeviceLog[]> | undefined;
  renameResult: Result<Device> | undefined;
  removeResult: Result<void> | undefined;
  claimResult: Result<Device> | undefined;
  readonly renamed: { id: EntityId; name: string }[] = [];
  readonly claimed: { id: EntityId; name: string }[] = [];
  readonly removed: EntityId[] = [];

  override list(): Promise<Result<readonly Device[]>> {
    return Promise.resolve(this.listResult ?? success(this.devices));
  }

  override get(id: EntityId): Promise<Result<Device>> {
    const found = this.devices.find((device) => device.id === id);
    const fallback: Result<Device> =
      found === undefined ? failure({ kind: 'notFound', code: 'device.notFound' }) : success(found);
    return Promise.resolve(this.getResult ?? fallback);
  }

  override rename(id: EntityId, name: string): Promise<Result<Device>> {
    this.renamed.push({ id, name });
    const found = this.devices.find((device) => device.id === id) ?? aDevice({ id });
    return Promise.resolve(this.renameResult ?? success({ ...found, name }));
  }

  override remove(id: EntityId): Promise<Result<void>> {
    this.removed.push(id);
    return Promise.resolve(this.removeResult ?? success(undefined));
  }

  override claim(id: EntityId, name: string): Promise<Result<Device>> {
    this.claimed.push({ id, name });
    const found = this.devices.find((device) => device.id === id) ?? aDevice({ id });
    return Promise.resolve(this.claimResult ?? success({ ...found, name, pairingStatus: 'claimed' }));
  }

  override getLogs(): Promise<Result<readonly DeviceLog[]>> {
    return Promise.resolve(this.logsResult ?? success(this.logs));
  }

  override getCurrentDisplay(): Promise<Result<CurrentDisplay>> {
    return Promise.resolve(this.display);
  }
}

export class FakeRenderRepository extends RenderRepository {
  override list(): Promise<Result<RenderPage>> {
    return Promise.resolve(success({ items: [], nextCursor: null }));
  }

  override get(): Promise<Result<Render>> {
    return Promise.resolve(failure({ kind: 'notFound', code: 'render.notFound' }));
  }

  override getImage(): Promise<Result<Blob>> {
    return Promise.resolve(success(new Blob(['image'])));
  }

  override renderNow(): Promise<Result<Render>> {
    return Promise.resolve(failure({ kind: 'notImplemented', code: 'notImplemented' }));
  }
}

export class FakeSettingsRepository extends SettingsRepository {
  baseUrl = 'http://localhost:5080';

  override get(): Promise<Result<Settings>> {
    return Promise.resolve(
      success({
        refreshMinSeconds: 60,
        refreshMaxSeconds: 3600,
        retentionHours: 1,
        timeZone: 'UTC',
        sleepScreenViewId: null,
        nothingScheduledScreenViewId: null,
        displayLanguage: 'en',
        baseUrl: this.baseUrl,
      }),
    );
  }

  override update(): Promise<Result<Settings>> {
    return this.get();
  }
}

export interface ObjectUrlStub {
  readonly revoked: string[];
}

export function stubObjectUrls(): ObjectUrlStub {
  const revoked: string[] = [];
  let counter = 0;
  Object.defineProperty(URL, 'createObjectURL', {
    configurable: true,
    writable: true,
    value: (): string => `blob:preview-${++counter}`,
  });
  Object.defineProperty(URL, 'revokeObjectURL', {
    configurable: true,
    writable: true,
    value: (url: string): void => {
      revoked.push(url);
    },
  });
  return { revoked };
}

export function repositoryProviders(
  devices: FakeDeviceRepository,
  settings: FakeSettingsRepository = new FakeSettingsRepository(),
): Provider[] {
  return [
    { provide: DeviceRepository, useValue: devices },
    { provide: RenderRepository, useValue: new FakeRenderRepository() },
    { provide: SettingsRepository, useValue: settings },
    ...quickCycleProviders(),
  ];
}
