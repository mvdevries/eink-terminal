import { TestBed } from '@angular/core/testing';
import { failure } from '../../domain/common/result';
import {
  FakeDeviceRepository,
  UNAVAILABLE,
  aDevice,
  aLog,
  repositoryProviders,
  stubObjectUrls,
} from '../devices/device-test-support';
import { provideTestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { DeviceDetailFeature, NAME_REQUIRED_ERROR } from './device-detail.feature';

describe('DeviceDetailFeature', () => {
  let repository: FakeDeviceRepository;
  let feature: DeviceDetailFeature;
  let toasts: ToastsFeature;
  let objectUrls: ReturnType<typeof stubObjectUrls>;

  beforeEach(() => {
    objectUrls = stubObjectUrls();
    repository = new FakeDeviceRepository();
    repository.devices = [aDevice({ id: 'd1', name: 'Kitchen' })];
    repository.logs = [
      aLog({ id: 'l1', level: 'info', timestamp: '2026-01-01T10:00:00.000Z' }),
      aLog({ id: 'l2', level: 'error', timestamp: '2026-01-01T11:00:00.000Z' }),
    ];
    TestBed.configureTestingModule({
      providers: [...provideTestDoubles(), ...repositoryProviders(repository)],
    });
    feature = TestBed.inject(DeviceDetailFeature);
    toasts = TestBed.inject(ToastsFeature);
  });

  it('given a known id when loaded then device, logs, display and preview are available', async () => {
    await feature.load('d1');

    expect(feature.device().status).toBe('loaded');
    expect(feature.logs().status).toBe('loaded');
    expect(feature.currentDisplay().status).toBe('loaded');
    expect(feature.previewUrl()).toBe('blob:preview-1');
  });

  it('given an unknown id when loaded then the device is failed as not found and nothing else loads', async () => {
    await feature.load('missing');

    expect(feature.device()).toEqual({
      status: 'failed',
      error: { kind: 'notFound', code: 'device.notFound' },
    });
    expect(feature.logs().status).toBe('idle');
    expect(feature.currentDisplay().status).toBe('idle');
  });

  it('given failing logs when loaded then only the logs are failed', async () => {
    repository.logsResult = failure(UNAVAILABLE);

    await feature.load('d1');

    expect(feature.device().status).toBe('loaded');
    expect(feature.logs()).toEqual({ status: 'failed', error: UNAVAILABLE });
  });

  it('given loaded logs when a level is chosen then only that level is shown newest first', async () => {
    await feature.load('d1');

    expect(feature.shownLogs().map((log) => log.id)).toEqual(['l2', 'l1']);
    feature.setLevel('error');

    expect(feature.shownLogs().map((log) => log.id)).toEqual(['l2']);
  });

  it('given a loaded device when renamed then the new name is stored and a toast is shown', async () => {
    await feature.load('d1');

    const renamed = await feature.rename('  Office ');

    expect(renamed).toBe(true);
    expect(repository.renamed).toEqual([{ id: 'd1', name: 'Office' }]);
    expect(toasts.toasts()[0]?.messageKey).toBe('devices.detail.toasts.renamed');
    expect(feature.renaming()).toBe(false);
  });

  it('given an empty name when renamed then nothing is sent and the name field shows the error', async () => {
    await feature.load('d1');

    const renamed = await feature.rename('   ');

    expect(renamed).toBe(false);
    expect(repository.renamed).toEqual([]);
    expect(feature.nameError()).toEqual(NAME_REQUIRED_ERROR);
    expect(toasts.toasts()).toHaveLength(0);
  });

  it('given a failing rename when renamed then the error is shown as a toast', async () => {
    await feature.load('d1');
    repository.renameResult = failure(UNAVAILABLE);

    const renamed = await feature.rename('Office');

    expect(renamed).toBe(false);
    expect(feature.nameError()).toBeUndefined();
    expect(toasts.toasts().at(-1)).toMatchObject({ kind: 'error', messageKey: 'errors.unavailable' });
  });

  it('given the server rejects a too long name when renamed then the name field shows the error', async () => {
    await feature.load('d1');
    repository.renameResult = failure({ kind: 'invalid', code: 'device.name_too_long' });

    const renamed = await feature.rename('Office');

    expect(renamed).toBe(false);
    expect(feature.nameError()?.code).toBe('device.name_too_long');
    expect(toasts.toasts()).toHaveLength(0);
  });

  it('given a loaded device when removed then the repository removes it and a toast is shown', async () => {
    await feature.load('d1');

    const removed = await feature.remove();

    expect(removed).toBe(true);
    expect(repository.removed).toEqual(['d1']);
    expect(toasts.toasts()[0]?.messageKey).toBe('devices.detail.toasts.removed');
  });

  it('given a failing removal when removed then it reports false with an error toast', async () => {
    await feature.load('d1');
    repository.removeResult = failure(UNAVAILABLE);

    const removed = await feature.remove();

    expect(removed).toBe(false);
    expect(toasts.toasts().at(-1)).toMatchObject({ kind: 'error', messageKey: 'errors.unavailable' });
  });

  it('given nothing loaded when removed then nothing happens', async () => {
    const removed = await feature.remove();

    expect(removed).toBe(false);
    expect(repository.removed).toEqual([]);
  });

  it('given a loaded preview when released then the object url is revoked', async () => {
    await feature.load('d1');

    feature.release();

    expect(objectUrls.revoked).toEqual(['blob:preview-1']);
    expect(feature.previewUrl()).toBeUndefined();
  });
});
