import { TestBed } from '@angular/core/testing';
import { App, AppPackage, AppSecrets } from '../../domain/apps/app';
import { failure, Result, success } from '../../domain/common/result';
import { JsonValue } from '../../domain/common/values';
import { AppRepository } from '../../domain/repositories/app-repository';
import { createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { AppDetailFeature } from './app-detail.feature';

function buildApp(overrides: Partial<App> = {}): App {
  return {
    id: 'app-1',
    slug: 'sample',
    name: 'Sample',
    version: '1.0.0',
    status: 'ok',
    lastError: null,
    views: [],
    files: ['app.json'],
    settingsSchema: [
      {
        key: 'city',
        label: 'City',
        type: 'string',
        required: true,
        default: null,
        options: null,
        min: null,
        max: null,
      },
    ],
    secretsSchema: [
      {
        key: 'token',
        label: 'Token',
        type: 'string',
        required: false,
        default: null,
        options: null,
        min: null,
        max: null,
      },
    ],
    settings: { city: 'Example' },
    secretKeysSet: [],
    source: { type: 'zip', originalFileName: 'sample.zip', importedAt: '2026-01-01T00:00:00Z' },
    usedIn: [],
    dataTtlSeconds: null,
    ...overrides,
  };
}

class FakeAppRepository extends AppRepository {
  app = buildApp();
  removeCalls = 0;
  secretCalls: AppSecrets[] = [];
  settingsCalls: JsonValue[] = [];
  uploadFails = false;

  list() {
    return Promise.resolve(success([]));
  }
  get(): Promise<Result<App>> {
    return Promise.resolve(success(this.app));
  }
  upload(appPackage: AppPackage) {
    if (this.uploadFails) {
      return Promise.resolve(failure({ kind: 'invalid' as const, code: 'app.manifest.unreadable' }));
    }
    this.app = buildApp({ version: appPackage.fileName });
    return Promise.resolve(success(this.app));
  }
  remove() {
    this.removeCalls += 1;
    return Promise.resolve(success(undefined));
  }
  updateSettings(_id: string, settings: JsonValue) {
    this.settingsCalls.push(settings);
    this.app = buildApp({ settings });
    return Promise.resolve(success(this.app));
  }
  storedSecrets: AppSecrets = {};
  getViewPreview() {
    return Promise.resolve(failure({ kind: 'notFound' as const, code: 'app.not_found' }));
  }

  getSecrets() {
    return Promise.resolve(success(this.storedSecrets));
  }
  updateSecrets(_id: string, secrets: AppSecrets) {
    this.secretCalls.push(secrets);
    this.storedSecrets = secrets;
    this.app = buildApp({ secretKeysSet: Object.keys(secrets) });
    return Promise.resolve(success(undefined));
  }
}

function zip(name: string, size = 4): AppPackage {
  return { fileName: name, content: new Blob([new Uint8Array(size)]) };
}

describe('AppDetailFeature', () => {
  let repository: FakeAppRepository;
  let feature: AppDetailFeature;
  let toasts: ToastsFeature;

  beforeEach(async () => {
    repository = new FakeAppRepository();
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(createTestDoubles()),
        { provide: AppRepository, useValue: repository },
      ],
    });
    feature = TestBed.inject(AppDetailFeature);
    toasts = TestBed.inject(ToastsFeature);
    await feature.load('app-1');
  });

  it('given an app when loaded then settings values are filled and secrets are empty', () => {
    expect(feature.settingValues()).toEqual({ city: 'Example' });
    expect(feature.secretValues()).toEqual({ token: '' });
  });

  it('given a failing load when loaded then the state is failed with the error', async () => {
    repository.get = () => Promise.resolve(failure({ kind: 'notFound' as const, code: 'missing' }));

    await feature.load('app-1');

    expect(feature.app().status).toBe('failed');
  });

  it('given an empty required setting when saving then nothing is sent and the error is shown', async () => {
    feature.setSettingValue('city', '');

    const saved = await feature.saveSettings();

    expect(saved).toBe(false);
    expect(repository.settingsCalls).toEqual([]);
    expect(feature.settingErrors()['city']?.key).toBe('apps.validation.required');
  });

  it('given valid settings when saving then they are sent and a toast is shown', async () => {
    feature.setSettingValue('city', 'Sample');

    const saved = await feature.saveSettings();

    expect(saved).toBe(true);
    expect(repository.settingsCalls).toEqual([{ city: 'Sample' }]);
    expect(toasts.toasts().at(-1)?.messageKey).toBe('apps.toasts.settingsSaved');
    expect(feature.saving()).toBe(false);
  });

  it('given a typed secret when saving then only that value is sent and it stays visible', async () => {
    feature.setSecretValue('token', 'sample-value');

    await feature.saveSecrets();

    expect(repository.secretCalls).toEqual([{ token: 'sample-value' }]);
    expect(feature.secretValues()).toEqual({ token: 'sample-value' });
    expect(feature.isSecretSet('token')).toBe(true);
  });

  it('given a stored secret when the app loads then its value is filled in', async () => {
    repository.storedSecrets = { token: 'stored-value' };

    await feature.load('app-1');

    expect(feature.secretValues()).toEqual({ token: 'stored-value' });
  });

  it('given a stored secret that is not changed when saving then nothing is sent', async () => {
    repository.storedSecrets = { token: 'stored-value' };
    await feature.load('app-1');

    const saved = await feature.saveSecrets();

    expect(saved).toBe(false);
    expect(repository.secretCalls).toEqual([]);
  });

  it('given no typed secret when saving then nothing is sent and nothing is marked set', async () => {
    const saved = await feature.saveSecrets();

    expect(saved).toBe(false);
    expect(repository.secretCalls).toEqual([]);
    expect(feature.isSecretSet('token')).toBe(false);
  });

  it('given a non-zip file when updating then no upload happens and the field shows the error', async () => {
    const updated = await feature.updatePackage(zip('notes.txt'));

    expect(updated).toBe(false);
    expect(feature.packageError()?.code).toBe('app.package.not_zip');
  });

  it('given an empty zip when updating then it is rejected', async () => {
    const updated = await feature.updatePackage(zip('app.zip', 0));

    expect(updated).toBe(false);
    expect(feature.packageError()?.code).toBe('app.package.empty');
  });

  it('given a valid zip when updating then the app is replaced in place', async () => {
    const updated = await feature.updatePackage(zip('2.0.0.zip'));

    expect(updated).toBe(true);
    expect(feature.uploading()).toBe(false);
    expect(toasts.toasts().at(-1)?.messageKey).toBe('apps.toasts.updated');
  });

  it('given a failing update when updating then the translated error code is shown as a toast', async () => {
    repository.uploadFails = true;

    await feature.updatePackage(zip('app.zip'));

    expect(feature.packageError()).toBeUndefined();
    expect(toasts.toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'apps.errors.manifestInvalid',
    });
  });

  it('given an app that is used when removing then deletion is blocked and the repository is not called', async () => {
    repository.app = buildApp({
      usedIn: [{ dayPlanId: 'p', dayPlanName: 'Plan', blockId: 'b', slideId: 's', viewKey: 'full' }],
    });
    await feature.load('app-1');

    const removed = await feature.remove();

    expect(feature.removalBlocked()).toBe(true);
    expect(removed).toBe(false);
    expect(repository.removeCalls).toBe(0);
    expect(toasts.toasts().at(-1)?.messageKey).toBe('apps.errors.appInUse');
  });

  it('given an unused app when removing then it is deleted', async () => {
    const removed = await feature.remove();

    expect(removed).toBe(true);
    expect(repository.removeCalls).toBe(1);
  });
});
