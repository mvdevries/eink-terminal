import { DeviceResponse } from '../generated/models/device-response';
import { toCurrentDisplay, toDevice, toDeviceLog } from './device-mapper';

describe('device-mapper', () => {
  it('given a device response when mapped then every field is carried over', () => {
    const response: DeviceResponse = {
      id: 'device-1',
      macAddress: 'AA:BB:CC:DD:EE:FF',
      name: 'Kitchen',
      model: 'og',
      friendlyId: 'ABC123',
      pairingStatus: 'claimed',
      batteryPercent: 80,
      wifiRssi: -60,
      firmwareVersion: '1.0.0',
      refreshRateSeconds: 900,
      lastSeenAt: '2026-01-01T10:00:00Z',
      sleepUntil: null,
      scheduleId: 'schedule-1',
    };

    const device = toDevice(response);

    expect(device).toEqual(response);
  });

  it('given a log response when mapped then it matches the domain log', () => {
    const log = toDeviceLog({ id: 'log-1', timestamp: '2026-01-01T10:00:00Z', level: 'info', message: 'ok' });

    expect(log).toEqual({ id: 'log-1', timestamp: '2026-01-01T10:00:00Z', level: 'info', message: 'ok' });
  });

  it('given a current display response when mapped then it matches the domain display', () => {
    const display = toCurrentDisplay({
      renderId: null,
      filename: null,
      renderedAt: null,
      refreshRateSeconds: 60,
      kind: 'idle',
    });

    expect(display).toEqual({
      renderId: null,
      filename: null,
      renderedAt: null,
      refreshRateSeconds: 60,
      kind: 'idle',
    });
  });
});
