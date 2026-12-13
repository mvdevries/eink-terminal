import { Injectable, Signal, computed, inject, signal } from '@angular/core';
import { MgmtError } from '../../domain/common/mgmt-error';
import { EntityId } from '../../domain/common/values';
import { DEFAULT_QUICK_CYCLE, QuickCycle } from '../../domain/quick-cycle/quick-cycle';
import {
  canAddViewToQuickCycle,
  isQuickCycleChanged,
  isQuickCycleFull,
  isQuickCycleValid,
  isTimeoutInRange,
  withQuickCycleEnabled,
  withTimeoutSeconds,
  withViewAdded,
  withViewMoved,
  withViewRemovedAt,
} from '../../domain/quick-cycle/quick-cycle-rules';
import { QuickCycleRepository } from '../../domain/repositories/quick-cycle-repository';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';

export const TIMEOUT_OUT_OF_RANGE_ERROR: MgmtError = {
  kind: 'invalid',
  code: 'quick_cycle.timeout_out_of_range',
};

const TIMEOUT_ERROR_CODES: readonly string[] = [TIMEOUT_OUT_OF_RANGE_ERROR.code];

@Injectable({ providedIn: 'root' })
export class QuickCycleFeature {
  private readonly repository = inject(QuickCycleRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly savedState = signal<Loadable<QuickCycle>>(IDLE);
  private readonly draftState = signal<QuickCycle>(DEFAULT_QUICK_CYCLE);
  private readonly savingState = signal(false);
  private readonly serverTimeoutErrorState = signal<MgmtError | undefined>(undefined);
  private loadedDeviceId: EntityId | undefined;

  readonly saved: Signal<Loadable<QuickCycle>> = this.savedState.asReadonly();
  readonly draft: Signal<QuickCycle> = this.draftState.asReadonly();
  readonly saving: Signal<boolean> = this.savingState.asReadonly();

  readonly changed: Signal<boolean> = computed(() => {
    const saved = this.savedState();
    return saved.status === 'loaded' && isQuickCycleChanged(saved.value, this.draftState());
  });

  readonly full: Signal<boolean> = computed(() => isQuickCycleFull(this.draftState()));

  readonly canSave: Signal<boolean> = computed(
    () => this.changed() && isQuickCycleValid(this.draftState()) && !this.savingState(),
  );

  readonly timeoutError: Signal<MgmtError | undefined> = computed(() => {
    const serverError = this.serverTimeoutErrorState();
    if (serverError !== undefined) {
      return serverError;
    }
    return isTimeoutInRange(this.draftState().timeoutSeconds) ? undefined : TIMEOUT_OUT_OF_RANGE_ERROR;
  });

  async load(deviceId: EntityId): Promise<void> {
    this.loadedDeviceId = deviceId;
    this.serverTimeoutErrorState.set(undefined);
    this.savedState.set({ status: 'loading' });
    const result = await this.repository.get(deviceId);
    if (this.loadedDeviceId !== deviceId) {
      return;
    }
    if (!result.ok) {
      this.savedState.set({ status: 'failed', error: result.error });
      this.toasts.showError(result.error);
      return;
    }
    this.applySaved(result.value);
  }

  setEnabled(enabled: boolean): void {
    this.draftState.update((cycle) => withQuickCycleEnabled(cycle, enabled));
  }

  canAddView(viewId: EntityId): boolean {
    return canAddViewToQuickCycle(this.draftState(), viewId);
  }

  addView(viewId: EntityId): void {
    this.draftState.update((cycle) => withViewAdded(cycle, viewId));
  }

  removeViewAt(index: number): void {
    this.draftState.update((cycle) => withViewRemovedAt(cycle, index));
  }

  moveView(fromIndex: number, toIndex: number): void {
    this.draftState.update((cycle) => withViewMoved(cycle, fromIndex, toIndex));
  }

  setTimeoutSeconds(timeoutSeconds: number): void {
    this.serverTimeoutErrorState.set(undefined);
    this.draftState.update((cycle) => withTimeoutSeconds(cycle, timeoutSeconds));
  }

  async save(): Promise<boolean> {
    const deviceId = this.loadedDeviceId;
    if (deviceId === undefined || !this.canSave()) {
      return false;
    }
    this.savingState.set(true);
    const result = await this.repository.update(deviceId, this.draftState());
    this.savingState.set(false);
    if (!result.ok) {
      this.showSaveFailure(result.error);
      return false;
    }
    this.applySaved(result.value);
    this.toasts.show({ kind: 'success', messageKey: 'devices.quickCycle.toasts.saved' });
    return true;
  }

  private applySaved(cycle: QuickCycle): void {
    this.savedState.set({ status: 'loaded', value: cycle });
    this.draftState.set(cycle);
  }

  private showSaveFailure(error: MgmtError): void {
    if (TIMEOUT_ERROR_CODES.includes(error.code)) {
      this.serverTimeoutErrorState.set(error);
      return;
    }
    this.toasts.showError(error);
  }
}
