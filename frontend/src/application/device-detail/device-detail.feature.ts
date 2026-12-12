import { Injectable, Signal, inject, signal } from '@angular/core';
import { EntityId } from '../../domain/common/values';
import { CurrentDisplay, Device, DeviceLog } from '../../domain/devices/device';
import { notImplemented } from '../../domain/not-implemented';
import { DeviceRepository } from '../../domain/repositories/device-repository';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class DeviceDetailFeature {
  private readonly repository = inject(DeviceRepository);
  private readonly deviceState = signal<Loadable<Device>>(IDLE);
  private readonly logsState = signal<Loadable<readonly DeviceLog[]>>(IDLE);
  private readonly currentDisplayState = signal<Loadable<CurrentDisplay>>(IDLE);

  readonly device: Signal<Loadable<Device>> = this.deviceState.asReadonly();
  readonly logs: Signal<Loadable<readonly DeviceLog[]>> = this.logsState.asReadonly();
  readonly currentDisplay: Signal<Loadable<CurrentDisplay>> = this.currentDisplayState.asReadonly();

  load(id: EntityId): Promise<void> {
    return notImplemented('DeviceDetailFeature.load', id, this.repository);
  }

  rename(name: string): Promise<boolean> {
    return notImplemented('DeviceDetailFeature.rename', name);
  }

  remove(): Promise<boolean> {
    return notImplemented('DeviceDetailFeature.remove');
  }
}
