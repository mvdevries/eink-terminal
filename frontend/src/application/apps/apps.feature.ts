import { Injectable, Signal, inject, signal } from '@angular/core';
import { AppPackage, AppSummary } from '../../domain/apps/app';
import { EntityId } from '../../domain/common/values';
import { notImplemented } from '../../domain/not-implemented';
import { AppRepository } from '../../domain/repositories/app-repository';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class AppsFeature {
  private readonly repository = inject(AppRepository);
  private readonly appsState = signal<Loadable<readonly AppSummary[]>>(IDLE);
  private readonly uploadingState = signal(false);

  readonly apps: Signal<Loadable<readonly AppSummary[]>> = this.appsState.asReadonly();
  readonly uploading: Signal<boolean> = this.uploadingState.asReadonly();

  load(): Promise<void> {
    return notImplemented('AppsFeature.load', this.repository);
  }

  upload(appPackage: AppPackage): Promise<EntityId | undefined> {
    return notImplemented('AppsFeature.upload', appPackage);
  }

  remove(id: EntityId): Promise<boolean> {
    return notImplemented('AppsFeature.remove', id);
  }
}
