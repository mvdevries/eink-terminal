import { ToastsFeature } from '../../../application/toasts/toasts.feature';
import { Injectable } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { Translation, TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { Observable, of } from 'rxjs';
import {
  FakeDeviceRepository,
  FakeSettingsRepository,
  UNAVAILABLE,
  aDevice,
  repositoryProviders,
} from '../../../application/devices/device-test-support';
import { failure } from '../../../domain/common/result';
import { PairingFeature } from '../../../application/pairing/pairing.feature';
import { createTestDoubles, provideTestDoubles } from '../../../testing/testing.providers';
import { PairDeviceComponent } from './pair-device.component';

@Injectable()
class EmptyTranslationLoader implements TranslocoLoader {
  getTranslation(): Observable<Translation> {
    return of({});
  }
}

describe('PairDeviceComponent', () => {
  let repository: FakeDeviceRepository;
  let fixture: ComponentFixture<PairDeviceComponent>;
  let element: HTMLElement;

  async function settle(): Promise<void> {
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(PairDeviceComponent);
    element = fixture.nativeElement as HTMLElement;
    await settle();
  }

  function buttonWithText(text: string): HTMLButtonElement {
    const found = Array.from(element.querySelectorAll('button')).find((button) =>
      button.textContent.includes(text),
    );
    if (found === undefined) {
      throw new Error(`No button with text ${text}`);
    }
    return found;
  }

  function typeName(value: string): void {
    const input = element.querySelector<HTMLInputElement>('#pair-name')!;
    input.value = value;
    input.dispatchEvent(new Event('input'));
  }

  beforeEach(() => {
    repository = new FakeDeviceRepository();
    repository.devices = [
      aDevice({ id: 'claimed-1' }),
      aDevice({ id: 'pending-1', name: null, macAddress: '00:00:00:00:00:AA', pairingStatus: 'pending' }),
    ];
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideTransloco({
          config: { availableLangs: ['en'], defaultLang: 'en' },
          loader: EmptyTranslationLoader,
        }),
        ...provideTestDoubles(createTestDoubles()),
        ...repositoryProviders(repository, new FakeSettingsRepository()),
      ],
    });
  });

  afterEach(() => {
    TestBed.inject(PairingFeature).stop();
  });

  it('given the settings when rendered then the server url shows read-only', async () => {
    await render();

    const input = element.querySelector<HTMLInputElement>('#setup-url')!;
    expect(input.value).toBe('http://localhost:5080');
    expect(input.readOnly).toBe(true);
  });

  it('given a pending device when rendered then it is listed by its address', async () => {
    await render();

    expect(element.querySelector('.devices')?.textContent).toContain('00:00:00:00:00:AA');
  });

  it('given two pending devices when a row is clicked then that device is selected', async () => {
    repository.devices = [
      aDevice({ id: 'pending-1', name: null, macAddress: '00:00:00:00:00:AA', pairingStatus: 'pending' }),
      aDevice({ id: 'pending-2', name: null, macAddress: '00:00:00:00:00:BB', pairingStatus: 'pending' }),
    ];
    await render();

    buttonWithText('00:00:00:00:00:BB').click();
    await settle();

    const selected = element.querySelector('.device[data-selected]');
    expect(selected?.textContent).toContain('00:00:00:00:00:BB');
    expect(selected?.querySelector('button')?.getAttribute('aria-pressed')).toBe('true');
  });

  it('given no pending devices when rendered then the none text shows and claiming is disabled', async () => {
    repository.devices = [aDevice({ id: 'claimed-1' })];

    await render();

    expect(element.textContent).toContain('devices.pair.step2.none');
    expect(element.querySelector<HTMLInputElement>('#pair-name')!.disabled).toBe(true);
  });

  it('given a failing list when rendered then the failure text and an error toast show', async () => {
    repository.listResult = failure(UNAVAILABLE);

    await render();

    expect(element.textContent).toContain('devices.pair.step2.failed');
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'errors.unavailable',
    });
  });

  it('given a named pending device when claimed then it is claimed and finishing is enabled', async () => {
    await render();
    typeName('Hallway');

    buttonWithText('devices.pair.step3.claim').click();
    await settle();

    expect(repository.claimed).toEqual([{ id: 'pending-1', name: 'Hallway' }]);
    expect(element.textContent).toContain('devices.pair.step3.claimed');
    expect(buttonWithText('devices.pair.finish').disabled).toBe(false);
  });

  it('given no name when claimed then the validation message shows and nothing is sent', async () => {
    await render();
    typeName('');

    buttonWithText('devices.pair.step3.claim').click();
    await settle();

    expect(repository.claimed).toEqual([]);
    expect(element.textContent).toContain('devices.pair.step3.nameRequired');
  });

  it('given nothing claimed when rendered then finishing is disabled', async () => {
    await render();

    expect(buttonWithText('devices.pair.finish').disabled).toBe(true);
  });

  it('given a claimed device when finished then the device detail opens', async () => {
    await render();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
    typeName('Hallway');
    buttonWithText('devices.pair.step3.claim').click();
    await settle();

    buttonWithText('devices.pair.finish').click();
    await settle();

    expect(navigate).toHaveBeenCalledWith(['/device', 'pending-1']);
  });
});
