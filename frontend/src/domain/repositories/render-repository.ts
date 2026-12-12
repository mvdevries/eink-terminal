import { Result } from '../common/result';
import { EntityId } from '../common/values';
import { OnDemandRender, Render, RenderPage, RenderQuery } from '../rendering/render';

export abstract class RenderRepository {
  abstract list(query: RenderQuery): Promise<Result<RenderPage>>;
  abstract get(id: EntityId): Promise<Result<Render>>;
  abstract getImage(id: EntityId): Promise<Result<Blob>>;
  abstract renderNow(request: OnDemandRender): Promise<Result<Render>>;
}
