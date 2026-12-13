import { Injectable, Signal, inject, signal } from '@angular/core';
import { EntityId } from '../../domain/common/values';
import { RenderQuery, RenderSummary } from '../../domain/rendering/render';
import { RenderRepository } from '../../domain/repositories/render-repository';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';

export const RENDER_PAGE_SIZE = 24;

@Injectable({ providedIn: 'root' })
export class RendersFeature {
  private readonly repository = inject(RenderRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly rendersState = signal<Loadable<readonly RenderSummary[]>>(IDLE);
  private readonly queryState = signal<RenderQuery>({});
  private readonly hasMoreState = signal(false);
  private readonly loadingMoreState = signal(false);
  private readonly imagesState = signal<ReadonlyMap<EntityId, Blob>>(new Map());
  private readonly requestedImages = new Set<EntityId>();
  private nextCursor: string | null = null;
  private generation = 0;

  readonly renders: Signal<Loadable<readonly RenderSummary[]>> = this.rendersState.asReadonly();
  readonly query: Signal<RenderQuery> = this.queryState.asReadonly();
  readonly hasMore: Signal<boolean> = this.hasMoreState.asReadonly();
  readonly loadingMore: Signal<boolean> = this.loadingMoreState.asReadonly();
  readonly images: Signal<ReadonlyMap<EntityId, Blob>> = this.imagesState.asReadonly();

  async load(query: RenderQuery): Promise<void> {
    const generation = ++this.generation;
    this.queryState.set(query);
    this.nextCursor = null;
    this.hasMoreState.set(false);
    this.loadingMoreState.set(false);
    this.rendersState.set({ status: 'loading' });
    const result = await this.repository.list({
      ...query,
      cursor: undefined,
      take: query.take ?? RENDER_PAGE_SIZE,
    });
    if (generation !== this.generation) {
      return;
    }
    if (!result.ok) {
      this.rendersState.set({ status: 'failed', error: result.error });
      this.toasts.showError(result.error);
      return;
    }
    this.nextCursor = result.value.nextCursor;
    this.hasMoreState.set(result.value.nextCursor !== null);
    this.rendersState.set({ status: 'loaded', value: result.value.items });
  }

  async loadMore(): Promise<void> {
    const current = this.rendersState();
    const cursor = this.nextCursor;
    if (current.status !== 'loaded' || cursor === null || this.loadingMoreState()) {
      return;
    }
    const generation = this.generation;
    this.loadingMoreState.set(true);
    const query = this.queryState();
    const result = await this.repository.list({ ...query, cursor, take: query.take ?? RENDER_PAGE_SIZE });
    if (generation !== this.generation) {
      return;
    }
    this.loadingMoreState.set(false);
    if (!result.ok) {
      this.toasts.showError(result.error);
      return;
    }
    this.nextCursor = result.value.nextCursor;
    this.hasMoreState.set(result.value.nextCursor !== null);
    this.rendersState.set({ status: 'loaded', value: [...current.value, ...result.value.items] });
  }

  async loadImage(id: EntityId): Promise<void> {
    if (this.requestedImages.has(id)) {
      return;
    }
    this.requestedImages.add(id);
    const result = await this.repository.getImage(id);
    if (!result.ok) {
      this.requestedImages.delete(id);
      return;
    }
    this.imagesState.update((images) => new Map(images).set(id, result.value));
  }
}
