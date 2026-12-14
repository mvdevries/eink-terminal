import { RenderSummary } from '../../domain/rendering/render';
import { collapseRepeatedRenders } from './render-runs';

function aSummary(id: string, contentHash: string, createdAt: string, lastUsedAt = createdAt): RenderSummary {
  return {
    id,
    viewId: 'view-1',
    appName: 'Clock',
    viewName: 'Full',
    status: 'ok',
    durationMs: 100,
    createdAt,
    contentHash,
    lastUsedAt,
  };
}

describe('collapseRepeatedRenders', () => {
  it('given repeated identical renders in a row when collapsing then they become one run with the whole period', () => {
    const newestFirst = [
      aSummary('c', 'same', '2026-12-15T10:20:00Z', '2026-12-15T10:40:00Z'),
      aSummary('b', 'same', '2026-12-15T10:10:00Z'),
      aSummary('a', 'same', '2026-12-15T10:00:00Z'),
    ];

    const runs = collapseRepeatedRenders(newestFirst);

    expect(runs).toHaveLength(1);
    expect(runs[0]).toMatchObject({ from: '2026-12-15T10:00:00Z', until: '2026-12-15T10:40:00Z', count: 3 });
    expect(runs[0]?.summary.id).toBe('c');
  });

  it('given a different screen in between when collapsing then the same screen later is a separate run', () => {
    const newestFirst = [
      aSummary('c', 'first', '2026-12-15T10:20:00Z'),
      aSummary('b', 'second', '2026-12-15T10:10:00Z'),
      aSummary('a', 'first', '2026-12-15T10:00:00Z'),
    ];

    const runs = collapseRepeatedRenders(newestFirst);

    expect(runs.map((run) => run.summary.id)).toEqual(['c', 'b', 'a']);
  });
});
