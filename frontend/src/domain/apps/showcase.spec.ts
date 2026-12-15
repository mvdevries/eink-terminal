import { ShowcaseItem, pickShowcase, showcaseSize } from './showcase';

function items(count: number): readonly ShowcaseItem[] {
  return Array.from({ length: count }, (_, index) => ({
    appId: `app-${String(index)}`,
    viewId: `view-${String(index)}`,
  }));
}

describe('showcase', () => {
  it.each([
    [0, 0],
    [1, 1],
    [2, 1],
    [3, 3],
    [4, 3],
    [5, 5],
    [8, 5],
  ])('given %i available previews when sizing the showcase then %i are shown', (available, expected) => {
    const size = showcaseSize(available);

    expect(size).toBe(expected);
  });

  it('given four previews when picking the showcase then the first three are kept', () => {
    const picked = pickShowcase(items(4));

    expect(picked.map((item) => item.appId)).toEqual(['app-0', 'app-1', 'app-2']);
  });
});
