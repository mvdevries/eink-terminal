import { Injectable, inject } from '@angular/core';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { CurrentDisplay, Device, DeviceLog } from '../../domain/devices/device';
import { notImplemented } from '../../domain/not-implemented';
import { DeviceRepository } from '../../domain/repositories/device-repository';
import { Api } from './generated/api';

@Injectable()
export class MgmtDeviceRepository extends DeviceRepository {
  private readonly api = inject(Api);

  list(): Promise<Result<readonly Device[]>> {
    return notImplemented('MgmtDeviceRepository.list', this.api);
  }

  get(id: EntityId): Promise<Result<Device>> {
    return notImplemented('MgmtDeviceRepository.get', this.api, id);
  }

  rename(id: EntityId, name: string): Promise<Result<Device>> {
    return notImplemented('MgmtDeviceRepository.rename', this.api, id, name);
  }

  remove(id: EntityId): Promise<Result<void>> {
    return notImplemented('MgmtDeviceRepository.remove', this.api, id);
  }

  claim(id: EntityId, name: string): Promise<Result<Device>> {
    return notImplemented('MgmtDeviceRepository.claim', this.api, id, name);
  }

  getLogs(id: EntityId): Promise<Result<readonly DeviceLog[]>> {
    return notImplemented('MgmtDeviceRepository.getLogs', this.api, id);
  }

  getCurrentDisplay(id: EntityId): Promise<Result<CurrentDisplay>> {
    return notImplemented('MgmtDeviceRepository.getCurrentDisplay', this.api, id);
  }
}
