import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { of } from 'rxjs';
import { Result, failure, success } from '../../../domain/common/result';
import { SettingsRepository } from '../../../domain/repositories/settings-repository';
import { Settings, SettingsChange } from '../../../domain/settings/settings';
import { provideTestDoubles } from '../../../testing/testing.providers';
import { SettingsComponent } from './settings.component';

const SETTINGS: Settings = {
  refreshMinSeconds: 60,
  refreshMaxSeconds: 3600,
  retentionDays: 7,
  idleMessage: 'Nothing scheduled',
  timeZone: 'Europe/Amsterdam',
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
  let fixture: ComponentFixture<SettingsComponent>;

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(SettingsComponent);
    await settle();
  }

  async function settle(): Promise<void> {
    for (let round = 0; round < 3; round++) {
      fixture.detectChanges();
      await fixture.whenStable();
    }
  }

  function elementAt(selector: string): Element {
    const found = (fixture.nativeElement as HTMLElement).querySelector(selector);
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

  function formAt(selector: string): HTMLFormElement {
    return elementAt(selector) as HTMLFormElement;
  }

  async function type(selector: string, value: string): Promise<void> {
    const input = inputAt(selector);
    input.value = value;
    input.dispatchEvent(new Event('input'));
    await settle();
  }

  async function submit(): Promise<void> {
    formAt('form').dispatchEvent(new Event('submit', { cancelable: true }));
    await settle();
  }

  beforeEach(() => {
    repository = new FakeSettingsRepository();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideTransloco({
          config: { availableLangs: ['en'], defaultLang: 'en', prodMode: true },
          loader: KeyLoader,
        }),
        ...provideTestDoubles(),
        { provide: SettingsRepository, useValue: repository },
      ],
    });
  });

  it('given loaded settings when shown then the form holds the stored values', async () => {
    await render();

    expect(inputAt('#settings-refresh-min').value).toBe('60');
    expect(inputAt('#settings-refresh-max').value).toBe('3600');
    expect(inputAt('#settings-retention').value).toBe('7');
    expect(inputAt('#settings-idle-message').value).toBe('Nothing scheduled');
    expect(selectAt('#settings-time-zone').value).toBe('Europe/Amsterdam');
    expect(inputAt('#settings-base-url').value).toBe('https://eink.example.test');
  });

  it('given a failing load when shown then an error with a retry is shown', async () => {
    repository.getResult = failure({ kind: 'unavailable', code: 'unavailable' });

    await render();

    expect((fixture.nativeElement as HTMLElement).textContent).toContain('settings.page.loadFailed');
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('settings.page.retry');
  });

  it('given a minimum above the maximum when saving then the order error shows and nothing is saved', async () => {
    await render();
    await type('#settings-refresh-min', '900');
    await type('#settings-refresh-max', '300');

    await submit();

    expect((fixture.nativeElement as HTMLElement).textContent).toContain('settings.validation.refreshOrder');
    expect(inputAt('#settings-refresh-max').getAttribute('aria-invalid')).toBe('true');
    expect(repository.updates).toEqual([]);
  });

  it('given no save attempt yet when an invalid value is typed then no error shows', async () => {
    await render();

    await type('#settings-retention', '0');

    expect((fixture.nativeElement as HTMLElement).textContent).not.toContain('settings.validation.');
  });

  it('given valid values when saving then the parsed change is sent', async () => {
    await render();
    await type('#settings-refresh-min', '120');
    await type('#settings-retention', '14');
    await type('#settings-idle-message', '  Quiet  ');

    await submit();

    expect(repository.updates).toEqual([
      {
        refreshMinSeconds: 120,
        refreshMaxSeconds: 3600,
        retentionDays: 14,
        idleMessage: 'Quiet',
        timeZone: 'Europe/Amsterdam',
      },
    ]);
  });
});
