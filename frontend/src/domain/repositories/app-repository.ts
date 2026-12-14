import { App, AppPackage, AppSecrets, AppSummary } from '../apps/app';
import { Result } from '../common/result';
import { EntityId, JsonValue } from '../common/values';

export abstract class AppRepository {
  abstract list(): Promise<Result<readonly AppSummary[]>>;
  abstract get(id: EntityId): Promise<Result<App>>;
  abstract getViewPreview(appId: EntityId, viewId: EntityId): Promise<Result<Blob>>;
  abstract upload(appPackage: AppPackage): Promise<Result<App>>;
  abstract remove(id: EntityId): Promise<Result<void>>;
  abstract updateSettings(id: EntityId, settings: JsonValue): Promise<Result<App>>;
  abstract getSecrets(id: EntityId): Promise<Result<AppSecrets>>;
  abstract updateSecrets(id: EntityId, secrets: AppSecrets): Promise<Result<void>>;
}
