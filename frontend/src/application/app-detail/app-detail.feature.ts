import { Injectable, Signal, inject, signal } from '@angular/core';
import { App, AppSecrets } from '../../domain/apps/app';
import { EntityId, JsonValue } from '../../domain/common/values';
import { notImplemented } from '../../domain/not-implemented';
import { AppRepository } from '../../domain/repositories/app-repository';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class AppDetailFeature {
  private readonly repository = inject(AppRepository);
  private readonly appState = signal<Loadable<App>>(IDLE);
  private readonly savingState = signal(false);

  readonly app: Signal<Loadable<App>> = this.appState.asReadonly();
  readonly saving: Signal<boolean> = this.savingState.asReadonly();

  load(id: EntityId): Promise<void> {
    return notImplemented('AppDetailFeature.load', id, this.repository);
  }

  saveSettings(settings: JsonValue): Promise<boolean> {
    return notImplemented('AppDetailFeature.saveSettings', settings);
  }

  saveSecrets(secrets: AppSecrets): Promise<boolean> {
    return notImplemented('AppDetailFeature.saveSecrets', secrets);
  }

  remove(): Promise<boolean> {
    return notImplemented('AppDetailFeature.remove');
  }
}
