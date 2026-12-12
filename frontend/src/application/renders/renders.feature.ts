import { Injectable, Signal, inject, signal } from '@angular/core';
import { notImplemented } from '../../domain/not-implemented';
import { RenderSummary, RenderQuery } from '../../domain/rendering/render';
import { RenderRepository } from '../../domain/repositories/render-repository';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class RendersFeature {
  private readonly repository = inject(RenderRepository);
  private readonly rendersState = signal<Loadable<readonly RenderSummary[]>>(IDLE);
  private readonly queryState = signal<RenderQuery>({});
  private readonly hasMoreState = signal(false);

  readonly renders: Signal<Loadable<readonly RenderSummary[]>> = this.rendersState.asReadonly();
  readonly query: Signal<RenderQuery> = this.queryState.asReadonly();
  readonly hasMore: Signal<boolean> = this.hasMoreState.asReadonly();

  load(query: RenderQuery): Promise<void> {
    return notImplemented('RendersFeature.load', query, this.repository);
  }

  loadMore(): Promise<void> {
    return notImplemented('RendersFeature.loadMore');
  }
}
