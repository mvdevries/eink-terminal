import { Result } from '../common/result';
import { EntityId } from '../common/values';
import { CurrentDisplay, Device, DeviceLog } from '../devices/device';

export abstract class DeviceRepository {
  abstract list(): Promise<Result<readonly Device[]>>;
  abstract get(id: EntityId): Promise<Result<Device>>;
  abstract rename(id: EntityId, name: string): Promise<Result<Device>>;
  abstract remove(id: EntityId): Promise<Result<void>>;
  abstract claim(id: EntityId, name: string): Promise<Result<Device>>;
  abstract getLogs(id: EntityId): Promise<Result<readonly DeviceLog[]>>;
  abstract getCurrentDisplay(id: EntityId): Promise<Result<CurrentDisplay>>;
}
