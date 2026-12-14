import { Timestamp } from '../../domain/common/values';
import { RenderSummary } from '../../domain/rendering/render';

export interface RenderRun {
  readonly summary: RenderSummary;
  readonly from: Timestamp;
  readonly until: Timestamp;
  readonly count: number;
}

function sameScreen(first: RenderSummary, second: RenderSummary): boolean {
  return (
    first.contentHash !== undefined &&
    first.contentHash === second.contentHash &&
    first.viewId === second.viewId &&
    first.status === second.status
  );
}

function later(first: Timestamp, second: Timestamp): Timestamp {
  return Date.parse(second) > Date.parse(first) ? second : first;
}

function lastUsed(summary: RenderSummary): Timestamp {
  return summary.lastUsedAt ?? summary.createdAt;
}

export function collapseRepeatedRenders(newestFirst: readonly RenderSummary[]): readonly RenderRun[] {
  const runs: RenderRun[] = [];
  newestFirst.forEach((summary) => {
    const current = runs.at(-1);
    if (current !== undefined && sameScreen(current.summary, summary)) {
      runs[runs.length - 1] = {
        summary: current.summary,
        from: summary.createdAt,
        until: later(current.until, lastUsed(summary)),
        count: current.count + 1,
      };
      return;
    }
    runs.push({ summary, from: summary.createdAt, until: lastUsed(summary), count: 1 });
  });
  return runs;
}
