import { aBlock } from '../../../application/schedule/scheduling-test-support';
import { Block } from '../../../domain/scheduling/day-plan';
import { blockChanged, rotationSegments, toneOfSlide } from './block-editor.view-model';

function blockWithSlides(count: number, intervalSeconds: number): Block {
  const base = aBlock('block-1', '08:00', '09:00');
  return {
    ...base,
    intervalSeconds,
    slides: Array.from({ length: count }, (_, index) => ({
      id: `slide-${String(index + 1)}`,
      order: index,
      layout: 'full' as const,
      views: [],
    })),
  };
}

describe('rotationSegments', () => {
  it('given two slides every fifteen minutes when building segments then the hour has four alternating parts', () => {
    const segments = rotationSegments(
      blockWithSlides(2, 900),
      { startMinutes: 480, endMinutes: 540 },
      String,
    );

    expect(segments.map((segment) => [segment.startMinutes, segment.endMinutes, segment.tone])).toEqual([
      [480, 495, 0],
      [495, 510, 1],
      [510, 525, 0],
      [525, 540, 1],
    ]);
  });

  it('given a block without slides when building segments then there are none', () => {
    const segments = rotationSegments(
      blockWithSlides(0, 900),
      { startMinutes: 480, endMinutes: 540 },
      String,
    );

    expect(segments).toEqual([]);
  });

  it('given a very short interval over a long block when building segments then the block stays plain', () => {
    const segments = rotationSegments(blockWithSlides(2, 30), { startMinutes: 0, endMinutes: 1440 }, String);

    expect(segments).toEqual([]);
  });

  it('given slide positions when choosing tones then they repeat after four', () => {
    expect([1, 2, 3, 4, 5].map(toneOfSlide)).toEqual([0, 1, 2, 3, 0]);
  });
});

describe('blockChanged', () => {
  const block = { ...aBlock('block-1', '07:00:00', '00:00:00'), intervalSeconds: 900 };

  it('given the saved values in another notation when comparing then nothing changed', () => {
    const changed = blockChanged(block, {
      start: '07:00',
      end: '00:00',
      intervalSeconds: 900,
      rotation: 'sequence',
    });

    expect(changed).toBe(false);
  });

  it('given another end time when comparing then the block changed', () => {
    const changed = blockChanged(block, {
      start: '07:00',
      end: '23:00',
      intervalSeconds: 900,
      rotation: 'sequence',
    });

    expect(changed).toBe(true);
  });

  it('given another rotation when comparing then the block changed', () => {
    const changed = blockChanged(block, {
      start: '07:00',
      end: '00:00',
      intervalSeconds: 900,
      rotation: 'shuffle',
    });

    expect(changed).toBe(true);
  });
});
