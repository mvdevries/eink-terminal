import {
  SETTINGS_LIMITS,
  SettingsDraft,
  hasErrors,
  parseWholeNumber,
  toDraft,
  validateSettingsDraft,
} from './settings-validation';

const VALID_DRAFT: SettingsDraft = {
  refreshMinSeconds: '60',
  refreshMaxSeconds: '3600',
  retentionDays: '7',
  idleMessage: 'Nothing scheduled',
  timeZone: 'Europe/Amsterdam',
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
    const tooShort = validateSettingsDraft({ ...VALID_DRAFT, retentionDays: '0' });
    const tooLong = validateSettingsDraft({
      ...VALID_DRAFT,
      retentionDays: String(SETTINGS_LIMITS.retentionMaxDays + 1),
    });

    expect(tooShort.retentionDays).toBe('retentionRange');
    expect(tooLong.retentionDays).toBe('retentionRange');
  });

  it('given a blank idle message when validating then the message is required', () => {
    const errors = validateSettingsDraft({ ...VALID_DRAFT, idleMessage: '   ' });

    expect(errors.idleMessage).toBe('idleMessageRequired');
  });

  it('given an idle message that is too long when validating then the length is rejected', () => {
    const idleMessage = 'a'.repeat(SETTINGS_LIMITS.idleMessageMaxLength + 1);

    const errors = validateSettingsDraft({ ...VALID_DRAFT, idleMessage });

    expect(errors.idleMessage).toBe('idleMessageLength');
  });

  it('given no time zone when validating then the time zone is required', () => {
    const errors = validateSettingsDraft({ ...VALID_DRAFT, timeZone: '' });

    expect(errors.timeZone).toBe('timeZoneRequired');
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
  it('given settings when converting then every value becomes text', () => {
    const draft = toDraft({
      refreshMinSeconds: 60,
      refreshMaxSeconds: 3600,
      retentionDays: 7,
      idleMessage: 'Nothing scheduled',
      timeZone: 'Europe/Amsterdam',
    });

    expect(draft).toEqual(VALID_DRAFT);
  });
});
