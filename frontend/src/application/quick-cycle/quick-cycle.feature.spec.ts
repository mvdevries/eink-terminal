import { TestBed } from '@angular/core/testing';
import { failure } from '../../domain/common/result';
import { QUICK_CYCLE_MAX_VIEWS } from '../../domain/quick-cycle/quick-cycle';
import { provideTestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { FakeQuickCycleRepository, aQuickCycle, quickCycleProviders } from './quick-cycle-test-support';
import { QuickCycleFeature, TIMEOUT_OUT_OF_RANGE_ERROR } from './quick-cycle.feature';

describe('QuickCycleFeature', () => {
  let repository: FakeQuickCycleRepository;
  let feature: QuickCycleFeature;
  let toasts: ToastsFeature;

  beforeEach(() => {
    repository = new FakeQuickCycleRepository();
    repository.stored = aQuickCycle({ enabled: false, viewIds: ['view-1'], timeoutSeconds: 30 });
    TestBed.configureTestingModule({
      providers: [...provideTestDoubles(), ...quickCycleProviders(repository)],
    });
    feature = TestBed.inject(QuickCycleFeature);
    toasts = TestBed.inject(ToastsFeature);
  });

  it('given a stored cycle when loaded then saved and draft hold it and nothing changed', async () => {
    await feature.load('device-1');

    expect(feature.saved()).toEqual({ status: 'loaded', value: repository.stored });
    expect(feature.draft()).toEqual(repository.stored);
    expect(feature.changed()).toBe(false);
    expect(feature.canSave()).toBe(false);
  });

  it('given a failing server when loaded then the cycle is failed and an error toast is shown', async () => {
    repository.getResult = failure({ kind: 'unavailable', code: 'unavailable' });

    await feature.load('device-1');

    expect(feature.saved().status).toBe('failed');
    expect(toasts.toasts().at(-1)).toMatchObject({ kind: 'error', messageKey: 'errors.unavailable' });
  });

  it('given a loaded cycle when it is switched on then it changed and can be saved', async () => {
    await feature.load('device-1');

    feature.setEnabled(true);

    expect(feature.changed()).toBe(true);
    expect(feature.canSave()).toBe(true);
  });

  it('given a loaded cycle when views are added, moved and removed then the draft follows', async () => {
    await feature.load('device-1');

    feature.addView('view-2');
    feature.addView('view-3');
    feature.moveView(2, 0);
    feature.removeViewAt(1);

    expect(feature.draft().viewIds).toEqual(['view-3', 'view-2']);
  });

  it('given a view already in the cycle when checked then it cannot be added again', async () => {
    await feature.load('device-1');

    const result = feature.canAddView('view-1');

    expect(result).toBe(false);
  });

  it('given twenty views when loaded then the cycle is full', async () => {
    repository.stored = aQuickCycle({
      viewIds: Array.from({ length: QUICK_CYCLE_MAX_VIEWS }, (_, index) => `view-${index + 1}`),
    });

    await feature.load('device-1');

    expect(feature.full()).toBe(true);
    expect(feature.canAddView('view-new')).toBe(false);
  });

  it('given a timeout out of range when set then the field has an error and saving is blocked', async () => {
    await feature.load('device-1');

    feature.setTimeoutSeconds(5);

    expect(feature.timeoutError()).toEqual(TIMEOUT_OUT_OF_RANGE_ERROR);
    expect(feature.changed()).toBe(true);
    expect(feature.canSave()).toBe(false);
  });

  it('given a change when saved then the cycle is put and stored and a toast is shown', async () => {
    await feature.load('device-1');
    feature.setEnabled(true);
    feature.addView('view-2');

    const saved = await feature.save();

    expect(saved).toBe(true);
    expect(repository.updates).toEqual([
      { deviceId: 'device-1', cycle: { enabled: true, viewIds: ['view-1', 'view-2'], timeoutSeconds: 30 } },
    ]);
    expect(feature.changed()).toBe(false);
    expect(toasts.toasts().at(-1)).toMatchObject({
      kind: 'success',
      messageKey: 'devices.quickCycle.toasts.saved',
    });
  });

  it('given no change when saved then nothing is put', async () => {
    await feature.load('device-1');

    const saved = await feature.save();

    expect(saved).toBe(false);
    expect(repository.updates).toEqual([]);
  });

  it('given a rejected view when saved then the error goes to the toast and the draft is kept', async () => {
    repository.updateResult = failure({ kind: 'invalid', code: 'quick_cycle.view_not_found' });
    await feature.load('device-1');
    feature.addView('view-2');

    const saved = await feature.save();

    expect(saved).toBe(false);
    expect(feature.changed()).toBe(true);
    expect(toasts.toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'devices.quickCycle.errors.viewNotFound',
    });
  });

  it('given a timeout rejected by the server when saved then the error stays at the field', async () => {
    repository.updateResult = failure(TIMEOUT_OUT_OF_RANGE_ERROR);
    await feature.load('device-1');
    feature.setTimeoutSeconds(60);

    await feature.save();

    expect(feature.timeoutError()).toEqual(TIMEOUT_OUT_OF_RANGE_ERROR);
    expect(toasts.toasts()).toHaveLength(0);
  });

  it('given a server timeout error when the timeout is edited then the field error clears', async () => {
    repository.updateResult = failure(TIMEOUT_OUT_OF_RANGE_ERROR);
    await feature.load('device-1');
    feature.setTimeoutSeconds(60);
    await feature.save();

    feature.setTimeoutSeconds(90);

    expect(feature.timeoutError()).toBeUndefined();
  });
});
