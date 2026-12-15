import { Injectable } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Translation, TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { Observable, of } from 'rxjs';
import {
  FakeCatalogAppRepository,
  FakeQuickCycleRepository,
  aCatalogApp,
  aCatalogView,
  aQuickCycle,
  quickCycleProviders,
} from '../../../../application/quick-cycle/quick-cycle-test-support';
import { failure, success } from '../../../../domain/common/result';
import { QUICK_CYCLE_MAX_VIEWS } from '../../../../domain/quick-cycle/quick-cycle';
import { createTestDoubles, provideTestDoubles } from '../../../../testing/testing.providers';
import { QuickCycleSectionComponent } from './quick-cycle-section.component';

@Injectable()
class EmptyTranslationLoader implements TranslocoLoader {
  getTranslation(): Observable<Translation> {
    return of({});
  }
}

describe('QuickCycleSectionComponent', () => {
  let cycles: FakeQuickCycleRepository;
  let apps: FakeCatalogAppRepository;
  let fixture: ComponentFixture<QuickCycleSectionComponent>;
  let element: HTMLElement;

  async function settle(): Promise<void> {
    await fixture.whenStable();
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(QuickCycleSectionComponent);
    fixture.componentRef.setInput('deviceId', 'device-1');
    element = fixture.nativeElement as HTMLElement;
    await settle();
  }

  function saveButton(): HTMLButtonElement {
    const button = element.querySelector<HTMLButtonElement>('button[type="submit"]');
    if (button === null) {
      throw new Error('No save button');
    }
    return button;
  }

  function addSelect(): HTMLSelectElement {
    const select = element.querySelector<HTMLSelectElement>('#quick-cycle-add');
    if (select === null) {
      throw new Error('No add select');
    }
    return select;
  }

  function rowNames(): string[] {
    return Array.from(element.querySelectorAll('.view .name')).map((name) => name.textContent.trim());
  }

  beforeEach(() => {
    cycles = new FakeQuickCycleRepository();
    apps = new FakeCatalogAppRepository();
    apps.apps = [
      aCatalogApp('app-1', 'Weather', [aCatalogView('view-1', 'Today'), aCatalogView('view-2', 'Week')]),
      aCatalogApp('app-2', 'Clock', [aCatalogView('view-3', 'Large')]),
    ];
    TestBed.configureTestingModule({
      providers: [
        provideTransloco({
          config: { availableLangs: ['en'], defaultLang: 'en' },
          loader: EmptyTranslationLoader,
        }),
        ...provideTestDoubles(createTestDoubles()),
        ...quickCycleProviders(cycles, apps),
      ],
    });
  });

  it('given a loaded cycle without changes when rendered then saving is disabled', async () => {
    cycles.stored = aQuickCycle({ enabled: true, viewIds: ['view-1'] });

    await render();

    expect(saveButton().disabled).toBe(true);
  });

  it('given a loaded cycle when the switch is turned on then saving is enabled', async () => {
    await render();

    const toggle = element.querySelector<HTMLInputElement>('input[type="checkbox"]');
    toggle?.click();
    await settle();

    expect(saveButton().disabled).toBe(false);
  });

  it('given no views when rendered then the quiet empty state is shown', async () => {
    await render();

    expect(element.querySelector('[data-testid="quick-cycle-empty"]')).not.toBeNull();
    expect(element.querySelector('.views')).toBeNull();
  });

  it('given views in the cycle when rendered then rows show position and app with view', async () => {
    cycles.stored = aQuickCycle({ viewIds: ['view-3', 'view-1'] });

    await render();

    const positions = Array.from(element.querySelectorAll('.view .position')).map((position) =>
      position.textContent.trim(),
    );
    expect(positions).toEqual(['01', '02']);
    expect(rowNames()).toEqual(['Clock · Large', 'Weather · Today']);
    expect(element.querySelector('[data-testid="quick-cycle-empty"]')).toBeNull();
  });

  it('given a view in the cycle when choices are listed then it is not offered again', async () => {
    cycles.stored = aQuickCycle({ viewIds: ['view-1'] });

    await render();

    const offered = Array.from(addSelect().options).map((option) => option.value);
    expect(offered).toEqual(['', 'view-3', 'view-2']);
  });

  it('given a chosen view when added then it becomes the last row and saving is enabled', async () => {
    cycles.stored = aQuickCycle({ viewIds: ['view-1'] });
    await render();

    addSelect().value = 'view-3';
    addSelect().dispatchEvent(new Event('change'));
    await settle();

    expect(rowNames()).toEqual(['Weather · Today', 'Clock · Large']);
    expect(addSelect().value).toBe('');
    expect(saveButton().disabled).toBe(false);
  });

  it('given a row when it is removed then the empty state returns', async () => {
    cycles.stored = aQuickCycle({ viewIds: ['view-1'] });
    await render();

    element.querySelector<HTMLButtonElement>('.view .remove button')?.click();
    await settle();

    expect(element.querySelector('[data-testid="quick-cycle-empty"]')).not.toBeNull();
  });

  it('given twenty views when rendered then adding is disabled with a hint', async () => {
    cycles.stored = aQuickCycle({
      viewIds: Array.from({ length: QUICK_CYCLE_MAX_VIEWS }, (_, index) => `view-${index + 1}`),
    });

    await render();

    expect(addSelect().disabled).toBe(true);
    expect(element.textContent).toContain('devices.quickCycle.fullHint');
  });

  it('given a timeout out of range when typed then the field errors and saving is disabled', async () => {
    await render();

    const timeout = element.querySelector<HTMLInputElement>('#quick-cycle-timeout');
    if (timeout !== null) {
      timeout.value = '5';
      timeout.dispatchEvent(new Event('input'));
    }
    await settle();

    expect(element.textContent).toContain('devices.quickCycle.timeoutOutOfRange');
    expect(saveButton().disabled).toBe(true);
  });

  it('given a change when saved then the cycle is put and saving is disabled again', async () => {
    await render();
    element.querySelector<HTMLInputElement>('input[type="checkbox"]')?.click();
    await settle();

    saveButton().click();
    await settle();

    expect(cycles.updates).toHaveLength(1);
    expect(cycles.updates[0]?.cycle.enabled).toBe(true);
    expect(saveButton().disabled).toBe(true);
  });

  it('given a failing load when retried then the cycle loads', async () => {
    cycles.getResult = failure({ kind: 'unavailable', code: 'unavailable' });
    await render();
    const retry = Array.from(element.querySelectorAll('button')).find((button) =>
      button.textContent.includes('devices.quickCycle.retry'),
    );
    expect(retry).toBeDefined();

    cycles.getResult = success(aQuickCycle());
    retry?.click();
    await settle();

    expect(element.querySelector('button[type="submit"]')).not.toBeNull();
  });
});
