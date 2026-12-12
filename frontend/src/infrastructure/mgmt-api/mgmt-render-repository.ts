import { Injectable, inject } from '@angular/core';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { notImplemented } from '../../domain/not-implemented';
import { OnDemandRender, Render, RenderPage, RenderQuery } from '../../domain/rendering/render';
import { RenderRepository } from '../../domain/repositories/render-repository';
import { Api } from './generated/api';

@Injectable()
export class MgmtRenderRepository extends RenderRepository {
  private readonly api = inject(Api);

  list(query: RenderQuery): Promise<Result<RenderPage>> {
    return notImplemented('MgmtRenderRepository.list', this.api, query);
  }

  get(id: EntityId): Promise<Result<Render>> {
    return notImplemented('MgmtRenderRepository.get', this.api, id);
  }

  getImage(id: EntityId): Promise<Result<Blob>> {
    return notImplemented('MgmtRenderRepository.getImage', this.api, id);
  }

  renderNow(request: OnDemandRender): Promise<Result<Render>> {
    return notImplemented('MgmtRenderRepository.renderNow', this.api, request);
  }
}
