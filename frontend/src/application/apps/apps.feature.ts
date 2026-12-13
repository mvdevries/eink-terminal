import { Injectable, Signal, inject, signal } from '@angular/core';
import { AppPackage, AppSummary } from '../../domain/apps/app';
import { EntityId } from '../../domain/common/values';
import { AppRepository } from '../../domain/repositories/app-repository';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';
import { validatePackage } from './app-upload';

@Injectable({ providedIn: 'root' })
export class AppsFeature {
  private readonly repository = inject(AppRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly appsState = signal<Loadable<readonly AppSummary[]>>(IDLE);
  private readonly uploadingState = signal(false);

  readonly apps: Signal<Loadable<readonly AppSummary[]>> = this.appsState.asReadonly();
  readonly uploading: Signal<boolean> = this.uploadingState.asReadonly();

  async load(): Promise<void> {
    this.appsState.set({ status: 'loading' });
    const result = await this.repository.list();
    if (!result.ok) {
      this.appsState.set({ status: 'failed', error: result.error });
      this.toasts.showError(result.error);
      return;
    }
    this.appsState.set({ status: 'loaded', value: result.value });
  }

  async upload(appPackage: AppPackage): Promise<EntityId | undefined> {
    const invalid = validatePackage(appPackage);
    if (invalid !== undefined) {
      this.toasts.showError(invalid);
      return undefined;
    }
    this.uploadingState.set(true);
    const result = await this.repository.upload(appPackage);
    this.uploadingState.set(false);
    if (!result.ok) {
      this.toasts.showError(result.error);
      return undefined;
    }
    this.toasts.show({
      kind: 'success',
      messageKey: 'apps.toasts.uploaded',
      parameters: { name: result.value.name },
    });
    await this.load();
    return result.value.id;
  }
}
