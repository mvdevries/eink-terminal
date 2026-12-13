import { TestBed } from '@angular/core/testing';
import { ScheduleRepository } from '../../domain/repositories/schedule-repository';
import { FakeScheduleRepository, aBlock, aDayPlan } from '../schedule/scheduling-test-support';
import { createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { AddSlideFeature, SlideDraft, settingsOf, slideInputOf, viewsForLayout } from './add-slide.feature';
import { ViewOption } from './view-catalog';

function option(viewId: string, template: 'full' | 'half'): ViewOption {
  return {
    viewId,
    viewName: viewId,
    template,
    appId: 'app-1',
    appSlug: 'app',
    appName: 'App',
    settingsSchema: [
      {
        key: 'count',
        label: 'Count',
        type: 'number',
        required: false,
        default: null,
        options: null,
        min: null,
        max: null,
      },
      {
        key: 'compact',
        label: 'Compact',
        type: 'boolean',
        required: false,
        default: null,
        options: null,
        min: null,
        max: null,
      },
    ],
  };
}

const OPTIONS = [option('full-view', 'full'), option('half-a', 'half'), option('half-b', 'half')];

describe('viewsForLayout', () => {
  it('given a full layout when filtering then only full views remain', () => {
    const views = viewsForLayout(OPTIONS, 'full');

    expect(views.map((view) => view.viewId)).toEqual(['full-view']);
  });

  it('given a split layout when filtering then only half views remain', () => {
    const views = viewsForLayout(OPTIONS, 'split');

    expect(views.map((view) => view.viewId)).toEqual(['half-a', 'half-b']);
  });
});

describe('settingsOf', () => {
  it('given no filled values when converting then no settings are sent', () => {
    const settings = settingsOf(OPTIONS[0], { count: ' ' });

    expect(settings).toBeNull();
  });

  it('given filled values when converting then they are typed by the schema', () => {
    const settings = settingsOf(OPTIONS[0], { count: '3', compact: 'true' });

    expect(settings).toEqual({ count: 3, compact: true });
  });
});

describe('slideInputOf', () => {
  it('given a full layout with a view when building then one full view is sent', () => {
    const draft: SlideDraft = { layout: 'full', placements: { full: { viewId: 'full-view', settings: {} } } };

    const input = slideInputOf(draft, OPTIONS);

    expect(input).toEqual({
      layout: 'full',
      views: [{ position: 'full', viewId: 'full-view', settings: null }],
    });
  });

  it('given a split layout with only a left view when building then nothing is built', () => {
    const draft: SlideDraft = { layout: 'split', placements: { left: { viewId: 'half-a', settings: {} } } };

    const input = slideInputOf(draft, OPTIONS);

    expect(input).toBeUndefined();
  });

  it('given a split layout with two views when building then left and right are sent', () => {
    const draft: SlideDraft = {
      layout: 'split',
      placements: {
        left: { viewId: 'half-a', settings: {} },
        right: { viewId: 'half-b', settings: { count: '2' } },
      },
    };

    const input = slideInputOf(draft, OPTIONS);

    expect(input?.views.map((view) => view.position)).toEqual(['left', 'right']);
    expect(input?.views[1]?.settings).toEqual({ count: 2 });
  });
});

describe('AddSlideFeature', () => {
  let repository: FakeScheduleRepository;
  let feature: AddSlideFeature;

  beforeEach(() => {
    repository = new FakeScheduleRepository();
    repository.dayPlans = [aDayPlan('plan-1', 'Workday', [aBlock('block-1', '08:00', '09:00')])];
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(createTestDoubles()),
        { provide: ScheduleRepository, useValue: repository },
      ],
    });
    feature = TestBed.inject(AddSlideFeature);
  });

  it('given an incomplete draft when adding then the view is required and nothing is sent', async () => {
    const added = await feature.add('plan-1', 'block-1', { layout: 'full', placements: {} }, OPTIONS);

    expect(added).toBe(false);
    expect(feature.viewRequired()).toBe(true);
    expect(repository.calls).not.toContain('addSlide');
  });

  it('given a complete draft when adding then the slide is added to the block', async () => {
    const draft: SlideDraft = { layout: 'full', placements: { full: { viewId: 'full-view', settings: {} } } };

    const added = await feature.add('plan-1', 'block-1', draft, OPTIONS);

    expect(added).toBe(true);
    expect(repository.dayPlans[0]?.blocks[0]?.slides.length).toBe(1);
  });

  it('given a failing repository when adding then the error is shown as a toast', async () => {
    repository.failure = { kind: 'unavailable', code: 'http_503' };
    const draft: SlideDraft = { layout: 'full', placements: { full: { viewId: 'full-view', settings: {} } } };

    const added = await feature.add('plan-1', 'block-1', draft, OPTIONS);

    expect(added).toBe(false);
    expect(feature.viewRequired()).toBe(false);
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.unavailable',
    });
  });
});
