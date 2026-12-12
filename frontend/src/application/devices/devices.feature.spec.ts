import { TestBed } from '@angular/core/testing';
import { failure, success } from '../../domain/common/result';
import { provideTestDoubles } from '../../testing/testing.providers';
import { DevicesFeature } from './devices.feature';
import {
  FakeDeviceRepository,
  UNAVAILABLE,
  aDevice,
  aDisplay,
  repositoryProviders,
  stubObjectUrls,
} from './device-test-support';

describe('DevicesFeature', () => {
  let repository: FakeDeviceRepository;
  let feature: DevicesFeature;
  let objectUrls: ReturnType<typeof stubObjectUrls>;

  beforeEach(() => {
    objectUrls = stubObjectUrls();
    repository = new FakeDeviceRepository();
    TestBed.configureTestingModule({
      providers: [...provideTestDoubles(), ...repositoryProviders(repository)],
    });
    feature = TestBed.inject(DevicesFeature);
  });

  it('given nothing loaded when created then the state is idle', () => {
    const state = feature.devices();

    expect(state.status).toBe('idle');
  });

  it('given a failing list when loaded then the state is failed with the error', async () => {
    repository.listResult = failure(UNAVAILABLE);

    await feature.load();

    expect(feature.devices()).toEqual({ status: 'failed', error: UNAVAILABLE });
  });

  it('given claimed and pending devices when loaded then they are split and sorted', async () => {
    repository.devices = [
      aDevice({ id: 'b', name: 'Zed' }),
      aDevice({ id: 'p', name: null, pairingStatus: 'pending' }),
      aDevice({ id: 'a', name: 'Alpha' }),
    ];

    await feature.load();

    expect(feature.claimedDevices().map((device) => device.id)).toEqual(['a', 'b']);
    expect(feature.pendingDevices().map((device) => device.id)).toEqual(['p']);
  });

  it('given a claimed device with a render when loaded then it has a preview url and display', async () => {
    repository.devices = [aDevice({ id: 'a' })];

    await feature.load();

    expect(feature.previewUrls().get('a')).toBe('blob:preview-1');
    expect(feature.displays().get('a')?.renderId).toBe('render-1');
  });

  it('given a current display without a render when loaded then there is no preview url', async () => {
    repository.devices = [aDevice({ id: 'a' })];
    repository.display = success(aDisplay({ renderId: null }));

    await feature.load();

    expect(feature.previewUrls().has('a')).toBe(false);
  });

  it('given a failing current display when loaded then the device is still listed without preview', async () => {
    repository.devices = [aDevice({ id: 'a' })];
    repository.display = failure(UNAVAILABLE);

    await feature.load();

    expect(feature.claimedDevices()).toHaveLength(1);
    expect(feature.previewUrls().size).toBe(0);
  });

  it('given loaded previews when released then the object urls are revoked', async () => {
    repository.devices = [aDevice({ id: 'a' })];
    await feature.load();

    feature.release();

    expect(objectUrls.revoked).toEqual(['blob:preview-1']);
    expect(feature.previewUrls().size).toBe(0);
  });
});
