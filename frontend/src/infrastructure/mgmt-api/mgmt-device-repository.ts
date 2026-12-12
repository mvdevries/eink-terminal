import { Injectable, inject } from '@angular/core';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { CurrentDisplay, Device, DeviceLog } from '../../domain/devices/device';
import { DeviceRepository } from '../../domain/repositories/device-repository';
import { Api } from './generated/api';
import { claimDevice } from './generated/fn/devices/claim-device';
import { deleteDevice } from './generated/fn/devices/delete-device';
import { getCurrentDisplay } from './generated/fn/devices/get-current-display';
import { getDeviceLogs } from './generated/fn/devices/get-device-logs';
import { getDevice } from './generated/fn/devices/get-device';
import { getDevices } from './generated/fn/devices/get-devices';
import { updateDevice } from './generated/fn/devices/update-device';
import { toCurrentDisplay, toDevice, toDeviceLog } from './mappers/device-mapper';
import { toResult } from './mgmt-error-mapper';

@Injectable()
export class MgmtDeviceRepository extends DeviceRepository {
  private readonly api = inject(Api);

  list(): Promise<Result<readonly Device[]>> {
    return toResult(async () => (await this.api.invoke(getDevices)).map(toDevice));
  }

  get(id: EntityId): Promise<Result<Device>> {
    return toResult(async () => toDevice(await this.api.invoke(getDevice, { id })));
  }

  rename(id: EntityId, name: string): Promise<Result<Device>> {
    return toResult(async () => toDevice(await this.api.invoke(updateDevice, { id, body: { name } })));
  }

  remove(id: EntityId): Promise<Result<void>> {
    return toResult(() => this.api.invoke(deleteDevice, { id }));
  }

  claim(id: EntityId, name: string): Promise<Result<Device>> {
    return toResult(async () => toDevice(await this.api.invoke(claimDevice, { id, body: { name } })));
  }

  getLogs(id: EntityId): Promise<Result<readonly DeviceLog[]>> {
    return toResult(async () => (await this.api.invoke(getDeviceLogs, { id })).map(toDeviceLog));
  }

  getCurrentDisplay(id: EntityId): Promise<Result<CurrentDisplay>> {
    return toResult(async () => toCurrentDisplay(await this.api.invoke(getCurrentDisplay, { id })));
  }
}
