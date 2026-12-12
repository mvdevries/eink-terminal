import { EntityId, Timestamp } from '../common/values';

export interface ApiToken {
  readonly id: EntityId;
  readonly name: string;
  readonly keyId: string;
  readonly createdAt: Timestamp;
  readonly lastUsedAt: Timestamp | null;
}

export interface CreatedApiToken {
  readonly id: EntityId;
  readonly name: string;
  readonly keyId: string;
  readonly secret: string;
}
