import {
  DEFAULT_SCREEN,
  SETTINGS_LIMITS,
  SettingsDraft,
  hasChanges,
  hasErrors,
  parseWholeNumber,
  toChange,
  toDraft,
  validateSettingsDraft,
} from './settings-validation';

const VALID_DRAFT: SettingsDraft = {
  refreshMinSeconds: '60',
  refreshMaxSeconds: '3600',
  retentionHours: '1',
  sleepScreen: DEFAULT_SCREEN,
  nothingScheduledScreen: DEFAULT_SCREEN,
  displayLanguage: 'en',
};

const STORED = {
  refreshMinSeconds: 60,
  refreshMaxSeconds: 3600,
  retentionHours: 1,
  timeZone: 'Europe/Amsterdam',
  sleepScreenViewId: null,
  nothingScheduledScreenViewId: null,
  displayLanguage: 'en' as const,
};

describe('validateSettingsDraft', () => {
  it('given a valid draft when validating then there are no errors', () => {
    const errors = validateSettingsDraft(VALID_DRAFT);

    expect(hasErrors(errors)).toBe(false);
  });

  it('given a minimum below the limit when validating then the minimum is rejected', () => {
    const draft = { ...VALID_DRAFT, refreshMinSeconds: String(SETTINGS_LIMITS.refreshMinSeconds - 1) };

    const errors = validateSettingsDraft(draft);

    expect(errors.refreshMinSeconds).toBe('refreshMinRange');
  });

  it('given a maximum above the limit when validating then the maximum is rejected', () => {
    const draft = { ...VALID_DRAFT, refreshMaxSeconds: String(SETTINGS_LIMITS.refreshMaxSeconds + 1) };

    const errors = validateSettingsDraft(draft);

    expect(errors.refreshMaxSeconds).toBe('refreshMaxRange');
  });

  it('given a minimum above the maximum when validating then the order is rejected', () => {
    const draft = { ...VALID_DRAFT, refreshMinSeconds: '900', refreshMaxSeconds: '300' };

    const errors = validateSettingsDraft(draft);

    expect(errors.refreshMaxSeconds).toBe('refreshOrder');
  });

  it('given equal minimum and maximum when validating then there are no errors', () => {
    const draft = { ...VALID_DRAFT, refreshMinSeconds: '300', refreshMaxSeconds: '300' };

    const errors = validateSettingsDraft(draft);

    expect(hasErrors(errors)).toBe(false);
  });

  it('given a non numeric minimum when validating then the minimum is rejected', () => {
    const draft = { ...VALID_DRAFT, refreshMinSeconds: '12.5' };

    const errors = validateSettingsDraft(draft);

    expect(errors.refreshMinSeconds).toBe('refreshMinRange');
  });

  it('given a retention outside the limits when validating then the retention is rejected', () => {
    const tooShort = validateSettingsDraft({ ...VALID_DRAFT, retentionHours: '0' });
    const tooLong = validateSettingsDraft({
      ...VALID_DRAFT,
      retentionHours: String(SETTINGS_LIMITS.retentionMaxHours + 1),
    });

    expect(tooShort.retentionHours).toBe('retentionRange');
    expect(tooLong.retentionHours).toBe('retentionRange');
  });

  it('given a retention at the upper limit when validating then it is accepted', () => {
    const errors = validateSettingsDraft({
      ...VALID_DRAFT,
      retentionHours: String(SETTINGS_LIMITS.retentionMaxHours),
    });

    expect(errors.retentionHours).toBeUndefined();
  });

  it('given an app screen without a view when validating then the view is required', () => {
    const errors = validateSettingsDraft({
      ...VALID_DRAFT,
      sleepScreen: { mode: 'app', appId: 'app-1', viewId: '' },
      nothingScheduledScreen: { mode: 'app', appId: '', viewId: '' },
    });

    expect(errors.sleepScreen).toBe('screenViewRequired');
    expect(errors.nothingScheduledScreen).toBe('screenViewRequired');
  });

  it('given an app screen with a view when validating then there is no screen error', () => {
    const errors = validateSettingsDraft({
      ...VALID_DRAFT,
      sleepScreen: { mode: 'app', appId: 'app-1', viewId: 'view-1' },
    });

    expect(errors.sleepScreen).toBeUndefined();
  });
});

describe('parseWholeNumber', () => {
  it('given digits with spaces when parsing then the number is returned', () => {
    const value = parseWholeNumber(' 42 ');

    expect(value).toBe(42);
  });

  it('given a negative number when parsing then nothing is returned', () => {
    const value = parseWholeNumber('-1');

    expect(value).toBeUndefined();
  });
});

describe('toDraft', () => {
  it('given settings without screens when converting then every value becomes text and the screens are default', () => {
    const draft = toDraft(STORED);

    expect(draft).toEqual(VALID_DRAFT);
  });

  it('given settings with a chosen view when converting then that screen is an app screen', () => {
    const draft = toDraft({ ...STORED, sleepScreenViewId: 'view-1' });

    expect(draft.sleepScreen).toEqual({ mode: 'app', appId: '', viewId: 'view-1' });
    expect(draft.nothingScheduledScreen).toEqual(DEFAULT_SCREEN);
  });
});

describe('toChange', () => {
  it('given a draft with app screens when converting then the view ids are carried over', () => {
    const change = toChange({
      ...VALID_DRAFT,
      retentionHours: '24',
      sleepScreen: { mode: 'app', appId: 'app-1', viewId: 'view-1' },
      nothingScheduledScreen: { mode: 'app', appId: 'app-2', viewId: 'view-2' },
    });

    const { timeZone: _serverTimeZone, ...storedChange } = STORED;
    expect(_serverTimeZone).toBe('Europe/Amsterdam');
    expect(change).toEqual({
      ...storedChange,
      retentionHours: 24,
      sleepScreenViewId: 'view-1',
      nothingScheduledScreenViewId: 'view-2',
      displayLanguage: 'en',
    });
  });

  it('given a default screen that still holds a view when converting then no view is sent', () => {
    const change = toChange({
      ...VALID_DRAFT,
      sleepScreen: { mode: 'default', appId: 'app-1', viewId: 'view-1' },
    });

    expect(change.sleepScreenViewId).toBeNull();
  });
});

describe('hasChanges', () => {
  it('given an untouched draft when comparing then there are no changes', () => {
    expect(hasChanges(toDraft(STORED), STORED)).toBe(false);
  });

  it('given another retention when comparing then there are changes', () => {
    expect(hasChanges({ ...VALID_DRAFT, retentionHours: '2' }, STORED)).toBe(true);
  });

  it('given a chosen view when comparing then there are changes', () => {
    const draft = { ...VALID_DRAFT, sleepScreen: { mode: 'app' as const, appId: 'a', viewId: 'view-1' } };

    expect(hasChanges(draft, STORED)).toBe(true);
  });

  it('given a switch to an app without a view when comparing then there are changes', () => {
    const draft = { ...VALID_DRAFT, nothingScheduledScreen: { mode: 'app' as const, appId: '', viewId: '' } };

    expect(hasChanges(draft, STORED)).toBe(true);
  });

  it('given a stored view switched back to default when comparing then there are changes', () => {
    const stored = { ...STORED, sleepScreenViewId: 'view-1' };

    expect(hasChanges({ ...toDraft(stored), sleepScreen: DEFAULT_SCREEN }, stored)).toBe(true);
  });

  it('given another display language when comparing then there are changes', () => {
    expect(hasChanges({ ...toDraft(STORED), displayLanguage: 'nl' }, STORED)).toBe(true);
  });

  it('given unreadable numbers when comparing then there are changes', () => {
    expect(hasChanges({ ...VALID_DRAFT, refreshMinSeconds: 'x' }, STORED)).toBe(true);
  });
});
