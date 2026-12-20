import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { of } from 'rxjs';
import { FakeApiTokenRepository } from '../../../application/api-tokens/fake-api-token-repository';
import { FakeAuthRepository } from '../../../application/auth/fake-auth-repository';
import {
  FakeCatalogAppRepository,
  aCatalogApp,
  aCatalogView,
} from '../../../application/quick-cycle/quick-cycle-test-support';
import { Result, failure, success } from '../../../domain/common/result';
import { ApiTokenRepository } from '../../../domain/repositories/api-token-repository';
import { AppRepository } from '../../../domain/repositories/app-repository';
import { AuthRepository } from '../../../domain/repositories/auth-repository';
import { SettingsRepository } from '../../../domain/repositories/settings-repository';
import { Settings, SettingsChange } from '../../../domain/settings/settings';
import { provideTestDoubles } from '../../../testing/testing.providers';
import { SettingsComponent } from './settings.component';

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

class KeyLoader implements TranslocoLoader {
  getTranslation(): ReturnType<TranslocoLoader['getTranslation']> {
    return of({});
  }
}

class FakeSettingsRepository extends SettingsRepository {
  getResult: Result<Settings> = success(SETTINGS);
  updates: SettingsChange[] = [];

  get(): Promise<Result<Settings>> {
    return Promise.resolve(this.getResult);
  }

  update(change: SettingsChange): Promise<Result<Settings>> {
    this.updates.push(change);
    return Promise.resolve(success({ ...SETTINGS, ...change }));
  }
}

describe('SettingsComponent', () => {
  let repository: FakeSettingsRepository;
  let apps: FakeCatalogAppRepository;
  let fixture: ComponentFixture<SettingsComponent>;

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(SettingsComponent);
    await settle();
  }

  async function settle(): Promise<void> {
    for (let round = 0; round < 5; round++) {
      fixture.detectChanges();
      await fixture.whenStable();
    }
  }

  function root(): HTMLElement {
    return fixture.nativeElement as HTMLElement;
  }

  function elementAt(selector: string): Element {
    const found = root().querySelector(selector);
    if (found === null) {
      throw new Error(`Missing element ${selector}`);
    }
    return found;
  }

  function inputAt(selector: string): HTMLInputElement {
    return elementAt(selector) as HTMLInputElement;
  }

  function selectAt(selector: string): HTMLSelectElement {
    return elementAt(selector) as HTMLSelectElement;
  }

  async function type(selector: string, value: string): Promise<void> {
    const input = inputAt(selector);
    input.value = value;
    input.dispatchEvent(new Event('input'));
    await settle();
  }

  async function choose(selector: string, value: string): Promise<void> {
    const select = selectAt(selector);
    select.value = value;
    select.dispatchEvent(new Event('change'));
    await settle();
  }

  async function submit(): Promise<void> {
    (elementAt('form') as HTMLFormElement).dispatchEvent(new Event('submit', { cancelable: true }));
    await settle();
  }

  function saveButton(): HTMLButtonElement {
    return elementAt('[einkPageActions] eink-button button') as HTMLButtonElement;
  }

  beforeEach(() => {
    repository = new FakeSettingsRepository();
    apps = new FakeCatalogAppRepository();
    apps.apps = [
      aCatalogApp('app-1', 'Clock', [aCatalogView('view-1', 'Big clock'), aCatalogView('view-2', 'Small')]),
      aCatalogApp('app-2', 'Weather', [aCatalogView('view-3', 'Forecast')]),
    ];
    TestBed.configureTestingModule({
      providers: [
        provideTransloco({
          config: { availableLangs: ['en'], defaultLang: 'en', prodMode: true },
          loader: KeyLoader,
        }),
        ...provideTestDoubles(),
        { provide: SettingsRepository, useValue: repository },
        { provide: AppRepository, useValue: apps },
        { provide: AuthRepository, useValue: new FakeAuthRepository() },
        { provide: ApiTokenRepository, useValue: new FakeApiTokenRepository() },
      ],
    });
  });

  it('given loaded settings when shown then the form holds the stored values', async () => {
    await render();

    expect(inputAt('#settings-refresh-min').value).toBe('60');
    expect(inputAt('#settings-refresh-max').value).toBe('3600');
    expect(inputAt('#settings-retention').value).toBe('1');
    expect(selectAt('#settings-time-zone').value).toBe('Europe/Amsterdam');
    expect(selectAt('#settings-sleep-screen-mode').value).toBe('default');
    expect(selectAt('#settings-nothing-scheduled-screen-mode').value).toBe('default');
    expect(inputAt('#settings-base-url').value).toBe('https://eink.example.test');
  });

  it('given a stored sleep view when shown then the sleep screen shows its app and view', async () => {
    repository.getResult = success({ ...SETTINGS, sleepScreenViewId: 'view-3' });

    await render();

    expect(selectAt('#settings-sleep-screen-mode').value).toBe('app');
    expect(selectAt('#settings-sleep-screen-app').value).toBe('app-2');
    expect(selectAt('#settings-sleep-screen-view').value).toBe('view-3');
    expect(root().querySelector('#settings-nothing-scheduled-screen-app')).toBeNull();
  });

  it('given the settings page when shown then the password and API token sections are on it', async () => {
    await render();

    expect(root().querySelector('eink-password-section')).not.toBeNull();
    expect(root().querySelector('eink-api-tokens-section')).not.toBeNull();
  });

  it('given the settings page when shown then profile and password stack on the left and API tokens sit on the right', async () => {
    await render();

    const profileColumn = root().querySelector('eink-profile-section')?.closest('.column');
    const passwordColumn = root().querySelector('eink-password-section')?.closest('.column');
    const tokensColumn = root().querySelector('eink-api-tokens-section')?.closest('.column');
    expect(profileColumn).toBeTruthy();
    expect(passwordColumn).toBe(profileColumn);
    expect(tokensColumn).toBeTruthy();
    expect(tokensColumn).not.toBe(profileColumn);
    expect(tokensColumn?.parentElement).toBe(profileColumn?.parentElement);
  });

  it('given a failing load when shown then an error with a retry is shown', async () => {
    repository.getResult = failure({ kind: 'unavailable', code: 'unavailable' });

    await render();

    expect(root().textContent).toContain('settings.page.loadFailed');
    expect(root().textContent).toContain('settings.page.retry');
  });

  it('given nothing changed when shown then the save button is disabled', async () => {
    await render();

    expect(saveButton().disabled).toBe(true);
  });

  it('given a changed value when shown then the save button is enabled', async () => {
    await render();

    await type('#settings-retention', '24');

    expect(saveButton().disabled).toBe(false);
  });

  it('given a changed value when the save button in the action bar is pressed then the change is saved', async () => {
    await render();
    const input = elementAt('#settings-refresh-min') as HTMLInputElement;
    input.value = '120';
    input.dispatchEvent(new Event('input'));
    await settle();

    saveButton().click();
    await settle();

    expect(repository.updates).toHaveLength(1);
  });

  it('given a minimum above the maximum when saving then the order error shows and nothing is saved', async () => {
    await render();
    await type('#settings-refresh-min', '900');
    await type('#settings-refresh-max', '300');

    await submit();

    expect(root().textContent).toContain('settings.validation.refreshOrder');
    expect(inputAt('#settings-refresh-max').getAttribute('aria-invalid')).toBe('true');
    expect(repository.updates).toEqual([]);
  });

  it('given no save attempt yet when an invalid value is typed then no error shows', async () => {
    await render();

    await type('#settings-retention', '0');

    expect(root().textContent).not.toContain('settings.validation.');
  });

  it('given a retention above the maximum when saving then the retention error shows', async () => {
    await render();
    await type('#settings-retention', '721');

    await submit();

    expect(root().textContent).toContain('settings.validation.retentionRange');
    expect(repository.updates).toEqual([]);
  });

  it('given valid values when saving then the parsed change is sent', async () => {
    await render();
    await type('#settings-refresh-min', '120');
    await type('#settings-retention', '24');

    await submit();

    expect(repository.updates).toEqual([
      {
        refreshMinSeconds: 120,
        refreshMaxSeconds: 3600,
        retentionHours: 24,
        sleepScreenViewId: null,
        nothingScheduledScreenViewId: null,
        displayLanguage: 'en',
      },
    ]);
  });

  it('given an app view chosen for the sleep screen when saving then its view id is sent', async () => {
    await render();
    await choose('#settings-sleep-screen-mode', 'app');
    await choose('#settings-sleep-screen-app', 'app-1');
    await choose('#settings-sleep-screen-view', 'view-2');

    await submit();

    expect(repository.updates.at(-1)).toMatchObject({
      sleepScreenViewId: 'view-2',
      nothingScheduledScreenViewId: null,
      displayLanguage: 'en',
    });
  });

  it('given an app view chosen for nothing scheduled when saving then its view id is sent', async () => {
    await render();
    await choose('#settings-nothing-scheduled-screen-mode', 'app');
    await choose('#settings-nothing-scheduled-screen-app', 'app-2');

    await submit();

    expect(repository.updates.at(-1)).toMatchObject({
      sleepScreenViewId: null,
      nothingScheduledScreenViewId: 'view-3',
      displayLanguage: 'en',
    });
  });

  it('given a stored view switched back to the default screen when saving then no view is sent', async () => {
    repository.getResult = success({ ...SETTINGS, sleepScreenViewId: 'view-1' });
    await render();
    await choose('#settings-sleep-screen-mode', 'default');

    await submit();

    expect(repository.updates.at(-1)).toMatchObject({ sleepScreenViewId: null });
  });

  it('given an app screen without a view when saving then the view error shows and nothing is saved', async () => {
    await render();
    await choose('#settings-sleep-screen-mode', 'app');

    await submit();

    expect(root().textContent).toContain('settings.validation.screenViewRequired');
    expect(selectAt('#settings-sleep-screen-view').getAttribute('aria-invalid')).toBe('true');
    expect(repository.updates).toEqual([]);
  });

  it('given dutch chosen as display language when saving then the language is sent', async () => {
    await render();
    await choose('#settings-display-language', 'nl');

    await submit();

    expect(repository.updates.at(-1)).toMatchObject({ displayLanguage: 'nl' });
  });
});
