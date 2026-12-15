import { Injectable, Signal, inject, signal } from '@angular/core';
import { pickShowcase } from '../../domain/apps/showcase';
import { ShowcaseRepository } from '../../domain/repositories/showcase-repository';
import { PreviewUrls } from '../devices/preview-urls';

@Injectable({ providedIn: 'root' })
export class ShowcaseFeature {
  private readonly repository = inject(ShowcaseRepository);
  private readonly urls = new PreviewUrls();
  private readonly imagesState = signal<readonly string[]>([]);
  private loaded = false;

  readonly images: Signal<readonly string[]> = this.imagesState.asReadonly();

  async load(): Promise<void> {
    if (this.loaded) {
      return;
    }
    this.loaded = true;
    const list = await this.repository.list();
    if (!list.ok) {
      return;
    }
    const blobs = await Promise.all(list.value.map((item) => this.repository.getImage(item)));
    const loaded = list.value.filter((_, index) => blobs[index]?.ok === true);
    const picked = pickShowcase(loaded);
    picked.forEach((item) => {
      const blob = blobs[list.value.indexOf(item)];
      if (blob?.ok === true) {
        this.urls.put(item.viewId, blob.value);
      }
    });
    this.imagesState.set(picked.flatMap((item) => this.urls.snapshot().get(item.viewId) ?? []));
  }
}
