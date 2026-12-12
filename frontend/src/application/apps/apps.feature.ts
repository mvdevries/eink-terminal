import { Injectable, Signal, inject, signal } from '@angular/core';
import { AppPackage, AppSummary } from '../../domain/apps/app';
import { MgmtError } from '../../domain/common/mgmt-error';
import { EntityId } from '../../domain/common/values';
import { AppRepository } from '../../domain/repositories/app-repository';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';
import { appErrorKey } from './app-errors';
import { validatePackage } from './app-upload';

@Injectable({ providedIn: 'root' })
export class AppsFeature {
  private readonly repository = inject(AppRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly appsState = signal<Loadable<readonly AppSummary[]>>(IDLE);
  private readonly uploadingState = signal(false);
  private readonly uploadErrorState = signal<MgmtError | undefined>(undefined);

  readonly apps: Signal<Loadable<readonly AppSummary[]>> = this.appsState.asReadonly();
  readonly uploading: Signal<boolean> = this.uploadingState.asReadonly();
  readonly uploadError: Signal<MgmtError | undefined> = this.uploadErrorState.asReadonly();

  async load(): Promise<void> {
    this.appsState.set({ status: 'loading' });
    const result = await this.repository.list();
    this.appsState.set(
      result.ok ? { status: 'loaded', value: result.value } : { status: 'failed', error: result.error },
    );
  }

  async upload(appPackage: AppPackage): Promise<EntityId | undefined> {
    this.uploadErrorState.set(undefined);
    const invalid = validatePackage(appPackage);
    if (invalid !== undefined) {
      this.uploadErrorState.set(invalid);
      return undefined;
    }
    this.uploadingState.set(true);
    const result = await this.repository.upload(appPackage);
    this.uploadingState.set(false);
    if (!result.ok) {
      this.uploadErrorState.set(result.error);
      this.toasts.show({ kind: 'error', messageKey: appErrorKey(result.error) });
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
