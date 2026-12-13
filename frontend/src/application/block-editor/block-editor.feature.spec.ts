import { TestBed } from '@angular/core/testing';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { BlockInput } from '../../domain/scheduling/day-plan';
import { FakeScheduleRepository, aBlock, aDayPlan, aSlide } from '../schedule/scheduling-test-support';
import { createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { BlockEditorFeature } from './block-editor.feature';

function input(start: string, end: string): BlockInput {
  return { start, end, intervalSeconds: 120, rotation: 'shuffle' };
}

describe('BlockEditorFeature', () => {
  let repository: FakeScheduleRepository;
  let feature: BlockEditorFeature;

  beforeEach(() => {
    repository = new FakeScheduleRepository();
    repository.dayPlans = [
      aDayPlan('plan-1', 'Workday', [
        aBlock('block-1', '06:00', '09:00', [
          aSlide('slide-1', 0),
          aSlide('slide-2', 1),
          aSlide('slide-3', 2),
        ]),
        aBlock('block-2', '12:00', '14:00'),
      ]),
    ];
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(createTestDoubles()),
        { provide: ScheduleRepository, useValue: repository },
      ],
    });
    feature = TestBed.inject(BlockEditorFeature);
  });

  it('given an existing block when loading then the block is exposed with the other blocks apart', async () => {
    await feature.load('plan-1', 'block-1');

    expect(feature.block()?.id).toBe('block-1');
    expect(feature.otherBlocks().map((block) => block.id)).toEqual(['block-2']);
  });

  it('given a missing plan when loading then the day plan state is the repository result', async () => {
    repository.failure = { kind: 'notFound', code: 'http_404' };

    await feature.load('plan-x', undefined);

    expect(feature.dayPlan().status).toBe('failed');
  });

  it('given a block overlapping another block when saving then nothing is sent', async () => {
    await feature.load('plan-1', 'block-1');

    const saved = await feature.saveBlock(input('11:00', '13:00'));

    expect(saved).toBeUndefined();
    expect(repository.calls).not.toContain('updateBlock');
  });

  it('given an existing block when saving valid times then the block is updated', async () => {
    await feature.load('plan-1', 'block-1');

    const saved = await feature.saveBlock(input('07:00', '10:00'));

    expect(saved).toBe('block-1');
    expect(feature.block()?.start).toBe('07:00');
    expect(feature.block()?.rotation).toBe('shuffle');
  });

  it('given a new block when saving then the id of the created block is returned', async () => {
    await feature.load('plan-1', undefined);

    const saved = await feature.saveBlock(input('15:00', '16:00'));

    expect(saved).toBe('block-new');
  });

  it('given a server rejection when saving then the error is shown as a toast', async () => {
    await feature.load('plan-1', 'block-1');
    repository.failure = { kind: 'conflict', code: 'block.overlaps' };

    const saved = await feature.saveBlock(input('07:00', '10:00'));

    expect(saved).toBeUndefined();
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'scheduling.errors.block_overlap',
    });
  });

  it('given a block when deleting it then the plan no longer holds it', async () => {
    await feature.load('plan-1', 'block-2');

    const deleted = await feature.deleteBlock();

    expect(deleted).toBe(true);
    expect(repository.dayPlans[0]?.blocks.map((block) => block.id)).toEqual(['block-1']);
  });

  it('given three slides when dragging the middle one to the end then it becomes the last', async () => {
    await feature.load('plan-1', 'block-1');

    const moved = await feature.moveSlideTo('slide-2', 2);

    expect(moved).toBe(true);
    expect(repository.lastReorder).toEqual(['slide-1', 'slide-3', 'slide-2']);
  });

  it('given three slides when dragging the last one to the start then it becomes the first', async () => {
    await feature.load('plan-1', 'block-1');

    const moved = await feature.moveSlideTo('slide-3', 0);

    expect(moved).toBe(true);
    expect(repository.lastReorder).toEqual(['slide-3', 'slide-1', 'slide-2']);
  });

  it('given a slide when dropping it on its own place then nothing is sent', async () => {
    await feature.load('plan-1', 'block-1');

    const moved = await feature.moveSlideTo('slide-1', 0);

    expect(moved).toBe(false);
    expect(repository.calls).not.toContain('reorderSlides');
  });

  it('given a slide when deleting it then the block no longer has it', async () => {
    await feature.load('plan-1', 'block-1');

    const deleted = await feature.deleteSlide('slide-2');

    expect(deleted).toBe(true);
    expect(feature.block()?.slides.map((slide) => slide.id)).toEqual(['slide-1', 'slide-3']);
  });
});
