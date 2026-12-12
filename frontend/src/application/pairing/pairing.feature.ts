import { Injectable, Signal, inject, signal } from '@angular/core';
import { EntityId } from '../../domain/common/values';
import { Device } from '../../domain/devices/device';
import { notImplemented } from '../../domain/not-implemented';
import { DeviceRepository } from '../../domain/repositories/device-repository';
import { SettingsRepository } from '../../domain/repositories/settings-repository';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class PairingFeature {
  private readonly devices = inject(DeviceRepository);
  private readonly settings = inject(SettingsRepository);
  private readonly pendingDevicesState = signal<Loadable<readonly Device[]>>(IDLE);
  private readonly setupAddressState = signal<string | undefined>(undefined);
  private readonly claimedDeviceState = signal<Device | undefined>(undefined);

  readonly pendingDevices: Signal<Loadable<readonly Device[]>> = this.pendingDevicesState.asReadonly();
  readonly setupAddress: Signal<string | undefined> = this.setupAddressState.asReadonly();
  readonly claimedDevice: Signal<Device | undefined> = this.claimedDeviceState.asReadonly();

  load(): Promise<void> {
    return notImplemented('PairingFeature.load', this.devices, this.settings);
  }

  claim(id: EntityId, name: string): Promise<boolean> {
    return notImplemented('PairingFeature.claim', id, name);
  }
}
