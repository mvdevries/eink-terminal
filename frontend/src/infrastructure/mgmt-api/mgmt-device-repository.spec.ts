import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideApiConfiguration } from './generated/api-configuration';
import { MgmtDeviceRepository } from './mgmt-device-repository';

const deviceBody = {
  id: 'device-1',
  macAddress: 'AA:BB:CC:DD:EE:FF',
  name: null,
  model: 'og',
  friendlyId: 'ABC123',
  pairingStatus: 'pending',
  batteryPercent: null,
  wifiRssi: null,
  firmwareVersion: null,
  refreshRateSeconds: null,
  lastSeenAt: null,
  sleepUntil: null,
  scheduleId: null,
};

describe('MgmtDeviceRepository', () => {
  let repository: MgmtDeviceRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideApiConfiguration(''),
        MgmtDeviceRepository,
      ],
    });
    repository = TestBed.inject(MgmtDeviceRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('given devices when listed then the devices path is requested', async () => {
    const pending = repository.list();
    const request = http.expectOne('/mgmt/devices');
    request.flush([deviceBody]);

    await pending;

    expect(request.request.method).toBe('GET');
  });

  it('given a missing device when fetched then a not found failure is returned', async () => {
    const pending = repository.get('device-1');
    http
      .expectOne('/mgmt/devices/device-1')
      .flush({ code: 'device.not_found' }, { status: 404, statusText: 'Not Found' });

    const result = await pending;

    expect(result).toEqual({ ok: false, error: { kind: 'notFound', code: 'device.not_found' } });
  });

  it('given a new name when renamed then the name is sent in the body', async () => {
    const pending = repository.rename('device-1', 'Kitchen');
    const request = http.expectOne('/mgmt/devices/device-1');
    request.flush({ ...deviceBody, name: 'Kitchen' });

    await pending;

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ name: 'Kitchen' });
  });

  it('given a pending device when claimed then the claim endpoint is called with the name', async () => {
    const pending = repository.claim('device-1', 'Hallway');
    const request = http.expectOne('/mgmt/devices/device-1/claim');
    request.flush({ ...deviceBody, name: 'Hallway', pairingStatus: 'claimed' });

    await pending;

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ name: 'Hallway' });
  });

  it('given a device when removed then a delete request succeeds', async () => {
    const pending = repository.remove('device-1');
    const request = http.expectOne('/mgmt/devices/device-1');
    request.flush(null);

    const result = await pending;

    expect(request.request.method).toBe('DELETE');
    expect(result.ok).toBe(true);
  });

  it('given logs when fetched then the device logs path is requested', async () => {
    const pending = repository.getLogs('device-1');
    const request = http.expectOne('/mgmt/devices/device-1/logs');
    request.flush([]);

    await pending;

    expect(request.request.method).toBe('GET');
  });

  it('given a current display when fetched then the current path is requested', async () => {
    const body = {
      renderId: null,
      filename: null,
      renderedAt: null,
      refreshRateSeconds: 60,
      kind: 'nothingScheduled',
      sleepUntil: null,
    };
    const pending = repository.getCurrentDisplay('device-1');
    const request = http.expectOne('/mgmt/devices/device-1/current');
    request.flush(body);

    await pending;

    expect(request.request.method).toBe('GET');
  });
});
