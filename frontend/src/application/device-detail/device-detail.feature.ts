import { Injectable, Signal, computed, inject, signal } from '@angular/core';
import { MgmtError } from '../../domain/common/mgmt-error';
import { EntityId } from '../../domain/common/values';
import { CurrentDisplay, Device, DeviceLog } from '../../domain/devices/device';
import { DeviceRepository } from '../../domain/repositories/device-repository';
import { RenderRepository } from '../../domain/repositories/render-repository';
import { LogLevelFilter, visibleLogs } from '../devices/device-status';
import { PreviewUrls } from '../devices/preview-urls';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';

export const NAME_REQUIRED_ERROR: MgmtError = { kind: 'invalid', code: 'device.name_required' };
const NAME_ERROR_CODES: readonly string[] = ['device.name_required', 'device.name_too_long'];

@Injectable({ providedIn: 'root' })
export class DeviceDetailFeature {
  private readonly repository = inject(DeviceRepository);
  private readonly renders = inject(RenderRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly previews = new PreviewUrls();
  private readonly deviceState = signal<Loadable<Device>>(IDLE);
  private readonly logsState = signal<Loadable<readonly DeviceLog[]>>(IDLE);
  private readonly currentDisplayState = signal<Loadable<CurrentDisplay>>(IDLE);
  private readonly previewUrlState = signal<string | undefined>(undefined);
  private readonly levelState = signal<LogLevelFilter>('all');
  private readonly renamingState = signal(false);
  private readonly removingState = signal(false);
  private readonly nameErrorState = signal<MgmtError | undefined>(undefined);
  private loadedId: EntityId | undefined;

  readonly device: Signal<Loadable<Device>> = this.deviceState.asReadonly();
  readonly logs: Signal<Loadable<readonly DeviceLog[]>> = this.logsState.asReadonly();
  readonly currentDisplay: Signal<Loadable<CurrentDisplay>> = this.currentDisplayState.asReadonly();
  readonly previewUrl: Signal<string | undefined> = this.previewUrlState.asReadonly();
  readonly level: Signal<LogLevelFilter> = this.levelState.asReadonly();
  readonly renaming: Signal<boolean> = this.renamingState.asReadonly();
  readonly removing: Signal<boolean> = this.removingState.asReadonly();
  readonly nameError: Signal<MgmtError | undefined> = this.nameErrorState.asReadonly();

  readonly shownLogs: Signal<readonly DeviceLog[]> = computed(() => {
    const state = this.logsState();
    return state.status === 'loaded' ? visibleLogs(state.value, this.levelState()) : [];
  });

  async load(id: EntityId): Promise<void> {
    this.loadedId = id;
    this.nameErrorState.set(undefined);
    this.deviceState.set({ status: 'loading' });
    this.logsState.set({ status: 'loading' });
    this.currentDisplayState.set({ status: 'loading' });
    this.releasePreview();
    const result = await this.repository.get(id);
    if (!result.ok) {
      this.deviceState.set({ status: 'failed', error: result.error });
      this.logsState.set(IDLE);
      this.currentDisplayState.set(IDLE);
      this.toasts.showError(result.error);
      return;
    }
    this.deviceState.set({ status: 'loaded', value: result.value });
    await Promise.all([this.loadLogs(id), this.loadDisplay(id)]);
  }

  setLevel(level: LogLevelFilter): void {
    this.levelState.set(level);
  }

  async rename(name: string): Promise<boolean> {
    const trimmed = name.trim();
    this.nameErrorState.set(trimmed === '' ? NAME_REQUIRED_ERROR : undefined);
    if (trimmed === '') {
      return false;
    }
    const id = this.loadedId;
    if (id === undefined) {
      return false;
    }
    this.renamingState.set(true);
    const result = await this.repository.rename(id, trimmed);
    this.renamingState.set(false);
    if (!result.ok) {
      this.showRenameFailure(result.error);
      return false;
    }
    this.deviceState.set({ status: 'loaded', value: result.value });
    this.toasts.show({ kind: 'success', messageKey: 'devices.detail.toasts.renamed' });
    return true;
  }

  async remove(): Promise<boolean> {
    const id = this.loadedId;
    if (id === undefined) {
      return false;
    }
    this.removingState.set(true);
    const result = await this.repository.remove(id);
    this.removingState.set(false);
    if (!result.ok) {
      this.toasts.showError(result.error);
      return false;
    }
    this.toasts.show({ kind: 'success', messageKey: 'devices.detail.toasts.removed' });
    return true;
  }

  private showRenameFailure(error: MgmtError): void {
    if (NAME_ERROR_CODES.includes(error.code)) {
      this.nameErrorState.set(error);
      return;
    }
    this.toasts.showError(error);
  }

  release(): void {
    this.releasePreview();
  }

  private async loadLogs(id: EntityId): Promise<void> {
    const result = await this.repository.getLogs(id);
    if (!result.ok) {
      this.logsState.set({ status: 'failed', error: result.error });
      this.toasts.showError(result.error);
      return;
    }
    this.logsState.set({ status: 'loaded', value: result.value });
  }

  private async loadDisplay(id: EntityId): Promise<void> {
    const result = await this.repository.getCurrentDisplay(id);
    if (!result.ok) {
      this.currentDisplayState.set({ status: 'failed', error: result.error });
      this.toasts.showError(result.error);
      return;
    }
    this.currentDisplayState.set({ status: 'loaded', value: result.value });
    if (result.value.renderId === null) {
      return;
    }
    const image = await this.renders.getImage(result.value.renderId);
    if (image.ok) {
      this.previews.put(id, image.value);
      this.previewUrlState.set(this.previews.snapshot().get(id));
    }
  }

  private releasePreview(): void {
    this.previews.releaseAll();
    this.previewUrlState.set(undefined);
  }
}
