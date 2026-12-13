import { describe, expect, it } from 'vitest';
import { MgmtError } from '../../domain/common/mgmt-error';
import { appErrorKey } from './app-errors';

function invalid(code: string): MgmtError {
  return { kind: 'invalid', code };
}

describe('appErrorKey', () => {
  it('maps a missing manifest to its own key', () => {
    expect(appErrorKey(invalid('app.manifest.missing'))).toBe('apps.errors.manifestMissing');
  });

  it('maps an invalid manifest to a distinct key', () => {
    expect(appErrorKey(invalid('app.manifest.field_missing'))).toBe('apps.errors.manifestInvalid');
  });

  it('maps a too many entries package to its own key', () => {
    expect(appErrorKey(invalid('app.package.too_many_entries'))).toBe('apps.errors.tooManyEntries');
  });

  it('maps an unknown app code to the app-specific unknown key', () => {
    expect(appErrorKey(invalid('app.package.weird'))).toBe('apps.errors.unknown');
  });

  it('falls back to a generic key when there is no app context', () => {
    expect(appErrorKey({ kind: 'unexpected', code: 'server.boom' })).toBe('errors.unexpected');
  });
});
