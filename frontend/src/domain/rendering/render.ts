import { EntityId, JsonValue, Timestamp } from '../common/values';

export type RenderStatus = 'ok' | 'failed';

export interface RenderSummary {
  readonly id: EntityId;
  readonly viewId: EntityId | null;
  readonly appName: string | null;
  readonly viewName: string | null;
  readonly status: RenderStatus;
  readonly durationMs: number;
  readonly createdAt: Timestamp;
  readonly contentHash?: string;
  readonly lastUsedAt?: Timestamp;
}

export interface Render {
  readonly id: EntityId;
  readonly viewId: EntityId | null;
  readonly slideViewId: EntityId | null;
  readonly width: number;
  readonly height: number;
  readonly contentHash: string;
  readonly filename: string;
  readonly durationMs: number;
  readonly status: RenderStatus;
  readonly error: string | null;
  readonly createdAt: Timestamp;
  readonly expiresAt: Timestamp;
  readonly previousId: EntityId | null;
  readonly nextId: EntityId | null;
  readonly previousCreatedAt: Timestamp | null;
  readonly nextCreatedAt: Timestamp | null;
  readonly appName: string | null;
  readonly viewName: string | null;
  readonly placement: RenderPlacement | null;
}

export interface RenderPlacement {
  readonly dayPlanName: string;
  readonly start: string;
  readonly end: string;
}

export interface RenderPage {
  readonly items: readonly RenderSummary[];
  readonly nextCursor: string | null;
}

export interface RenderQuery {
  readonly appId?: EntityId;
  readonly status?: RenderStatus;
  readonly cursor?: string;
  readonly take?: number;
}

export interface OnDemandRender {
  readonly slideId: EntityId | null;
  readonly slideViewId: EntityId | null;
  readonly viewId: EntityId | null;
  readonly settings: JsonValue | null;
}
