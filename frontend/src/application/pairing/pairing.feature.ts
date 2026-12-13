import { Injectable, Signal, inject, signal } from '@angular/core';
import { MgmtError } from '../../domain/common/mgmt-error';
import { EntityId } from '../../domain/common/values';
import { Device } from '../../domain/devices/device';
import { DeviceRepository } from '../../domain/repositories/device-repository';
import { SettingsRepository } from '../../domain/repositories/settings-repository';
import { Clock, TimerHandle } from '../interfaces/clock';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';

export const PENDING_POLL_INTERVAL_MS = 5000;

export const PAIRING_NAME_REQUIRED_ERROR: MgmtError = { kind: 'invalid', code: 'device.name_required' };
const NAME_ERROR_CODES: readonly string[] = ['device.name_required', 'device.name_too_long'];

@Injectable({ providedIn: 'root' })
export class PairingFeature {
  private readonly devices = inject(DeviceRepository);
  private readonly settings = inject(SettingsRepository);
  private readonly clock = inject(Clock);
  private readonly toasts = inject(ToastsFeature);
  private readonly pendingDevicesState = signal<Loadable<readonly Device[]>>(IDLE);
  private readonly setupAddressState = signal<string | undefined>(undefined);
  private readonly claimedDeviceState = signal<Device | undefined>(undefined);
  private readonly claimingState = signal(false);
  private readonly claimErrorState = signal<MgmtError | undefined>(undefined);
  private pollHandle: TimerHandle | undefined;
  private active = false;

  readonly pendingDevices: Signal<Loadable<readonly Device[]>> = this.pendingDevicesState.asReadonly();
  readonly setupAddress: Signal<string | undefined> = this.setupAddressState.asReadonly();
  readonly claimedDevice: Signal<Device | undefined> = this.claimedDeviceState.asReadonly();
  readonly claiming: Signal<boolean> = this.claimingState.asReadonly();
  readonly claimError: Signal<MgmtError | undefined> = this.claimErrorState.asReadonly();

  async load(): Promise<void> {
    this.active = true;
    this.pendingDevicesState.set({ status: 'loading' });
    this.claimedDeviceState.set(undefined);
    this.claimErrorState.set(undefined);
    await Promise.all([this.loadSetupAddress(), this.loadPending()]);
    if (this.isActive()) {
      this.schedulePoll();
    }
  }

  stop(): void {
    this.active = false;
    if (this.pollHandle !== undefined) {
      this.clock.cancel(this.pollHandle);
      this.pollHandle = undefined;
    }
    this.pendingDevicesState.set(IDLE);
  }

  async claim(id: EntityId, name: string): Promise<boolean> {
    const trimmed = name.trim();
    if (trimmed === '') {
      this.claimErrorState.set(PAIRING_NAME_REQUIRED_ERROR);
      return false;
    }
    this.claimErrorState.set(undefined);
    this.claimingState.set(true);
    const result = await this.devices.claim(id, trimmed);
    this.claimingState.set(false);
    if (!result.ok) {
      this.showClaimFailure(result.error);
      return false;
    }
    this.claimedDeviceState.set(result.value);
    this.toasts.show({ kind: 'success', messageKey: 'devices.pair.toasts.claimed' });
    await this.loadPending();
    return true;
  }

  private showClaimFailure(error: MgmtError): void {
    if (NAME_ERROR_CODES.includes(error.code)) {
      this.claimErrorState.set(error);
      return;
    }
    this.toasts.showError(error);
  }

  private isActive(): boolean {
    return this.active;
  }

  private async loadSetupAddress(): Promise<void> {
    const result = await this.settings.get();
    this.setupAddressState.set(result.ok ? result.value.baseUrl : undefined);
  }

  private async loadPending(): Promise<void> {
    const result = await this.devices.list();
    if (!this.active) {
      return;
    }
    if (!result.ok) {
      this.showPendingFailure(result.error);
      return;
    }
    this.pendingDevicesState.set({
      status: 'loaded',
      value: result.value.filter((device) => device.pairingStatus === 'pending'),
    });
  }

  private showPendingFailure(error: MgmtError): void {
    const alreadyFailed = this.pendingDevicesState().status === 'failed';
    this.pendingDevicesState.set({ status: 'failed', error });
    if (!alreadyFailed) {
      this.toasts.showError(error);
    }
  }

  private schedulePoll(): void {
    if (this.pollHandle !== undefined) {
      this.clock.cancel(this.pollHandle);
    }
    this.pollHandle = this.clock.schedule(() => {
      void this.poll();
    }, PENDING_POLL_INTERVAL_MS);
  }

  private async poll(): Promise<void> {
    this.pollHandle = undefined;
    if (!this.active) {
      return;
    }
    await this.loadPending();
    if (this.isActive()) {
      this.schedulePoll();
    }
  }
}
