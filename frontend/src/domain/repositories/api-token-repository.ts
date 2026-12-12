import { ApiToken, CreatedApiToken } from '../auth/api-token';
import { Result } from '../common/result';
import { EntityId } from '../common/values';

export abstract class ApiTokenRepository {
  abstract list(): Promise<Result<readonly ApiToken[]>>;
  abstract create(name: string): Promise<Result<CreatedApiToken>>;
  abstract revoke(id: EntityId): Promise<Result<void>>;
}
