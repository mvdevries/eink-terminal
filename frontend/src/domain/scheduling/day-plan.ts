import { EntityId, JsonValue, TimeOfDay } from '../common/values';
import { Weekday } from './schedule';

export type Rotation = 'sequence' | 'shuffle';

export type Layout = 'full' | 'split';

export type ViewPosition = 'full' | 'left' | 'right';

export interface SlideView {
  readonly id: EntityId;
  readonly position: ViewPosition;
  readonly viewId: EntityId;
  readonly settings: JsonValue | null;
}

export interface Slide {
  readonly id: EntityId;
  readonly order: number;
  readonly layout: Layout;
  readonly views: readonly SlideView[];
}

export interface Block {
  readonly id: EntityId;
  readonly start: TimeOfDay;
  readonly end: TimeOfDay;
  readonly intervalSeconds: number;
  readonly order: number;
  readonly rotation: Rotation;
  readonly slides: readonly Slide[];
}

export interface DayPlan {
  readonly id: EntityId;
  readonly name: string;
  readonly blocks: readonly Block[];
}

export interface DayPlanSummary {
  readonly id: EntityId;
  readonly name: string;
  readonly usedOn: readonly Weekday[];
}

export interface BlockInput {
  readonly start: TimeOfDay;
  readonly end: TimeOfDay;
  readonly intervalSeconds: number;
  readonly rotation: Rotation;
}

export interface SlideViewInput {
  readonly position: ViewPosition;
  readonly viewId: EntityId;
  readonly settings: JsonValue | null;
}

export interface SlideInput {
  readonly layout: Layout;
  readonly views: readonly SlideViewInput[];
}
