import { TestBed } from '@angular/core/testing';
import { failure } from '../../domain/common/result';
import {
  FakeDeviceRepository,
  UNAVAILABLE,
  aDevice,
  repositoryProviders,
} from '../devices/device-test-support';
import { createTestDoubles, provideTestDoubles, TestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { PAIRING_NAME_REQUIRED_ERROR, PENDING_POLL_INTERVAL_MS, PairingFeature } from './pairing.feature';

async function flush(): Promise<void> {
  for (let attempt = 0; attempt < 10; attempt++) {
    await Promise.resolve();
  }
}

describe('PairingFeature', () => {
  let repository: FakeDeviceRepository;
  let doubles: TestDoubles;
  let feature: PairingFeature;

  beforeEach(() => {
    doubles = createTestDoubles();
    repository = new FakeDeviceRepository();
    repository.devices = [
      aDevice({ id: 'claimed-1' }),
      aDevice({ id: 'pending-1', name: null, pairingStatus: 'pending' }),
    ];
    TestBed.configureTestingModule({
      providers: [...provideTestDoubles(doubles), ...repositoryProviders(repository)],
    });
    feature = TestBed.inject(PairingFeature);
  });

  afterEach(() => {
    feature.stop();
  });

  it('given claimed and pending devices when loaded then only pending devices are listed', async () => {
    await feature.load();

    const state = feature.pendingDevices();

    expect(state.status === 'loaded' && state.value.map((device) => device.id)).toEqual(['pending-1']);
  });

  it('given settings when loaded then the setup address is the base url', async () => {
    await feature.load();

    expect(feature.setupAddress()).toBe('http://localhost:5080');
  });

  it('given a failing list when loaded then the pending state is failed', async () => {
    repository.listResult = failure(UNAVAILABLE);

    await feature.load();

    expect(feature.pendingDevices()).toEqual({ status: 'failed', error: UNAVAILABLE });
  });

  it('given a loaded feature when the poll interval passes then the pending list is refreshed', async () => {
    await feature.load();
    repository.devices = [
      aDevice({ id: 'pending-1', name: null, pairingStatus: 'pending' }),
      aDevice({ id: 'pending-2', name: null, pairingStatus: 'pending' }),
    ];

    doubles.clock.advanceBy(PENDING_POLL_INTERVAL_MS);
    await flush();

    const state = feature.pendingDevices();
    expect(state.status === 'loaded' && state.value).toHaveLength(2);
    expect(doubles.clock.pendingTimerCount()).toBe(1);
  });

  it('given a loaded feature when stopped then polling ends', async () => {
    await feature.load();

    feature.stop();

    expect(doubles.clock.pendingTimerCount()).toBe(0);
    expect(feature.pendingDevices().status).toBe('idle');
  });

  it('given a pending device when claimed with a name then it is claimed and a toast is shown', async () => {
    await feature.load();
    const toasts = TestBed.inject(ToastsFeature);

    const claimed = await feature.claim('pending-1', '  Hallway ');

    expect(claimed).toBe(true);
    expect(repository.claimed).toEqual([{ id: 'pending-1', name: 'Hallway' }]);
    expect(feature.claimedDevice()?.name).toBe('Hallway');
    expect(toasts.toasts()[0]?.messageKey).toBe('devices.pair.toasts.claimed');
    expect(feature.claiming()).toBe(false);
  });

  it('given an empty name when claimed then nothing is sent and the error is set', async () => {
    await feature.load();

    const claimed = await feature.claim('pending-1', ' ');

    expect(claimed).toBe(false);
    expect(repository.claimed).toEqual([]);
    expect(feature.claimError()).toEqual(PAIRING_NAME_REQUIRED_ERROR);
  });

  it('given a failing claim when claimed then an error toast shows and no device is claimed', async () => {
    await feature.load();
    repository.claimResult = failure(UNAVAILABLE);

    const claimed = await feature.claim('pending-1', 'Hallway');

    expect(claimed).toBe(false);
    expect(feature.claimError()).toBeUndefined();
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.unavailable',
    });
    expect(feature.claimedDevice()).toBeUndefined();
  });
});
