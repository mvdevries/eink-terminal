import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { OnDemandRender, Render, RenderPage, RenderQuery } from '../../domain/rendering/render';
import { RenderRepository } from '../../domain/repositories/render-repository';
import { Api } from './generated/api';
import { getRender } from './generated/fn/renders/get-render';
import { getRenderImage } from './generated/fn/renders/get-render-image';
import { getRenders } from './generated/fn/renders/get-renders';
import { renderNow } from './generated/fn/renders/render-now';
import { toOnDemandRenderRequest, toRender, toRenderPage } from './mappers/render-mapper';
import { toResult } from './mgmt-error-mapper';

@Injectable()
export class MgmtRenderRepository extends RenderRepository {
  private readonly api = inject(Api);
  private readonly http = inject(HttpClient);

  list(query: RenderQuery): Promise<Result<RenderPage>> {
    return toResult(async () =>
      toRenderPage(
        await this.api.invoke(getRenders, {
          appId: query.appId,
          status: query.status,
          cursor: query.cursor,
          take: query.take,
        }),
      ),
    );
  }

  get(id: EntityId): Promise<Result<Render>> {
    return toResult(async () => toRender(await this.api.invoke(getRender, { id })));
  }

  getImage(id: EntityId): Promise<Result<Blob>> {
    const path = getRenderImage.PATH.replace('{id}', encodeURIComponent(id));
    return toResult(() =>
      firstValueFrom(this.http.get(`${this.api.rootUrl}${path}`, { responseType: 'blob' })),
    );
  }

  renderNow(request: OnDemandRender): Promise<Result<Render>> {
    return toResult(async () =>
      toRender(await this.api.invoke(renderNow, { body: toOnDemandRenderRequest(request) })),
    );
  }
}
