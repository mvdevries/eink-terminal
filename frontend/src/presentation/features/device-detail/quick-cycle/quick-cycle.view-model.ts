import { ViewOption } from '../../../../application/block-editor/view-catalog';
import { EntityId } from '../../../../domain/common/values';

export interface QuickCycleRow {
  readonly viewId: EntityId;
  readonly index: number;
  readonly position: number;
  readonly positionLabel: string;
  readonly label: string | undefined;
}

export interface QuickCycleViewChoice {
  readonly viewId: EntityId;
  readonly label: string;
}

export function viewChoiceLabel(option: ViewOption): string {
  return `${option.appName} · ${option.viewName}`;
}

function positionLabelOf(position: number): string {
  return String(position).padStart(2, '0');
}

export function quickCycleRows(
  viewIds: readonly EntityId[],
  options: readonly ViewOption[],
): readonly QuickCycleRow[] {
  return viewIds.map((viewId, index) => {
    const option = options.find((candidate) => candidate.viewId === viewId);
    return {
      viewId,
      index,
      position: index + 1,
      positionLabel: positionLabelOf(index + 1),
      label: option === undefined ? undefined : viewChoiceLabel(option),
    };
  });
}

export function addableViewChoices(
  options: readonly ViewOption[],
  viewIds: readonly EntityId[],
): readonly QuickCycleViewChoice[] {
  return options
    .filter((option) => !viewIds.includes(option.viewId))
    .map((option) => ({ viewId: option.viewId, label: viewChoiceLabel(option) }))
    .sort((left, right) => left.label.localeCompare(right.label));
}

export function parseTimeoutSeconds(text: string): number {
  return text.trim() === '' ? Number.NaN : Number(text);
}
