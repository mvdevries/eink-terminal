import { EntityId } from '../common/values';
import {
  QUICK_CYCLE_MAX_TIMEOUT_SECONDS,
  QUICK_CYCLE_MAX_VIEWS,
  QUICK_CYCLE_MIN_TIMEOUT_SECONDS,
  QuickCycle,
  QuickCycleProblem,
} from './quick-cycle';

export function isViewInQuickCycle(cycle: QuickCycle, viewId: EntityId): boolean {
  return cycle.viewIds.includes(viewId);
}

export function isQuickCycleFull(cycle: QuickCycle): boolean {
  return cycle.viewIds.length >= QUICK_CYCLE_MAX_VIEWS;
}

export function canAddViewToQuickCycle(cycle: QuickCycle, viewId: EntityId): boolean {
  return !isQuickCycleFull(cycle) && !isViewInQuickCycle(cycle, viewId);
}

export function withQuickCycleEnabled(cycle: QuickCycle, enabled: boolean): QuickCycle {
  return { ...cycle, enabled };
}

export function withViewAdded(cycle: QuickCycle, viewId: EntityId): QuickCycle {
  if (!canAddViewToQuickCycle(cycle, viewId)) {
    return cycle;
  }
  return { ...cycle, viewIds: [...cycle.viewIds, viewId] };
}

export function withViewRemovedAt(cycle: QuickCycle, index: number): QuickCycle {
  if (index < 0 || index >= cycle.viewIds.length) {
    return cycle;
  }
  return { ...cycle, viewIds: cycle.viewIds.filter((_, position) => position !== index) };
}

export function withViewMoved(cycle: QuickCycle, fromIndex: number, toIndex: number): QuickCycle {
  const last = cycle.viewIds.length - 1;
  const moved = cycle.viewIds[fromIndex];
  if (moved === undefined || fromIndex === toIndex) {
    return cycle;
  }
  const target = Math.min(Math.max(toIndex, 0), last);
  const remaining = cycle.viewIds.filter((_, position) => position !== fromIndex);
  return { ...cycle, viewIds: [...remaining.slice(0, target), moved, ...remaining.slice(target)] };
}

export function withTimeoutSeconds(cycle: QuickCycle, timeoutSeconds: number): QuickCycle {
  return { ...cycle, timeoutSeconds };
}

export function isTimeoutInRange(timeoutSeconds: number): boolean {
  return (
    Number.isInteger(timeoutSeconds) &&
    timeoutSeconds >= QUICK_CYCLE_MIN_TIMEOUT_SECONDS &&
    timeoutSeconds <= QUICK_CYCLE_MAX_TIMEOUT_SECONDS
  );
}

function hasDuplicateViews(cycle: QuickCycle): boolean {
  return new Set(cycle.viewIds).size !== cycle.viewIds.length;
}

export function quickCycleProblems(cycle: QuickCycle): readonly QuickCycleProblem[] {
  const problems: QuickCycleProblem[] = [];
  if (cycle.viewIds.length > QUICK_CYCLE_MAX_VIEWS) {
    problems.push('tooManyViews');
  }
  if (hasDuplicateViews(cycle)) {
    problems.push('duplicateViews');
  }
  if (!isTimeoutInRange(cycle.timeoutSeconds)) {
    problems.push('timeoutOutOfRange');
  }
  return problems;
}

export function isQuickCycleValid(cycle: QuickCycle): boolean {
  return quickCycleProblems(cycle).length === 0;
}

function hasSameViewOrder(left: readonly EntityId[], right: readonly EntityId[]): boolean {
  return left.length === right.length && left.every((viewId, index) => viewId === right[index]);
}

export function isQuickCycleChanged(saved: QuickCycle, draft: QuickCycle): boolean {
  return (
    saved.enabled !== draft.enabled ||
    saved.timeoutSeconds !== draft.timeoutSeconds ||
    !hasSameViewOrder(saved.viewIds, draft.viewIds)
  );
}
