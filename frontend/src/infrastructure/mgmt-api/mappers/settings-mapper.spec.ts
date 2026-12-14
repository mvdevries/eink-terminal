import { toSettings, toUpdateSettingsRequest } from './settings-mapper';

describe('settings-mapper', () => {
  it('given a settings response when mapped then every field is carried over', () => {
    const response = {
      refreshMinSeconds: 60,
      refreshMaxSeconds: 900,
      retentionHours: 1,
      timeZone: 'Europe/Amsterdam',
      sleepScreenViewId: 'view-1',
      nothingScheduledScreenViewId: null,
      baseUrl: 'http://localhost',
    };

    const settings = toSettings(response);

    expect(settings).toEqual(response);
  });

  it('given a settings change when mapped then the base url is not part of the request', () => {
    const request = toUpdateSettingsRequest({
      refreshMinSeconds: 60,
      refreshMaxSeconds: 900,
      retentionHours: 24,
      timeZone: 'UTC',
      sleepScreenViewId: null,
      nothingScheduledScreenViewId: 'view-2',
    });

    expect(request).toEqual({
      refreshMinSeconds: 60,
      refreshMaxSeconds: 900,
      retentionHours: 24,
      timeZone: 'UTC',
      sleepScreenViewId: null,
      nothingScheduledScreenViewId: 'view-2',
    });
  });
});
