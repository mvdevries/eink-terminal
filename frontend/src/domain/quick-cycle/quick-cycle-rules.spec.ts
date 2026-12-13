import { DEFAULT_QUICK_CYCLE, QUICK_CYCLE_MAX_VIEWS, QuickCycle } from './quick-cycle';
import {
  canAddViewToQuickCycle,
  isQuickCycleChanged,
  isQuickCycleFull,
  isQuickCycleValid,
  isTimeoutInRange,
  quickCycleProblems,
  withQuickCycleEnabled,
  withTimeoutSeconds,
  withViewAdded,
  withViewMoved,
  withViewRemovedAt,
} from './quick-cycle-rules';

function aCycle(overrides: Partial<QuickCycle> = {}): QuickCycle {
  return { ...DEFAULT_QUICK_CYCLE, ...overrides };
}

function viewIds(count: number): readonly string[] {
  return Array.from({ length: count }, (_, index) => `view-${index + 1}`);
}

describe('withViewAdded', () => {
  it('given an empty cycle when a view is added then it is the only view', () => {
    const cycle = aCycle();

    const result = withViewAdded(cycle, 'view-1');

    expect(result.viewIds).toEqual(['view-1']);
  });

  it('given a cycle with views when a view is added then it goes to the end', () => {
    const cycle = aCycle({ viewIds: ['view-1', 'view-2'] });

    const result = withViewAdded(cycle, 'view-3');

    expect(result.viewIds).toEqual(['view-1', 'view-2', 'view-3']);
  });

  it('given a view already in the cycle when it is added again then the cycle is unchanged', () => {
    const cycle = aCycle({ viewIds: ['view-1'] });

    const result = withViewAdded(cycle, 'view-1');

    expect(result).toBe(cycle);
  });

  it('given a full cycle when a view is added then the cycle is unchanged', () => {
    const cycle = aCycle({ viewIds: viewIds(QUICK_CYCLE_MAX_VIEWS) });

    const result = withViewAdded(cycle, 'view-extra');

    expect(result.viewIds).toHaveLength(QUICK_CYCLE_MAX_VIEWS);
  });
});

describe('canAddViewToQuickCycle', () => {
  it('given a new view and room when checked then it can be added', () => {
    const cycle = aCycle({ viewIds: ['view-1'] });

    const result = canAddViewToQuickCycle(cycle, 'view-2');

    expect(result).toBe(true);
  });

  it('given a view already in the cycle when checked then it cannot be added', () => {
    const cycle = aCycle({ viewIds: ['view-1'] });

    const result = canAddViewToQuickCycle(cycle, 'view-1');

    expect(result).toBe(false);
  });
});

describe('isQuickCycleFull', () => {
  it('given nineteen views when checked then the cycle is not full', () => {
    const cycle = aCycle({ viewIds: viewIds(QUICK_CYCLE_MAX_VIEWS - 1) });

    const result = isQuickCycleFull(cycle);

    expect(result).toBe(false);
  });

  it('given twenty views when checked then the cycle is full', () => {
    const cycle = aCycle({ viewIds: viewIds(QUICK_CYCLE_MAX_VIEWS) });

    const result = isQuickCycleFull(cycle);

    expect(result).toBe(true);
  });
});

describe('withViewRemovedAt', () => {
  it('given three views when the middle one is removed then the others keep their order', () => {
    const cycle = aCycle({ viewIds: ['view-1', 'view-2', 'view-3'] });

    const result = withViewRemovedAt(cycle, 1);

    expect(result.viewIds).toEqual(['view-1', 'view-3']);
  });

  it('given an index outside the list when removed then the cycle is unchanged', () => {
    const cycle = aCycle({ viewIds: ['view-1'] });

    const result = withViewRemovedAt(cycle, 4);

    expect(result).toBe(cycle);
  });
});

describe('withViewMoved', () => {
  it('given three views when the first moves to the end then it is last', () => {
    const cycle = aCycle({ viewIds: ['view-1', 'view-2', 'view-3'] });

    const result = withViewMoved(cycle, 0, 2);

    expect(result.viewIds).toEqual(['view-2', 'view-3', 'view-1']);
  });

  it('given three views when the last moves to the start then it is first', () => {
    const cycle = aCycle({ viewIds: ['view-1', 'view-2', 'view-3'] });

    const result = withViewMoved(cycle, 2, 0);

    expect(result.viewIds).toEqual(['view-3', 'view-1', 'view-2']);
  });

  it('given a target past the end when moved then the view lands last', () => {
    const cycle = aCycle({ viewIds: ['view-1', 'view-2'] });

    const result = withViewMoved(cycle, 0, 9);

    expect(result.viewIds).toEqual(['view-2', 'view-1']);
  });

  it('given the same position when moved then the cycle is unchanged', () => {
    const cycle = aCycle({ viewIds: ['view-1', 'view-2'] });

    const result = withViewMoved(cycle, 1, 1);

    expect(result).toBe(cycle);
  });

  it('given a source outside the list when moved then the cycle is unchanged', () => {
    const cycle = aCycle({ viewIds: ['view-1'] });

    const result = withViewMoved(cycle, 3, 0);

    expect(result).toBe(cycle);
  });
});

describe('withQuickCycleEnabled', () => {
  it('given a disabled cycle when enabled then it is enabled', () => {
    const cycle = aCycle({ enabled: false });

    const result = withQuickCycleEnabled(cycle, true);

    expect(result.enabled).toBe(true);
  });
});

describe('withTimeoutSeconds', () => {
  it('given a cycle when the timeout changes then the new timeout is kept', () => {
    const cycle = aCycle();

    const result = withTimeoutSeconds(cycle, 45);

    expect(result.timeoutSeconds).toBe(45);
  });
});

describe('isTimeoutInRange', () => {
  it.each([10, 30, 600])('given %i seconds when checked then it is in range', (seconds) => {
    const result = isTimeoutInRange(seconds);

    expect(result).toBe(true);
  });

  it.each([9, 601, 12.5, Number.NaN])('given %s seconds when checked then it is out of range', (seconds) => {
    const result = isTimeoutInRange(seconds);

    expect(result).toBe(false);
  });
});

describe('quickCycleProblems', () => {
  it('given a valid cycle when checked then there are no problems', () => {
    const cycle = aCycle({ viewIds: ['view-1'] });

    const result = quickCycleProblems(cycle);

    expect(result).toEqual([]);
    expect(isQuickCycleValid(cycle)).toBe(true);
  });

  it('given more than twenty views when checked then there are too many views', () => {
    const cycle = aCycle({ viewIds: viewIds(QUICK_CYCLE_MAX_VIEWS + 1) });

    const result = quickCycleProblems(cycle);

    expect(result).toContain('tooManyViews');
  });

  it('given the same view twice when checked then the views are duplicated', () => {
    const cycle = aCycle({ viewIds: ['view-1', 'view-1'] });

    const result = quickCycleProblems(cycle);

    expect(result).toContain('duplicateViews');
  });

  it('given a timeout out of range when checked then the timeout is a problem', () => {
    const cycle = aCycle({ timeoutSeconds: 5 });

    const result = quickCycleProblems(cycle);

    expect(result).toEqual(['timeoutOutOfRange']);
    expect(isQuickCycleValid(cycle)).toBe(false);
  });
});

describe('isQuickCycleChanged', () => {
  it('given an identical draft when compared then nothing changed', () => {
    const saved = aCycle({ viewIds: ['view-1', 'view-2'] });

    const result = isQuickCycleChanged(saved, { ...saved, viewIds: ['view-1', 'view-2'] });

    expect(result).toBe(false);
  });

  it('given a toggled switch when compared then it changed', () => {
    const saved = aCycle({ enabled: false });

    const result = isQuickCycleChanged(saved, { ...saved, enabled: true });

    expect(result).toBe(true);
  });

  it('given a new timeout when compared then it changed', () => {
    const saved = aCycle();

    const result = isQuickCycleChanged(saved, { ...saved, timeoutSeconds: 60 });

    expect(result).toBe(true);
  });

  it('given a different order when compared then it changed', () => {
    const saved = aCycle({ viewIds: ['view-1', 'view-2'] });

    const result = isQuickCycleChanged(saved, { ...saved, viewIds: ['view-2', 'view-1'] });

    expect(result).toBe(true);
  });

  it('given an extra view when compared then it changed', () => {
    const saved = aCycle({ viewIds: ['view-1'] });

    const result = isQuickCycleChanged(saved, { ...saved, viewIds: ['view-1', 'view-2'] });

    expect(result).toBe(true);
  });
});
