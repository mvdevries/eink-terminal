import { ToastsFeature } from '../../../application/toasts/toasts.feature';
import { Injectable } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Translation, TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { Observable, of } from 'rxjs';
import { failure, success } from '../../../domain/common/result';
import {
  FakeDeviceRepository,
  UNAVAILABLE,
  aDevice,
  aDisplay,
  repositoryProviders,
  stubObjectUrls,
} from '../../../application/devices/device-test-support';
import { provideTestDoubles } from '../../../testing/testing.providers';
import { OverviewComponent } from './overview.component';

@Injectable()
class EmptyTranslationLoader implements TranslocoLoader {
  getTranslation(): Observable<Translation> {
    return of({});
  }
}

describe('OverviewComponent', () => {
  let repository: FakeDeviceRepository;
  let fixture: ComponentFixture<OverviewComponent>;

  async function render(): Promise<HTMLElement> {
    fixture = TestBed.createComponent(OverviewComponent);
    await fixture.whenStable();
    fixture.detectChanges();
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(() => {
    stubObjectUrls();
    repository = new FakeDeviceRepository();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideTransloco({
          config: { availableLangs: ['en'], defaultLang: 'en' },
          loader: EmptyTranslationLoader,
        }),
        ...provideTestDoubles(),
        ...repositoryProviders(repository),
      ],
    });
  });

  it('given no devices when rendered then the empty state offers pairing', async () => {
    repository.devices = [];

    const element = await render();

    expect(element.textContent).toContain('devices.overview.empty.heading');
    expect(element.querySelector('a[href="/device/pair"]')).not.toBeNull();
  });

  it('given a failing list when rendered then a calm failure text, a retry button and an error toast show', async () => {
    repository.listResult = failure(UNAVAILABLE);

    const element = await render();

    expect(element.textContent).toContain('errors.loadFailed');
    expect(element.textContent).toContain('devices.overview.retry');
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.unavailable',
    });
  });

  it('given a failing list when retried and the list recovers then the devices show', async () => {
    repository.listResult = failure(UNAVAILABLE);
    const element = await render();
    repository.listResult = undefined;
    repository.devices = [aDevice({ id: 'a', name: 'Living room' })];

    element.querySelector<HTMLButtonElement>('eink-button button')?.click();
    await fixture.whenStable();
    fixture.detectChanges();

    expect(element.textContent).toContain('Living room');
  });

  it('given a claimed device when rendered then its name, status and preview show', async () => {
    repository.devices = [aDevice({ id: 'a', name: 'Living room' })];

    const element = await render();

    expect(element.querySelector('eink-section h2')?.textContent).toContain('Living room');
    expect(element.querySelector('eink-pill')?.textContent).toContain('devices.health.');
    expect(element.querySelector('eink-device-preview .preview')?.getAttribute('data-empty')).toBeNull();
  });

  it('given a claimed device when rendered then the whole tile links to its detail screen', async () => {
    repository.devices = [aDevice({ id: 'device-a', name: 'Living room' })];

    const element = await render();

    const link = element.querySelector('article.clickable a.clickable-target');
    expect(link?.getAttribute('href')).toBe('/device/device-a');
    expect(link?.textContent).toContain('Living room');
  });

  it('given a device without a render when rendered then the preview is empty', async () => {
    repository.devices = [aDevice({ id: 'a' })];
    repository.display = failure(UNAVAILABLE);

    const element = await render();

    expect(element.querySelector('eink-device-preview .preview')?.getAttribute('data-empty')).toBe('true');
  });

  it('given pending devices when rendered then a notice links to pairing', async () => {
    repository.devices = [aDevice({ id: 'a' }), aDevice({ id: 'p', name: null, pairingStatus: 'pending' })];

    const element = await render();

    expect(element.textContent).toContain('devices.overview.pendingNotice');
  });

  it('given several claimed devices when rendered then they are sorted by name', async () => {
    repository.devices = [aDevice({ id: 'z', name: 'Zed' }), aDevice({ id: 'a', name: 'Alpha' })];

    const element = await render();

    const headings = Array.from(element.querySelectorAll('eink-section h2')).map((node) =>
      node.textContent.trim(),
    );
    expect(headings).toEqual(['Alpha', 'Zed']);
  });

  it('given claimed devices when rendered then they tile as cards without a view toggle', async () => {
    repository.devices = [aDevice({ id: 'a', name: 'Living room' })];

    const element = await render();

    expect(element.querySelector('.card-grid article')).not.toBeNull();
    expect(element.querySelector('eink-table')).toBeNull();
    expect(element.querySelector('input[type="radio"]')).toBeNull();
  });

  it('given a claimed device when rendered then the refresh uses the short label and value', async () => {
    repository.devices = [aDevice({ id: 'a', refreshRateSeconds: 600 })];

    const element = await render();

    expect(element.textContent).toContain('devices.overview.refresh');
    expect(element.textContent).not.toContain('devices.overview.nextRefresh');
    expect(element.textContent).toMatch(/devices\.time\.(minutes|hours|due)/);
    expect(element.textContent).not.toContain('devices.time.inMinutes');
    expect(element.textContent).not.toContain('devices.time.inHours');
  });

  it('given a sleeping device when rendered then the sleep state shows', async () => {
    repository.devices = [aDevice({ id: 'a' })];
    repository.display = success(aDisplay({ kind: 'sleeping', sleepUntil: '2026-01-01T07:00:00.000Z' }));

    const element = await render();

    expect(element.querySelector('.state')?.textContent).toContain('devices.state.sleepingUntil');
  });

  it('given nothing scheduled when rendered then that state shows', async () => {
    repository.devices = [aDevice({ id: 'a' })];
    repository.display = success(aDisplay({ kind: 'nothingScheduled' }));

    const element = await render();

    expect(element.querySelector('.state')?.textContent).toContain('devices.state.nothingScheduled');
  });

  it('given a device with content when rendered then no state shows', async () => {
    repository.devices = [aDevice({ id: 'a' })];

    const element = await render();

    expect(element.querySelector('.state')).toBeNull();
  });
});
