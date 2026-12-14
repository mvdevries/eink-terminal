import { ViewOption } from '../../../application/block-editor/view-catalog';
import { aBlock, aDayPlan, aSlide } from '../../../application/schedule/scheduling-test-support';
import { buildSlideRows, buildStrip, intervalChoices } from './block-editor.view-model';

const OPTIONS: readonly ViewOption[] = [
  {
    viewId: 'view-1',
    viewName: 'Clock',
    template: 'full',
    appId: 'app-1',
    appName: 'Clock app',
    appSlug: 'clock',
    settingsSchema: [],
  },
];

describe('intervalChoices', () => {
  it('given a standard interval when listing choices then the standard list is returned', () => {
    const choices = intervalChoices(5);

    expect(choices).toEqual([1, 2, 5, 10, 15, 30, 60]);
  });

  it('given a custom interval when listing choices then it is added in order', () => {
    const choices = intervalChoices(7);

    expect(choices).toEqual([1, 2, 5, 7, 10, 15, 30, 60]);
  });
});

describe('buildSlideRows', () => {
  it('given slides in any order when building rows then they are numbered by order with ends marked', () => {
    const block = aBlock('block-1', '08:00', '09:00', [aSlide('b', 1), aSlide('a', 0)]);

    const rows = buildSlideRows(block, OPTIONS);

    expect(rows.map((row) => [row.id, row.position, row.first, row.last])).toEqual([
      ['a', 1, true, false],
      ['b', 2, false, true],
    ]);
  });

  it('given a preview for the view of a slide when building rows then the row shows that preview', () => {
    const block = aBlock('block-1', '08:00', '09:00', [aSlide('a', 0)]);

    const rows = buildSlideRows(block, OPTIONS, new Map([['view-1', 'blob:preview']]));

    expect(rows[0]?.imageUrl).toBe('blob:preview');
  });

  it('given no preview for the view of a slide when building rows then the row has no image', () => {
    const block = aBlock('block-1', '08:00', '09:00', [aSlide('a', 0)]);

    const rows = buildSlideRows(block, OPTIONS);

    expect(rows[0]?.imageUrl).toBeUndefined();
  });

  it('given a known view when building rows then its name and source are shown', () => {
    const block = aBlock('block-1', '08:00', '09:00', [aSlide('a', 0)]);

    const rows = buildSlideRows(block, OPTIONS);

    expect(rows[0]?.viewNames).toEqual(['Clock']);
    expect(rows[0]?.sources).toEqual(['clock · full']);
  });

  it('given no block when building rows then there are no rows', () => {
    const rows = buildSlideRows(undefined, OPTIONS);

    expect(rows).toEqual([]);
  });
});

describe('buildStrip', () => {
  it('given a plan when building the strip then the current block is highlighted', () => {
    const plan = aDayPlan('plan-1', 'Workday', [
      aBlock('a', '06:00', '09:00'),
      aBlock('b', '12:00', '14:00'),
    ]);

    const strip = buildStrip(plan, 'b');

    expect(strip.map((segment) => [segment.id, segment.fill])).toEqual([
      ['a', 1],
      ['b', 'night'],
    ]);
  });

  it('given twelve blocks in a plan when building the strip then every block has its own fill', () => {
    const blocks = Array.from({ length: 12 }, (_, hour) =>
      aBlock(`block-${hour}`, `${String(hour).padStart(2, '0')}:00`, `${String(hour).padStart(2, '0')}:30`),
    );

    const strip = buildStrip(aDayPlan('plan-1', 'Workday', blocks), undefined);

    expect(new Set(strip.map((segment) => segment.fill)).size).toBe(12);
  });
});
