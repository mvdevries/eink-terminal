import { Injectable, Signal, inject, signal } from '@angular/core';
import { EntityId } from '../../domain/common/values';
import { notImplemented } from '../../domain/not-implemented';
import { OnDemandRender, Render } from '../../domain/rendering/render';
import { RenderRepository } from '../../domain/repositories/render-repository';
import { IDLE, Loadable } from '../loadable';

@Injectable({ providedIn: 'root' })
export class RenderDetailFeature {
  private readonly repository = inject(RenderRepository);
  private readonly renderState = signal<Loadable<Render>>(IDLE);
  private readonly imageState = signal<Loadable<Blob>>(IDLE);

  readonly render: Signal<Loadable<Render>> = this.renderState.asReadonly();
  readonly image: Signal<Loadable<Blob>> = this.imageState.asReadonly();

  load(id: EntityId): Promise<void> {
    return notImplemented('RenderDetailFeature.load', id, this.repository);
  }

  renderNow(request: OnDemandRender): Promise<EntityId | undefined> {
    return notImplemented('RenderDetailFeature.renderNow', request);
  }
}
