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
      displayLanguage: 'en',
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
      sleepScreenViewId: null,
      nothingScheduledScreenViewId: 'view-2',
      displayLanguage: 'en',
    });

    expect(request).toEqual({
      refreshMinSeconds: 60,
      refreshMaxSeconds: 900,
      retentionHours: 24,
      sleepScreenViewId: null,
      nothingScheduledScreenViewId: 'view-2',
      displayLanguage: 'en',
    });
  });

  it('given an unknown display language in the response when mapped then english is used', () => {
    const settings = toSettings({
      refreshMinSeconds: 60,
      refreshMaxSeconds: 900,
      retentionHours: 1,
      timeZone: 'Europe/Amsterdam',
      sleepScreenViewId: null,
      nothingScheduledScreenViewId: null,
      displayLanguage: 'de',
      baseUrl: 'http://localhost',
    });

    expect(settings.displayLanguage).toBe('en');
  });
});
