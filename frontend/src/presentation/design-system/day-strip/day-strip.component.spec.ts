import { elementOf, renderComponent, requireElement } from '../render-component';
import { DayStripBlock, DayStripComponent } from './day-strip.component';

const blocks: readonly DayStripBlock[] = [
  { id: 'a', label: 'Block A', startMinutes: 360, endMinutes: 720, fill: 1 },
  { id: 'b', label: 'Block B', startMinutes: 1320, endMinutes: 1440, fill: 'night' },
];

describe('DayStripComponent', () => {
  it('given blocks when rendered then each becomes a positioned segment with its fill', () => {
    const fixture = renderComponent(DayStripComponent, { blocks });

    const segments = elementOf(fixture).querySelectorAll<HTMLElement>('.segment');

    expect(segments).toHaveLength(2);
    expect(segments[0]?.dataset['fill']).toBe('1');
    expect(segments[0]?.style.insetInlineStart).toBe('25%');
    expect(segments[0]?.style.inlineSize).toBe('25%');
    expect(segments[1]?.getAttribute('title')).toBe('Block B');
  });

  it('given slide segments when rendered then each uses the block fill of its tone', () => {
    const withSegments: readonly DayStripBlock[] = [
      {
        id: 'a',
        label: 'Block A',
        startMinutes: 420,
        endMinutes: 480,
        fill: 1,
        segments: [
          { startMinutes: 420, endMinutes: 450, tone: 0, label: 'Slide 1' },
          { startMinutes: 450, endMinutes: 480, tone: 11, label: 'Slide 12' },
        ],
      },
    ];

    const fixture = renderComponent(DayStripComponent, { blocks: withSegments });

    const parts = elementOf(fixture).querySelectorAll<HTMLElement>('.part');
    expect(parts[0]?.dataset['fill']).toBe('1');
    expect(parts[1]?.dataset['fill']).toBe('12');
  });

  it('given no blocks when rendered then there are no segments', () => {
    const fixture = renderComponent(DayStripComponent);

    expect(elementOf(fixture).querySelectorAll('.segment')).toHaveLength(0);
  });

  it('given a current time when rendered then the now marker is positioned', () => {
    const fixture = renderComponent(DayStripComponent, { nowMinutes: 720 });

    expect(requireElement(elementOf(fixture), '.now').style.insetInlineStart).toBe('50%');
  });

  it('given no current time when rendered then there is no now marker', () => {
    const fixture = renderComponent(DayStripComponent);

    expect(elementOf(fixture).querySelector('.now')).toBeNull();
  });

  it('given a strip when rendered then the five hour markers are shown', () => {
    const fixture = renderComponent(DayStripComponent);

    const markers = Array.from(elementOf(fixture).querySelectorAll('.marker')).map(
      (marker) => marker.textContent,
    );

    expect(markers).toEqual(['00', '06', '12', '18', '24']);
  });
});
