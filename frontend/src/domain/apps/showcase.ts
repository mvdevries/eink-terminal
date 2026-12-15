import { EntityId } from '../common/values';

export interface ShowcaseItem {
  readonly appId: EntityId;
  readonly viewId: EntityId;
}

const SHOWCASE_SIZES = [5, 3, 1] as const;

export function showcaseSize(available: number): number {
  return SHOWCASE_SIZES.find((size) => available >= size) ?? 0;
}

export function pickShowcase(items: readonly ShowcaseItem[]): readonly ShowcaseItem[] {
  return items.slice(0, showcaseSize(items.length));
}
