import { Injectable, Signal, inject, signal } from '@angular/core';
import { notImplemented } from '../../domain/not-implemented';
import { SettingsRepository } from '../../domain/repositories/settings-repository';
import { Settings, SettingsChange } from '../../domain/settings/settings';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class SettingsFeature {
  private readonly repository = inject(SettingsRepository);
  private readonly settingsState = signal<Loadable<Settings>>(IDLE);
  private readonly savingState = signal(false);

  readonly settings: Signal<Loadable<Settings>> = this.settingsState.asReadonly();
  readonly saving: Signal<boolean> = this.savingState.asReadonly();

  load(): Promise<void> {
    return notImplemented('SettingsFeature.load', this.repository);
  }

  save(change: SettingsChange): Promise<boolean> {
    return notImplemented('SettingsFeature.save', change);
  }
}
