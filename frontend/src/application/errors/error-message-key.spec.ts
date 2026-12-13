import { MgmtError, MgmtErrorKind } from '../../domain/common/mgmt-error';
import { errorKindMessageKey, errorMessageKey, hasErrorCode } from './error-message-key';

function errorOf(kind: MgmtErrorKind, code: string): MgmtError {
  return { kind, code };
}

describe('errorMessageKey', () => {
  it('given a missing schedule when mapped then the key names the missing schedule', () => {
    const key = errorMessageKey(errorOf('notFound', 'schedule.not_found'));

    expect(key).toBe('scheduling.errors.schedule_not_found');
  });

  it('given a scheduling code when mapped then the scheduling key is used', () => {
    const key = errorMessageKey(errorOf('conflict', 'block.overlaps'));

    expect(key).toBe('scheduling.errors.block_overlap');
  });

  it('given a missing day plan when mapped then the day plan key is used', () => {
    const key = errorMessageKey(errorOf('notFound', 'day_plan.not_found'));

    expect(key).toBe('scheduling.errors.day_plan_not_found');
  });

  it('given a missing manifest when mapped then the app key is used', () => {
    const key = errorMessageKey(errorOf('invalid', 'app.manifest.missing'));

    expect(key).toBe('apps.errors.manifestMissing');
  });

  it('given an unknown app code when mapped then the app fallback key is used', () => {
    const key = errorMessageKey(errorOf('invalid', 'app.package.something_new'));

    expect(key).toBe('apps.errors.unknown');
  });

  it('given a device code when mapped then the device key is used', () => {
    const key = errorMessageKey(errorOf('conflict', 'device.already_claimed'));

    expect(key).toBe('devices.errors.alreadyClaimed');
  });

  it.each([
    ['quick_cycle.too_many_views', 'devices.quickCycle.errors.tooManyViews'],
    ['quick_cycle.duplicate_views', 'devices.quickCycle.errors.duplicateViews'],
    ['quick_cycle.timeout_out_of_range', 'devices.quickCycle.errors.timeoutOutOfRange'],
    ['quick_cycle.view_not_found', 'devices.quickCycle.errors.viewNotFound'],
  ])('given the quick-cycle code %s when mapped then the key %s is used', (code, expected) => {
    const key = errorMessageKey(errorOf('invalid', code));

    expect(key).toBe(expected);
  });

  it('given a render code when mapped then the rendering key is used', () => {
    const key = errorMessageKey(errorOf('invalid', 'render.system_view_unavailable'));

    expect(key).toBe('rendering.errors.systemViewUnavailable');
  });

  it('given a settings code when mapped then the settings key is used', () => {
    const key = errorMessageKey(errorOf('invalid', 'system_settings.time_zone_invalid'));

    expect(key).toBe('settings.errors.timeZoneInvalid');
  });

  it('given an auth code when mapped then the auth key is used', () => {
    const key = errorMessageKey(errorOf('conflict', 'auth.setup.already_completed'));

    expect(key).toBe('auth.errors.setupAlreadyCompleted');
  });

  it.each<[MgmtErrorKind, string]>([
    ['invalid', 'errors.invalid'],
    ['unauthorized', 'errors.unauthorized'],
    ['forbidden', 'errors.forbidden'],
    ['notFound', 'errors.notFound'],
    ['conflict', 'errors.conflict'],
    ['notImplemented', 'errors.notImplemented'],
    ['unavailable', 'errors.unavailable'],
    ['unexpected', 'errors.unexpected'],
  ])('given an unknown code of kind %s when mapped then the generic key %s is used', (kind, expected) => {
    const key = errorMessageKey(errorOf(kind, 'http_000'));

    expect(key).toBe(expected);
  });
});

describe('errorKindMessageKey', () => {
  it('given the server is unreachable when mapped then the unavailable key is returned', () => {
    const key = errorKindMessageKey('unavailable');

    expect(key).toBe('errors.unavailable');
  });
});

describe('hasErrorCode', () => {
  it('given an error with one of the codes when checked then it matches', () => {
    const matches = hasErrorCode(errorOf('invalid', 'device.name_required'), 'device.name_required');

    expect(matches).toBe(true);
  });

  it('given no error when checked then it does not match', () => {
    const matches = hasErrorCode(undefined, 'device.name_required');

    expect(matches).toBe(false);
  });
});
