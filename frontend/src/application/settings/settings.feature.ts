import { Injectable, Signal, inject, signal } from '@angular/core';
import { SettingsRepository } from '../../domain/repositories/settings-repository';
import { Settings, SettingsChange } from '../../domain/settings/settings';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';

@Injectable({ providedIn: 'root' })
export class SettingsFeature {
  private readonly repository = inject(SettingsRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly settingsState = signal<Loadable<Settings>>(IDLE);
  private readonly savingState = signal(false);

  readonly settings: Signal<Loadable<Settings>> = this.settingsState.asReadonly();
  readonly saving: Signal<boolean> = this.savingState.asReadonly();

  async load(): Promise<void> {
    this.settingsState.set({ status: 'loading' });
    const result = await this.repository.get();
    if (!result.ok) {
      this.settingsState.set({ status: 'failed', error: result.error });
      this.toasts.showError(result.error);
      return;
    }
    this.settingsState.set({ status: 'loaded', value: result.value });
  }

  async save(change: SettingsChange): Promise<boolean> {
    if (this.savingState()) {
      return false;
    }
    this.savingState.set(true);
    const result = await this.repository.update(change);
    this.savingState.set(false);
    if (!result.ok) {
      this.toasts.showError(result.error);
      return false;
    }
    this.settingsState.set({ status: 'loaded', value: result.value });
    this.toasts.show({ kind: 'success', messageKey: 'settings.toasts.saved' });
    return true;
  }
}
