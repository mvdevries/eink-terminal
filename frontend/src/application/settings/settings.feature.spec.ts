import { TestBed } from '@angular/core/testing';
import { Result, failure, success } from '../../domain/common/result';
import { SettingsRepository } from '../../domain/repositories/settings-repository';
import { Settings, SettingsChange } from '../../domain/settings/settings';
import { provideTestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { SettingsFeature } from './settings.feature';

const SETTINGS: Settings = {
  refreshMinSeconds: 60,
  refreshMaxSeconds: 3600,
  retentionHours: 1,
  timeZone: 'Europe/Amsterdam',
  sleepScreenViewId: null,
  nothingScheduledScreenViewId: null,
  displayLanguage: 'en',
  baseUrl: 'https://eink.example.test',
};

const CHANGE: SettingsChange = {
  refreshMinSeconds: 120,
  refreshMaxSeconds: 1800,
  retentionHours: 24,
  sleepScreenViewId: 'view-1',
  nothingScheduledScreenViewId: null,
  displayLanguage: 'en',
};

class FakeSettingsRepository extends SettingsRepository {
  getResult: Result<Settings> = success(SETTINGS);
  updateResult: Result<Settings> = success({ ...SETTINGS, ...CHANGE });
  updates: SettingsChange[] = [];

  get(): Promise<Result<Settings>> {
    return Promise.resolve(this.getResult);
  }

  update(change: SettingsChange): Promise<Result<Settings>> {
    this.updates.push(change);
    return Promise.resolve(this.updateResult);
  }
}

describe('SettingsFeature', () => {
  let repository: FakeSettingsRepository;
  let feature: SettingsFeature;
  let toasts: ToastsFeature;

  beforeEach(() => {
    repository = new FakeSettingsRepository();
    TestBed.configureTestingModule({
      providers: [...provideTestDoubles(), { provide: SettingsRepository, useValue: repository }],
    });
    feature = TestBed.inject(SettingsFeature);
    toasts = TestBed.inject(ToastsFeature);
  });

  it('given a reachable server when loading then the settings are loaded', async () => {
    await feature.load();

    expect(feature.settings()).toEqual({ status: 'loaded', value: SETTINGS });
  });

  it('given an unreachable server when loading then the load fails with the error', async () => {
    repository.getResult = failure({ kind: 'unavailable', code: 'unavailable' });

    await feature.load();

    expect(feature.settings()).toEqual({
      status: 'failed',
      error: { kind: 'unavailable', code: 'unavailable' },
    });
  });

  it('given a valid change when saving then the settings are replaced and a success toast is shown', async () => {
    await feature.load();

    const saved = await feature.save(CHANGE);

    expect(saved).toBe(true);
    expect(feature.settings()).toEqual({ status: 'loaded', value: { ...SETTINGS, ...CHANGE } });
    expect(toasts.toasts().map((toast) => [toast.kind, toast.messageKey])).toEqual([
      ['success', 'settings.toasts.saved'],
    ]);
    expect(feature.saving()).toBe(false);
  });

  it('given a missing view when saving then the settings stay and the view error is shown', async () => {
    await feature.load();
    repository.updateResult = failure({ kind: 'invalid', code: 'system_settings.view_not_found' });

    const saved = await feature.save(CHANGE);

    expect(saved).toBe(false);
    expect(toasts.toasts().map((toast) => [toast.kind, toast.messageKey])).toEqual([
      ['error', 'settings.errors.viewNotFound'],
    ]);
  });

  it('given a rejected change when saving then the old settings stay and an error toast names the error', async () => {
    await feature.load();
    repository.updateResult = failure({ kind: 'invalid', code: 'refresh_order' });

    const saved = await feature.save(CHANGE);

    expect(saved).toBe(false);
    expect(feature.settings()).toEqual({ status: 'loaded', value: SETTINGS });
    expect(toasts.toasts().map((toast) => [toast.kind, toast.messageKey])).toEqual([
      ['error', 'errors.invalid'],
    ]);
  });
});
