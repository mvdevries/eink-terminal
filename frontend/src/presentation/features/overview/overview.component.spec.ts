import { Injectable } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Translation, TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { Observable, of } from 'rxjs';
import { failure } from '../../../domain/common/result';
import {
  FakeDeviceRepository,
  UNAVAILABLE,
  aDevice,
  repositoryProviders,
  stubObjectUrls,
} from '../../../application/devices/device-test-support';
import { createTestDoubles, provideTestDoubles, TestDoubles } from '../../../testing/testing.providers';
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
  let doubles: TestDoubles;

  async function render(): Promise<HTMLElement> {
    fixture = TestBed.createComponent(OverviewComponent);
    await fixture.whenStable();
    fixture.detectChanges();
    return fixture.nativeElement as HTMLElement;
  }

  beforeEach(() => {
    stubObjectUrls();
    repository = new FakeDeviceRepository();
    doubles = createTestDoubles();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideTransloco({
          config: { availableLangs: ['en'], defaultLang: 'en' },
          loader: EmptyTranslationLoader,
        }),
        ...provideTestDoubles(doubles),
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

  it('given a failing list when rendered then the error and a retry button show', async () => {
    repository.listResult = failure(UNAVAILABLE);

    const element = await render();

    expect(element.querySelector('[role="alert"]')?.textContent).toContain('errors.unavailable');
    expect(element.textContent).toContain('devices.overview.retry');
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

    expect(element.querySelector('.cell.name')?.textContent).toContain('Living room');
    expect(element.querySelector('eink-pill')?.textContent).toContain('devices.health.');
    expect(element.querySelector('eink-device-preview .preview')?.getAttribute('data-empty')).toBeNull();
  });

  it('given a claimed device when rendered then it links to its detail screen', async () => {
    repository.devices = [aDevice({ id: 'device-a' })];

    const element = await render();

    expect(element.querySelector('a[href="/device/device-a"]')).not.toBeNull();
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

    const headings = Array.from(element.querySelectorAll('.cell.name')).map((node) =>
      node.textContent.trim(),
    );
    expect(headings).toEqual(['Alpha', 'Zed']);
  });

  it('given the rows preference when rendered then the devices show as a table', async () => {
    doubles.overviewViewPreference.select('rows');
    repository.devices = [aDevice({ id: 'a', name: 'Living room' })];

    const element = await render();

    expect(element.querySelector('eink-table')).not.toBeNull();
    expect(element.querySelector('.cards')).toBeNull();
  });

  it('given the cards preference when rendered then the devices tile as cards', async () => {
    doubles.overviewViewPreference.select('cards');
    repository.devices = [aDevice({ id: 'a', name: 'Living room' })];

    const element = await render();

    expect(element.querySelector('.cards')).not.toBeNull();
    expect(element.querySelector('eink-table')).toBeNull();
    expect(element.querySelector('eink-section h2')?.textContent).toContain('Living room');
  });

  it('given no stored view when rendered then the table is shown by default', async () => {
    repository.devices = [aDevice({ id: 'a', name: 'Living room' })];

    const element = await render();

    expect(element.querySelector('eink-table')).not.toBeNull();
  });

  it('given the grid option when chosen then the view switches and the choice is stored', async () => {
    repository.devices = [aDevice({ id: 'a', name: 'Living room' })];
    const element = await render();

    element.querySelector<HTMLInputElement>('input[value="cards"]')?.click();
    fixture.detectChanges();

    expect(doubles.overviewViewPreference.selections).toContain('cards');
    expect(element.querySelector('.cards')).not.toBeNull();
    expect(element.querySelector('eink-table')).toBeNull();
  });

  it('given a stored view when rendered then the preference is read for the active view', async () => {
    doubles.overviewViewPreference.select('cards');
    doubles.overviewViewPreference.selections.length = 0;
    repository.devices = [aDevice({ id: 'a', name: 'Living room' })];

    const element = await render();

    expect(element.querySelector('.cards')).not.toBeNull();
    expect(element.querySelector<HTMLInputElement>('input[value="cards"]')?.checked).toBe(true);
  });
});
