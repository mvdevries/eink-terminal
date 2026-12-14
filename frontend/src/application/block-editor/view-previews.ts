import { Injectable, Signal, inject, signal } from '@angular/core';
import { EntityId } from '../../domain/common/values';
import { AppRepository } from '../../domain/repositories/app-repository';
import { PreviewUrls } from '../devices/preview-urls';
import { ViewOption } from './view-catalog';

export type PreviewSource = Pick<ViewOption, 'appId' | 'viewId' | 'hasPreview'>;

export function previewsByApp(
  options: readonly PreviewSource[],
  urls: ReadonlyMap<EntityId, string>,
): ReadonlyMap<EntityId, string> {
  const byApp = new Map<EntityId, string>();
  options.forEach((option) => {
    const url = urls.get(option.viewId);
    if (url !== undefined && !byApp.has(option.appId)) {
      byApp.set(option.appId, url);
    }
  });
  return byApp;
}

@Injectable({ providedIn: 'root' })
export class ViewPreviews {
  private readonly repository = inject(AppRepository);
  private readonly urls = new PreviewUrls();
  private readonly requested = new Set<EntityId>();
  private readonly urlsState = signal<ReadonlyMap<EntityId, string>>(new Map());

  readonly byViewId: Signal<ReadonlyMap<EntityId, string>> = this.urlsState.asReadonly();

  async load(options: readonly PreviewSource[]): Promise<void> {
    const missing = options.filter(
      (option) => option.hasPreview === true && !this.requested.has(option.viewId),
    );
    missing.forEach((option) => this.requested.add(option.viewId));
    await Promise.all(missing.map((option) => this.fetch(option)));
  }

  private async fetch(option: PreviewSource): Promise<void> {
    const result = await this.repository.getViewPreview(option.appId, option.viewId);
    if (result.ok) {
      this.urls.put(option.viewId, result.value);
      this.urlsState.set(this.urls.snapshot());
    }
  }
}
