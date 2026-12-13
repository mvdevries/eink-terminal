import { Injectable, Signal, computed, inject, signal } from '@angular/core';
import { EntityId } from '../../domain/common/values';
import { CurrentDisplay, Device } from '../../domain/devices/device';
import { DeviceRepository } from '../../domain/repositories/device-repository';
import { RenderRepository } from '../../domain/repositories/render-repository';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';
import { sortDevices } from './device-status';
import { PreviewUrls } from './preview-urls';

@Injectable({ providedIn: 'root' })
export class DevicesFeature {
  private readonly repository = inject(DeviceRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly renders = inject(RenderRepository);
  private readonly previews = new PreviewUrls();
  private readonly devicesState = signal<Loadable<readonly Device[]>>(IDLE);
  private readonly displaysState = signal<ReadonlyMap<EntityId, CurrentDisplay>>(new Map());
  private readonly previewUrlsState = signal<ReadonlyMap<EntityId, string>>(new Map());

  readonly devices: Signal<Loadable<readonly Device[]>> = this.devicesState.asReadonly();
  readonly displays: Signal<ReadonlyMap<EntityId, CurrentDisplay>> = this.displaysState.asReadonly();
  readonly previewUrls: Signal<ReadonlyMap<EntityId, string>> = this.previewUrlsState.asReadonly();

  readonly claimedDevices: Signal<readonly Device[]> = computed(() =>
    this.loadedDevices().filter((device) => device.pairingStatus === 'claimed'),
  );

  readonly pendingDevices: Signal<readonly Device[]> = computed(() =>
    this.loadedDevices().filter((device) => device.pairingStatus === 'pending'),
  );

  async load(): Promise<void> {
    this.devicesState.set({ status: 'loading' });
    const result = await this.repository.list();
    if (!result.ok) {
      this.devicesState.set({ status: 'failed', error: result.error });
      this.toasts.showError(result.error);
      return;
    }
    const sorted = sortDevices(result.value);
    this.devicesState.set({ status: 'loaded', value: sorted });
    await Promise.all(
      sorted
        .filter((device) => device.pairingStatus === 'claimed')
        .map((device) => this.loadPreview(device.id)),
    );
  }

  release(): void {
    this.previews.releaseAll();
    this.previewUrlsState.set(this.previews.snapshot());
  }

  private loadedDevices(): readonly Device[] {
    const state = this.devicesState();
    return state.status === 'loaded' ? state.value : [];
  }

  private async loadPreview(id: EntityId): Promise<void> {
    const display = await this.repository.getCurrentDisplay(id);
    if (!display.ok) {
      return;
    }
    this.displaysState.update((displays) => new Map(displays).set(id, display.value));
    if (display.value.renderId === null) {
      return;
    }
    const image = await this.renders.getImage(display.value.renderId);
    if (image.ok) {
      this.previews.put(id, image.value);
      this.previewUrlsState.set(this.previews.snapshot());
    }
  }
}
