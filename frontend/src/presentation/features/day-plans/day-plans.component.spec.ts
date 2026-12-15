import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { of } from 'rxjs';
import { DevicesFeature } from '../../../application/devices/devices.feature';
import {
  FakeDevicesFeature,
  FakeScheduleRepository,
  aBlock,
  aDayPlan,
  aDevice,
} from '../../../application/schedule/scheduling-test-support';
import { ScheduleRepository } from '../../../domain/repositories/schedule-repository';
import { createTestDoubles, provideTestDoubles } from '../../../testing/testing.providers';
import { DayPlansComponent } from './day-plans.component';

class KeyLoader implements TranslocoLoader {
  getTranslation(): ReturnType<TranslocoLoader['getTranslation']> {
    return of({});
  }
}

describe('DayPlansComponent', () => {
  let repository: FakeScheduleRepository;
  let fixture: ComponentFixture<DayPlansComponent>;

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(DayPlansComponent);
    fixture.componentRef.setInput('deviceId', 'device-1');
    for (let round = 0; round < 5; round++) {
      fixture.detectChanges();
      await fixture.whenStable();
      await new Promise((resolve) => setTimeout(resolve));
    }
  }

  function rowButtons(): HTMLButtonElement[] {
    const root = fixture.nativeElement as HTMLElement;
    return Array.from(root.querySelectorAll<HTMLButtonElement>('tbody .row-actions button'));
  }

  beforeEach(() => {
    repository = new FakeScheduleRepository();
    repository.dayPlans = [aDayPlan('plan-1', 'Workday', [aBlock('block-1', '08:00', '12:00')])];
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(createTestDoubles()),
        provideRouter([]),
        provideTransloco({ config: { availableLangs: ['en'], defaultLang: 'en' }, loader: KeyLoader }),
        { provide: ScheduleRepository, useValue: repository },
        { provide: DevicesFeature, useValue: new FakeDevicesFeature([aDevice('device-1')]) },
      ],
    });
  });

  it('given a day plan when shown then edit, rename and delete are real buttons', async () => {
    await render();

    const labels = rowButtons().map((button) => button.textContent.trim());

    expect(labels).toEqual(['common.actions.edit', 'scheduling.dayPlans.rename', 'common.actions.delete']);
    expect(rowButtons()[2]?.dataset['variant']).toBe('danger');
  });

  it('given a day plan when edit is pressed then the block editor of its first block opens', async () => {
    await render();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    rowButtons()[0]?.click();

    expect(navigate).toHaveBeenCalledWith(['/device/device-1/schedule/blocks/block-1'], {
      queryParams: { dayPlanId: 'plan-1' },
    });
  });
});
