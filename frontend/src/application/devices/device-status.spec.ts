import {
  batteryDescriptor,
  deviceDisplayName,
  deviceHealth,
  displayState,
  elapsedDescriptor,
  healthTone,
  nextRefreshDescriptor,
  refreshRateDescriptor,
  sortDevices,
  visibleLogs,
  wifiDescriptor,
} from './device-status';
import { aDevice, aDisplay, aLog } from './device-test-support';

const NOW = Date.parse('2026-01-01T12:00:00.000Z');

function minutesBefore(minutes: number): string {
  return new Date(NOW - minutes * 60_000).toISOString();
}

describe('deviceDisplayName', () => {
  it('given a named device when displayed then it shows the trimmed name', () => {
    const device = aDevice({ name: '  Kitchen  ' });

    const name = deviceDisplayName(device);

    expect(name).toBe('Kitchen');
  });

  it('given a device without a name when displayed then it shows the friendly id', () => {
    const device = aDevice({ name: null, friendlyId: 'XYZ789' });

    const name = deviceDisplayName(device);

    expect(name).toBe('XYZ789');
  });
});

describe('deviceHealth', () => {
  it('given a pending device when health is read then it is pending', () => {
    const device = aDevice({ pairingStatus: 'pending' });

    const health = deviceHealth(device, NOW);

    expect(health).toBe('pending');
  });

  it('given a claimed device never seen when health is read then it is never seen', () => {
    const device = aDevice({ lastSeenAt: null });

    const health = deviceHealth(device, NOW);

    expect(health).toBe('neverSeen');
  });

  it('given a device seen within two refresh intervals when health is read then it is online', () => {
    const device = aDevice({ refreshRateSeconds: 600, lastSeenAt: minutesBefore(15) });

    const health = deviceHealth(device, NOW);

    expect(health).toBe('online');
  });

  it('given a device silent for longer than two refresh intervals when health is read then it is stale', () => {
    const device = aDevice({ refreshRateSeconds: 600, lastSeenAt: minutesBefore(25) });

    const health = deviceHealth(device, NOW);

    expect(health).toBe('stale');
  });

  it('given a device without a refresh rate when health is read then a default window applies', () => {
    const device = aDevice({ refreshRateSeconds: null, lastSeenAt: minutesBefore(20) });

    const health = deviceHealth(device, NOW);

    expect(health).toBe('online');
  });
});

describe('healthTone', () => {
  it('given each health when mapped then the tones are distinct per state', () => {
    const tones = (['pending', 'online', 'stale', 'neverSeen'] as const).map((health) => healthTone(health));

    expect(tones).toEqual(['pending', 'ok', 'slow', 'default']);
  });
});

describe('elapsedDescriptor', () => {
  it('given no timestamp when described then it says never', () => {
    const descriptor = elapsedDescriptor(null, NOW);

    expect(descriptor.key).toBe('devices.time.never');
  });

  it('given a moment seconds ago when described then it says just now', () => {
    const descriptor = elapsedDescriptor(minutesBefore(0), NOW);

    expect(descriptor.key).toBe('devices.time.justNow');
  });

  it('given minutes ago when described then it counts minutes', () => {
    const descriptor = elapsedDescriptor(minutesBefore(12), NOW);

    expect(descriptor).toEqual({ key: 'devices.time.minutesAgo', parameters: { count: 12 } });
  });

  it('given hours ago when described then it counts hours', () => {
    const descriptor = elapsedDescriptor(minutesBefore(180), NOW);

    expect(descriptor).toEqual({ key: 'devices.time.hoursAgo', parameters: { count: 3 } });
  });

  it('given days ago when described then it counts days', () => {
    const descriptor = elapsedDescriptor(minutesBefore(60 * 24 * 2), NOW);

    expect(descriptor).toEqual({ key: 'devices.time.daysAgo', parameters: { count: 2 } });
  });

  it('given an unparsable timestamp when described then it says never', () => {
    const descriptor = elapsedDescriptor('not-a-date', NOW);

    expect(descriptor.key).toBe('devices.time.never');
  });
});

describe('nextRefreshDescriptor', () => {
  it('given a device never seen when described then it is unknown', () => {
    const device = aDevice({ lastSeenAt: null });

    const descriptor = nextRefreshDescriptor(device, NOW);

    expect(descriptor.key).toBe('devices.time.unknown');
  });

  it('given a refresh due in minutes when described then it counts the remaining minutes', () => {
    const device = aDevice({ refreshRateSeconds: 600, lastSeenAt: minutesBefore(6) });

    const descriptor = nextRefreshDescriptor(device, NOW);

    expect(descriptor).toEqual({ key: 'devices.time.minutes', parameters: { count: 4 } });
  });

  it('given a refresh further than an hour away when described then it counts hours', () => {
    const device = aDevice({ refreshRateSeconds: 7200, lastSeenAt: minutesBefore(1) });

    const descriptor = nextRefreshDescriptor(device, NOW);

    expect(descriptor).toEqual({ key: 'devices.time.hours', parameters: { count: 2 } });
  });

  it('given an overdue refresh when described then it is due', () => {
    const device = aDevice({ refreshRateSeconds: 600, lastSeenAt: minutesBefore(30) });

    const descriptor = nextRefreshDescriptor(device, NOW);

    expect(descriptor.key).toBe('devices.time.due');
  });
});

describe('value descriptors', () => {
  it('given a missing battery when described then it is unknown', () => {
    const descriptor = batteryDescriptor(null);

    expect(descriptor.key).toBe('devices.value.unknown');
  });

  it('given a battery percentage when described then it is rounded', () => {
    const descriptor = batteryDescriptor(81.6);

    expect(descriptor).toEqual({ key: 'devices.value.percent', parameters: { value: 82 } });
  });

  it('given a signal strength when described then it carries the dBm value', () => {
    const descriptor = wifiDescriptor(-55);

    expect(descriptor).toEqual({ key: 'devices.value.dbm', parameters: { value: -55 } });
  });

  it('given a refresh rate under a minute when described then it uses seconds', () => {
    const descriptor = refreshRateDescriptor(30);

    expect(descriptor).toEqual({ key: 'devices.value.everySeconds', parameters: { count: 30 } });
  });

  it('given a refresh rate over a minute when described then it uses minutes', () => {
    const descriptor = refreshRateDescriptor(900);

    expect(descriptor).toEqual({ key: 'devices.value.everyMinutes', parameters: { count: 15 } });
  });
});

describe('sortDevices', () => {
  it('given claimed and pending devices when sorted then claimed come first by name', () => {
    const devices = [
      aDevice({ id: 'a', name: 'Zed' }),
      aDevice({ id: 'b', name: null, friendlyId: 'AAA', pairingStatus: 'pending' }),
      aDevice({ id: 'c', name: 'Alpha' }),
    ];

    const sorted = sortDevices(devices).map((device) => device.id);

    expect(sorted).toEqual(['c', 'a', 'b']);
  });
});

describe('visibleLogs', () => {
  const logs = [
    aLog({ id: 'old', level: 'info', timestamp: minutesBefore(30) }),
    aLog({ id: 'new', level: 'ERROR', timestamp: minutesBefore(1) }),
    aLog({ id: 'mid', level: 'warn', timestamp: minutesBefore(10) }),
  ];

  it('given all levels when filtered then the newest line comes first', () => {
    const shown = visibleLogs(logs, 'all').map((log) => log.id);

    expect(shown).toEqual(['new', 'mid', 'old']);
  });

  it('given a level when filtered then only that level remains regardless of casing', () => {
    const shown = visibleLogs(logs, 'error').map((log) => log.id);

    expect(shown).toEqual(['new']);
  });
});

describe('displayState', () => {
  it('given content when described then no state shows', () => {
    expect(displayState(aDisplay({ kind: 'content' }), 'en')).toBeUndefined();
  });

  it('given no display when described then no state shows', () => {
    expect(displayState(undefined, 'en')).toBeUndefined();
  });

  it('given nothing scheduled when described then it says so', () => {
    const state = displayState(aDisplay({ kind: 'nothingScheduled' }), 'en');

    expect(state).toEqual({ text: { key: 'devices.state.nothingScheduled' }, tone: 'default' });
  });

  it('given a pending display when described then it uses the pending text', () => {
    const state = displayState(aDisplay({ kind: 'pending' }), 'en');

    expect(state).toEqual({ text: { key: 'devices.state.pending' }, tone: 'pending' });
  });

  it('given an error display when described then it uses the error text', () => {
    const state = displayState(aDisplay({ kind: 'error' }), 'en');

    expect(state).toEqual({ text: { key: 'devices.state.error' }, tone: 'slow' });
  });

  it('given a sleeping display with a wake time when described then the time is passed along', () => {
    const state = displayState(aDisplay({ kind: 'sleeping', sleepUntil: '2026-01-01T07:00:00.000Z' }), 'en');

    expect(state?.text.key).toBe('devices.state.sleepingUntil');
    expect(typeof state?.text.parameters?.['time']).toBe('string');
  });

  it('given a sleeping display without a wake time when described then it says sleeping', () => {
    const state = displayState(aDisplay({ kind: 'sleeping', sleepUntil: null }), 'en');

    expect(state?.text).toEqual({ key: 'devices.state.sleeping' });
  });
});
