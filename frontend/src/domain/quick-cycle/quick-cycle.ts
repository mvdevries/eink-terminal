import { EntityId } from '../common/values';

export const QUICK_CYCLE_MAX_VIEWS = 20;
export const QUICK_CYCLE_MIN_TIMEOUT_SECONDS = 10;
export const QUICK_CYCLE_MAX_TIMEOUT_SECONDS = 600;
export const QUICK_CYCLE_DEFAULT_TIMEOUT_SECONDS = 30;

export interface QuickCycle {
  readonly enabled: boolean;
  readonly viewIds: readonly EntityId[];
  readonly timeoutSeconds: number;
}

export type QuickCycleProblem = 'tooManyViews' | 'duplicateViews' | 'timeoutOutOfRange';

export const DEFAULT_QUICK_CYCLE: QuickCycle = {
  enabled: false,
  viewIds: [],
  timeoutSeconds: QUICK_CYCLE_DEFAULT_TIMEOUT_SECONDS,
};
