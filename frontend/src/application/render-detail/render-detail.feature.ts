import { Injectable, Signal, inject, signal } from '@angular/core';
import { EntityId } from '../../domain/common/values';
import { OnDemandRender, Render } from '../../domain/rendering/render';
import { RenderRepository } from '../../domain/repositories/render-repository';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';

@Injectable({ providedIn: 'root' })
export class RenderDetailFeature {
  private readonly repository = inject(RenderRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly renderState = signal<Loadable<Render>>(IDLE);
  private readonly imageState = signal<Loadable<Blob>>(IDLE);
  private readonly renderingNowState = signal(false);
  private generation = 0;

  readonly render: Signal<Loadable<Render>> = this.renderState.asReadonly();
  readonly image: Signal<Loadable<Blob>> = this.imageState.asReadonly();
  readonly renderingNow: Signal<boolean> = this.renderingNowState.asReadonly();

  async load(id: EntityId): Promise<void> {
    const generation = ++this.generation;
    this.renderState.set({ status: 'loading' });
    this.imageState.set({ status: 'loading' });
    const renderResult = await this.repository.get(id);
    if (generation !== this.generation) {
      return;
    }
    if (!renderResult.ok) {
      this.renderState.set({ status: 'failed', error: renderResult.error });
      this.imageState.set(IDLE);
      this.toasts.showError(renderResult.error);
      return;
    }
    this.renderState.set({ status: 'loaded', value: renderResult.value });
    if (renderResult.value.status === 'failed') {
      this.imageState.set(IDLE);
      return;
    }
    const imageResult = await this.repository.getImage(id);
    if (generation !== this.generation) {
      return;
    }
    if (!imageResult.ok) {
      this.imageState.set({ status: 'failed', error: imageResult.error });
      this.toasts.showError(imageResult.error);
      return;
    }
    this.imageState.set({ status: 'loaded', value: imageResult.value });
  }

  async renderNow(request: OnDemandRender): Promise<EntityId | undefined> {
    if (this.renderingNowState()) {
      return undefined;
    }
    this.renderingNowState.set(true);
    const result = await this.repository.renderNow(request);
    this.renderingNowState.set(false);
    if (!result.ok) {
      this.toasts.showError(result.error);
      return undefined;
    }
    this.toasts.show({ kind: 'success', messageKey: 'rendering.detail.toasts.rendered' });
    return result.value.id;
  }
}
