import { Injectable } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Translation, TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { Observable, of } from 'rxjs';
import { ERROR_TOAST_DURATION_MS, ToastsFeature } from '../../../application/toasts/toasts.feature';
import { TestDoubles, createTestDoubles, provideTestDoubles } from '../../../testing/testing.providers';
import { ToastHostComponent } from './toast-host.component';

@Injectable()
class EmptyTranslationLoader implements TranslocoLoader {
  getTranslation(): Observable<Translation> {
    return of({});
  }
}

describe('ToastHostComponent', () => {
  let doubles: TestDoubles;
  let toasts: ToastsFeature;
  let fixture: ComponentFixture<ToastHostComponent>;

  async function render(): Promise<HTMLElement> {
    fixture = TestBed.createComponent(ToastHostComponent);
    await fixture.whenStable();
    fixture.detectChanges();
    return fixture.nativeElement as HTMLElement;
  }

  function toastElement(element: HTMLElement): HTMLElement {
    const toast = element.querySelector<HTMLElement>('.toast');
    if (toast === null) {
      throw new Error('Expected a toast');
    }
    return toast;
  }

  beforeEach(() => {
    doubles = createTestDoubles();
    TestBed.configureTestingModule({
      providers: [
        provideTransloco({
          config: { availableLangs: ['en'], defaultLang: 'en' },
          loader: EmptyTranslationLoader,
        }),
        ...provideTestDoubles(doubles),
      ],
    });
    toasts = TestBed.inject(ToastsFeature);
  });

  it('given an error toast when rendered then it shows as an alert with its message', async () => {
    toasts.showError({ kind: 'notFound', code: 'schedule.not_found' });

    const element = await render();

    expect(toastElement(element).getAttribute('role')).toBe('alert');
    expect(toastElement(element).textContent).toContain('scheduling.errors.schedule_not_found');
  });

  it('given an error toast when rendered then it has a dismiss button with a translated label', async () => {
    toasts.showError({ kind: 'unexpected', code: 'unexpected' });

    const element = await render();

    const button = toastElement(element).querySelector('button');
    expect(button?.getAttribute('type')).toBe('button');
    expect(button?.textContent).toContain('shell.toasts.dismiss');
  });

  it('given an error toast when the dismiss button is clicked then it disappears', async () => {
    toasts.showError({ kind: 'unexpected', code: 'unexpected' });
    const element = await render();

    toastElement(element).querySelector('button')?.click();
    fixture.detectChanges();

    expect(element.querySelector('.toast')).toBeNull();
    expect(toasts.toasts()).toEqual([]);
  });

  it('given a hovered error toast when its duration passes then it stays', async () => {
    toasts.showError({ kind: 'unexpected', code: 'unexpected' });
    const element = await render();

    toastElement(element).dispatchEvent(new MouseEvent('mouseenter'));
    doubles.clock.advanceBy(ERROR_TOAST_DURATION_MS * 2);

    expect(toasts.toasts().length).toBe(1);
  });

  it('given a hovered error toast when the pointer leaves and the duration passes then it disappears', async () => {
    toasts.showError({ kind: 'unexpected', code: 'unexpected' });
    const element = await render();
    toastElement(element).dispatchEvent(new MouseEvent('mouseenter'));

    toastElement(element).dispatchEvent(new MouseEvent('mouseleave'));
    doubles.clock.advanceBy(ERROR_TOAST_DURATION_MS);

    expect(toasts.toasts()).toEqual([]);
  });

  it('given a focused error toast when its duration passes then it stays', async () => {
    toasts.showError({ kind: 'unexpected', code: 'unexpected' });
    const element = await render();

    toastElement(element).dispatchEvent(new FocusEvent('focusin', { bubbles: true }));
    doubles.clock.advanceBy(ERROR_TOAST_DURATION_MS * 2);

    expect(toasts.toasts().length).toBe(1);
  });
});
