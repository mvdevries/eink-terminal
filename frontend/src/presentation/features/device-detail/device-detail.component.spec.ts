import { ToastsFeature } from '../../../application/toasts/toasts.feature';
import { Injectable } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { Translation, TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { Observable, of } from 'rxjs';
import {
  FakeDeviceRepository,
  UNAVAILABLE,
  aDevice,
  aDisplay,
  aLog,
  repositoryProviders,
  stubObjectUrls,
} from '../../../application/devices/device-test-support';
import { failure, success } from '../../../domain/common/result';
import { createTestDoubles, provideTestDoubles } from '../../../testing/testing.providers';
import { DeviceDetailComponent } from './device-detail.component';

@Injectable()
class EmptyTranslationLoader implements TranslocoLoader {
  getTranslation(): Observable<Translation> {
    return of({});
  }
}

describe('DeviceDetailComponent', () => {
  let repository: FakeDeviceRepository;
  let fixture: ComponentFixture<DeviceDetailComponent>;
  let element: HTMLElement;

  async function settle(): Promise<void> {
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  async function render(id: string): Promise<void> {
    fixture = TestBed.createComponent(DeviceDetailComponent);
    fixture.componentRef.setInput('id', id);
    element = fixture.nativeElement as HTMLElement;
    await settle();
  }

  function buttonWithText(text: string): HTMLButtonElement {
    const buttons = Array.from(element.querySelectorAll('button'));
    const found = buttons.find((button) => button.textContent.includes(text));
    if (found === undefined) {
      throw new Error(`No button with text ${text}`);
    }
    return found;
  }

  beforeEach(() => {
    stubObjectUrls();
    repository = new FakeDeviceRepository();
    repository.devices = [aDevice({ id: 'd1', name: 'Kitchen', model: 'test-model' })];
    repository.logs = [
      aLog({ id: 'l1', level: 'info', message: 'first line', timestamp: '2026-01-01T10:00:00.000Z' }),
      aLog({ id: 'l2', level: 'error', message: 'second line', timestamp: '2026-01-01T11:00:00.000Z' }),
    ];
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideTransloco({
          config: { availableLangs: ['en'], defaultLang: 'en' },
          loader: EmptyTranslationLoader,
        }),
        ...provideTestDoubles(createTestDoubles()),
        ...repositoryProviders(repository),
      ],
    });
  });

  it('given a known device when rendered then name, model and status show', async () => {
    await render('d1');

    expect(element.querySelector('h1')?.textContent).toContain('Kitchen');
    expect(element.textContent).toContain('test-model');
    expect(element.querySelector('eink-pill')).not.toBeNull();
  });

  it('given a sleeping display when rendered then the sleep state shows', async () => {
    repository.display = success(aDisplay({ kind: 'sleeping', sleepUntil: '2026-01-01T07:00:00.000Z' }));

    await render('d1');

    expect(element.querySelector('.state')?.textContent).toContain('devices.state.sleepingUntil');
  });

  it('given nothing scheduled when rendered then that state shows', async () => {
    repository.display = success(aDisplay({ kind: 'nothingScheduled' }));

    await render('d1');

    expect(element.querySelector('.state')?.textContent).toContain('devices.state.nothingScheduled');
  });

  it('given a display with content when rendered then no state shows', async () => {
    await render('d1');

    expect(element.querySelector('.state')).toBeNull();
  });

  it('given a known device when rendered then the button cycle section shows', async () => {
    await render('d1');

    expect(element.querySelector('eink-quick-cycle-section')).not.toBeNull();
    expect(element.querySelector('#quick-cycle-timeout')).not.toBeNull();
  });

  it('given a known device when rendered then the logs sit in the left column below the preview', async () => {
    await render('d1');

    const [left, right] = Array.from(element.querySelectorAll('.two-columns > .column'));
    expect(left?.querySelector('#log-level')).toBeTruthy();
    expect(right?.querySelector('#log-level')).toBeNull();
  });

  it('given a known device when rendered then the logs show newest first', async () => {
    await render('d1');

    const rows = Array.from(element.querySelectorAll('tbody tr')).map((row) => row.textContent);
    expect(rows[0]).toContain('second line');
    expect(rows[1]).toContain('first line');
  });

  it('given a chosen log level when filtered then only matching lines show', async () => {
    await render('d1');
    const select = element.querySelector<HTMLSelectElement>('#log-level')!;

    select.value = 'info';
    select.dispatchEvent(new Event('change'));
    await settle();

    const rows = element.querySelectorAll('tbody tr');
    expect(rows).toHaveLength(1);
    expect(rows[0]?.textContent).toContain('first line');
  });

  it('given a level without lines when filtered then the empty text shows', async () => {
    await render('d1');
    const select = element.querySelector<HTMLSelectElement>('#log-level')!;

    select.value = 'warn';
    select.dispatchEvent(new Event('change'));
    await settle();

    expect(element.textContent).toContain('devices.detail.logs.empty');
  });

  it('given failing logs when rendered then the log error shows but the device still shows', async () => {
    repository.logsResult = failure(UNAVAILABLE);

    await render('d1');

    expect(element.textContent).toContain('devices.detail.logs.failed');
    expect(element.querySelector('h1')?.textContent).toContain('Kitchen');
  });

  it('given an unknown device when rendered then the not found state shows', async () => {
    await render('missing');

    expect(element.textContent).toContain('devices.detail.notFound.heading');
  });

  it('given a failing device when rendered then a calm failure text, a retry and an error toast show', async () => {
    repository.getResult = failure(UNAVAILABLE);

    await render('d1');

    expect(element.textContent).toContain('errors.loadFailed');
    expect(element.textContent).toContain('devices.detail.retry');
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.unavailable',
    });
  });

  it('given an edited name when renamed then the repository receives the new name', async () => {
    await render('d1');
    const input = element.querySelector<HTMLInputElement>('#device-name')!;

    input.value = 'Office';
    input.dispatchEvent(new Event('input'));
    buttonWithText('devices.detail.rename').click();
    await settle();

    expect(repository.renamed).toEqual([{ id: 'd1', name: 'Office' }]);
  });

  it('given an empty name when renamed then the validation message shows and nothing is sent', async () => {
    await render('d1');
    const input = element.querySelector<HTMLInputElement>('#device-name')!;

    input.value = '';
    input.dispatchEvent(new Event('input'));
    buttonWithText('devices.detail.rename').click();
    await settle();

    expect(repository.renamed).toEqual([]);
    expect(element.textContent).toContain('devices.detail.renameRequired');
  });

  it('given a delete request when not yet confirmed then nothing is removed', async () => {
    await render('d1');

    buttonWithText('devices.detail.delete.action').click();
    await settle();

    expect(element.textContent).toContain('devices.detail.delete.heading');
    expect(repository.removed).toEqual([]);
  });

  it('given a cancelled delete when cancelled then the confirmation closes', async () => {
    await render('d1');
    buttonWithText('devices.detail.delete.action').click();
    await settle();

    buttonWithText('devices.detail.delete.cancel').click();
    await settle();

    expect(element.textContent).not.toContain('devices.detail.delete.heading');
  });

  it('given a confirmed delete when confirmed then the device is removed and the overview opens', async () => {
    await render('d1');
    const router = TestBed.inject(Router);
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    buttonWithText('devices.detail.delete.action').click();
    await settle();

    buttonWithText('devices.detail.delete.confirm').click();
    await settle();

    expect(repository.removed).toEqual(['d1']);
    expect(navigate).toHaveBeenCalledWith(['/overview']);
  });
});
