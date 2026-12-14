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
      kind: 'sleeping',
      sleepUntil: '2026-01-01T07:00:00Z',
    });

    expect(display).toEqual({
      renderId: null,
      filename: null,
      renderedAt: null,
      refreshRateSeconds: 60,
      kind: 'sleeping',
      sleepUntil: '2026-01-01T07:00:00Z',
    });
  });

  it.each(['content', 'pending', 'sleeping', 'nothingScheduled', 'error'])(
    'given the %s kind when mapped then it is kept',
    (kind) => {
      const display = toCurrentDisplay({
        renderId: null,
        filename: null,
        renderedAt: null,
        refreshRateSeconds: 60,
        kind,
        sleepUntil: null,
      });

      expect(display.kind).toBe(kind);
    },
  );

  it('given a response with a null sleepUntil when mapped then sleepUntil is null', () => {
    const display = toCurrentDisplay({
      renderId: null,
      filename: null,
      renderedAt: null,
      refreshRateSeconds: 60,
      kind: 'nothingScheduled',
      sleepUntil: null,
    });

    expect(display.sleepUntil).toBeNull();
  });

  it('given an unknown kind without a render when mapped then it is nothing scheduled', () => {
    const display = toCurrentDisplay({
      renderId: null,
      filename: null,
      renderedAt: null,
      refreshRateSeconds: 60,
      kind: 'idle',
      sleepUntil: null,
    });

    expect(display.kind).toBe('nothingScheduled');
  });

  it('given an unknown kind with a render when mapped then it is content', () => {
    const display = toCurrentDisplay({
      renderId: 'render-1',
      filename: 'a.png',
      renderedAt: '2026-01-01T07:00:00Z',
      refreshRateSeconds: 60,
      kind: 'render',
      sleepUntil: null,
    });

    expect(display.kind).toBe('content');
  });
});
