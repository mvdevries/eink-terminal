import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { ShowcaseItem } from '../../domain/apps/showcase';
import { Result } from '../../domain/common/result';
import { ShowcaseRepository } from '../../domain/repositories/showcase-repository';
import { Api } from './generated/api';
import { getShowcase } from './generated/fn/showcase/get-showcase';
import { toResult } from './mgmt-error-mapper';

@Injectable()
export class MgmtShowcaseRepository extends ShowcaseRepository {
  private readonly api = inject(Api);
  private readonly http = inject(HttpClient);

  list(): Promise<Result<readonly ShowcaseItem[]>> {
    return toResult(async () =>
      (await this.api.invoke(getShowcase)).map((item) => ({ appId: item.appId, viewId: item.viewId })),
    );
  }

  getImage(item: ShowcaseItem): Promise<Result<Blob>> {
    const path = `/mgmt/showcase/${encodeURIComponent(item.appId)}/${encodeURIComponent(item.viewId)}`;
    return toResult(() =>
      firstValueFrom(this.http.get(`${this.api.rootUrl}${path}`, { responseType: 'blob' })),
    );
  }
}
