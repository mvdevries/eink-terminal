import { Injectable, Signal, inject, signal } from '@angular/core';
import { Device } from '../../domain/devices/device';
import { notImplemented } from '../../domain/not-implemented';
import { DeviceRepository } from '../../domain/repositories/device-repository';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class DevicesFeature {
  private readonly repository = inject(DeviceRepository);
  private readonly devicesState = signal<Loadable<readonly Device[]>>(IDLE);

  readonly devices: Signal<Loadable<readonly Device[]>> = this.devicesState.asReadonly();

  load(): Promise<void> {
    return notImplemented('DevicesFeature.load', this.repository);
  }
}
