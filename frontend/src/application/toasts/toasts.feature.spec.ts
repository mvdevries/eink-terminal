import { TestBed } from '@angular/core/testing';
import { TestDoubles, createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { ERROR_TOAST_DURATION_MS, SUCCESS_TOAST_DURATION_MS, Toast, ToastsFeature } from './toasts.feature';

describe('ToastsFeature', () => {
  let doubles: TestDoubles;
  let feature: ToastsFeature;

  function toastAt(index: number): Toast {
    const toast = feature.toasts()[index];
    if (toast === undefined) {
      throw new Error(`Expected a toast at index ${index}`);
    }
    return toast;
  }

  beforeEach(() => {
    doubles = createTestDoubles();
    TestBed.configureTestingModule({ providers: provideTestDoubles(doubles) });
    feature = TestBed.inject(ToastsFeature);
  });

  it('given a success request when shown then it is queued with the success duration', () => {
    feature.show({ kind: 'success', messageKey: 'list.toasts.added', parameters: { count: 2 } });

    expect(feature.toasts()).toEqual([
      {
        id: 1,
        kind: 'success',
        messageKey: 'list.toasts.added',
        parameters: { count: 2 },
        durationMs: SUCCESS_TOAST_DURATION_MS,
      },
    ]);
  });

  it('given an error request when shown then it lasts ten seconds', () => {
    feature.show({ kind: 'error', messageKey: 'errors.unexpected', detail: 'Timed out' });

    expect(ERROR_TOAST_DURATION_MS).toBe(10_000);
    expect(toastAt(0).durationMs).toBe(ERROR_TOAST_DURATION_MS);
    expect(toastAt(0).detail).toBe('Timed out');
  });

  it('given an error toast when almost ten seconds pass then it stays', () => {
    feature.show({ kind: 'error', messageKey: 'errors.unexpected' });

    doubles.clock.advanceBy(ERROR_TOAST_DURATION_MS - 1);

    expect(feature.toasts().length).toBe(1);
  });

  it('given an error toast when ten seconds pass then it disappears', () => {
    feature.show({ kind: 'error', messageKey: 'errors.unexpected' });

    doubles.clock.advanceBy(ERROR_TOAST_DURATION_MS);

    expect(feature.toasts()).toEqual([]);
  });

  it('given a server error when shown as error then the message key of its code is used', () => {
    feature.showError({ kind: 'notFound', code: 'schedule.not_found' });

    expect(toastAt(0).kind).toBe('error');
    expect(toastAt(0).messageKey).toBe('scheduling.errors.schedule_not_found');
    expect(toastAt(0).durationMs).toBe(ERROR_TOAST_DURATION_MS);
  });

  it('given an unknown error code when shown as error then the generic key of its kind is used', () => {
    feature.showError({ kind: 'unavailable', code: 'http_0' });

    expect(toastAt(0).messageKey).toBe('errors.unavailable');
  });

  it('given a visible error toast when the same error is shown again then it is not stacked', () => {
    feature.showError({ kind: 'unavailable', code: 'http_0' });

    feature.showError({ kind: 'unavailable', code: 'http_503' });

    expect(feature.toasts().length).toBe(1);
  });

  it('given a visible success toast when the same success is shown again then both are queued', () => {
    feature.show({ kind: 'success', messageKey: 'a' });

    feature.show({ kind: 'success', messageKey: 'a' });

    expect(feature.toasts().length).toBe(2);
  });

  it('given two toasts when shown then both are queued in order with distinct ids', () => {
    feature.show({ kind: 'success', messageKey: 'a' });
    feature.show({ kind: 'success', messageKey: 'b' });

    expect(feature.toasts().map((toast) => toast.messageKey)).toEqual(['a', 'b']);
    expect(toastAt(0).id).not.toBe(toastAt(1).id);
  });

  it('given a toast when its duration passes then it disappears', () => {
    feature.show({ kind: 'success', messageKey: 'a' });

    doubles.clock.advanceBy(SUCCESS_TOAST_DURATION_MS);

    expect(feature.toasts()).toEqual([]);
  });

  it('given a toast when part of its duration passes then it stays', () => {
    feature.show({ kind: 'success', messageKey: 'a' });

    doubles.clock.advanceBy(SUCCESS_TOAST_DURATION_MS - 1);

    expect(feature.toasts().length).toBe(1);
  });

  it('given a paused toast when time passes then it stays', () => {
    feature.show({ kind: 'success', messageKey: 'a' });
    const id = toastAt(0).id;

    feature.pause(id);
    doubles.clock.advanceBy(SUCCESS_TOAST_DURATION_MS * 3);

    expect(feature.toasts().length).toBe(1);
  });

  it('given a resumed toast when the remaining time passes then it disappears', () => {
    feature.show({ kind: 'success', messageKey: 'a' });
    const id = toastAt(0).id;
    doubles.clock.advanceBy(1000);
    feature.pause(id);
    doubles.clock.advanceBy(10_000);

    feature.resume(id);
    doubles.clock.advanceBy(SUCCESS_TOAST_DURATION_MS - 1000 - 1);
    const stillThere = feature.toasts().length;
    doubles.clock.advanceBy(1);

    expect(stillThere).toBe(1);
    expect(feature.toasts()).toEqual([]);
  });

  it('given a running toast when paused twice or resumed while running then nothing breaks', () => {
    feature.show({ kind: 'success', messageKey: 'a' });
    const id = toastAt(0).id;

    feature.resume(id);
    feature.pause(id);
    feature.pause(id);

    expect(doubles.clock.pendingTimerCount()).toBe(0);
    expect(feature.toasts().length).toBe(1);
  });

  it('given an unknown id when paused or resumed then nothing happens', () => {
    feature.pause(99);
    feature.resume(99);

    expect(feature.toasts()).toEqual([]);
  });

  it('given a toast when dismissed then it is removed and its timer is cancelled', () => {
    feature.show({ kind: 'error', messageKey: 'a' });

    feature.dismiss(toastAt(0).id);

    expect(feature.toasts()).toEqual([]);
    expect(doubles.clock.pendingTimerCount()).toBe(0);
  });

  it('given a paused toast when dismissed then it is removed', () => {
    feature.show({ kind: 'error', messageKey: 'a' });
    const id = toastAt(0).id;
    feature.pause(id);

    feature.dismiss(id);

    expect(feature.toasts()).toEqual([]);
  });
});
