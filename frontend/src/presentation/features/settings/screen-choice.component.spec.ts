import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { of } from 'rxjs';
import { ViewOption } from '../../../application/block-editor/view-catalog';
import { DEFAULT_SCREEN, ScreenDraft } from '../../../application/settings/settings-validation';
import { ScreenChoiceComponent } from './screen-choice.component';

class KeyLoader implements TranslocoLoader {
  getTranslation(): ReturnType<TranslocoLoader['getTranslation']> {
    return of({});
  }
}

function anOption(overrides: Partial<ViewOption>): ViewOption {
  return {
    viewId: 'view-a',
    viewName: 'View A',
    template: 'full',
    appId: 'app-1',
    appName: 'App One',
    appSlug: 'app-one',
    settingsSchema: [],
    ...overrides,
  };
}

const OPTIONS: readonly ViewOption[] = [
  anOption({ viewId: 'view-a', viewName: 'View A', appId: 'app-1', appName: 'App One' }),
  anOption({ viewId: 'view-b', viewName: 'View B', appId: 'app-1', appName: 'App One' }),
  anOption({ viewId: 'view-c', viewName: 'View C', appId: 'app-2', appName: 'App Two' }),
  anOption({ viewId: 'view-half', viewName: 'Half', appId: 'app-3', appName: 'App Three', template: 'half' }),
];

describe('ScreenChoiceComponent', () => {
  let fixture: ComponentFixture<ScreenChoiceComponent>;
  let emitted: ScreenDraft[];

  async function render(value: ScreenDraft, errorText?: string): Promise<void> {
    fixture = TestBed.createComponent(ScreenChoiceComponent);
    fixture.componentRef.setInput('controlId', 'screen');
    fixture.componentRef.setInput('label', 'Screen');
    fixture.componentRef.setInput('options', OPTIONS);
    fixture.componentRef.setInput('value', value);
    fixture.componentRef.setInput('errorText', errorText);
    fixture.componentInstance.changed.subscribe((draft) => emitted.push(draft));
    await settle();
  }

  async function settle(): Promise<void> {
    fixture.detectChanges();
    await fixture.whenStable();
  }

  function select(id: string): HTMLSelectElement | null {
    return (fixture.nativeElement as HTMLElement).querySelector<HTMLSelectElement>(`#${id}`);
  }

  function choose(id: string, value: string): void {
    const element = select(id);
    if (element === null) {
      throw new Error(`Missing select ${id}`);
    }
    element.value = value;
    element.dispatchEvent(new Event('change'));
  }

  function optionValues(id: string): string[] {
    return Array.from(select(id)?.options ?? []).map((option) => option.value);
  }

  beforeEach(() => {
    emitted = [];
    TestBed.configureTestingModule({
      providers: [
        provideTransloco({
          config: { availableLangs: ['en'], defaultLang: 'en', prodMode: true },
          loader: KeyLoader,
        }),
      ],
    });
  });

  it('given the default screen when shown then only the mode choice is visible', async () => {
    await render(DEFAULT_SCREEN);

    expect(select('screen-mode')?.value).toBe('default');
    expect(select('screen-app')).toBeNull();
    expect(select('screen-view')).toBeNull();
  });

  it('given the default screen when switching to an app then the app mode is emitted', async () => {
    await render(DEFAULT_SCREEN);

    choose('screen-mode', 'app');

    expect(emitted).toEqual([{ mode: 'app', appId: '', viewId: '' }]);
  });

  it('given an app screen when shown then only apps with a full view are offered', async () => {
    await render({ mode: 'app', appId: '', viewId: '' });

    expect(optionValues('screen-app')).toEqual(['', 'app-1', 'app-2']);
  });

  it('given a stored view when shown then its app and view are selected', async () => {
    await render({ mode: 'app', appId: '', viewId: 'view-c' });

    expect(select('screen-app')?.value).toBe('app-2');
    expect(select('screen-view')?.value).toBe('view-c');
  });

  it('given an app when chosen then its first view is chosen with it', async () => {
    await render({ mode: 'app', appId: '', viewId: '' });

    choose('screen-app', 'app-1');

    expect(emitted).toEqual([{ mode: 'app', appId: 'app-1', viewId: 'view-a' }]);
  });

  it('given an app when shown then only the views of that app are offered', async () => {
    await render({ mode: 'app', appId: 'app-1', viewId: 'view-a' });

    expect(optionValues('screen-view')).toEqual(['', 'view-a', 'view-b']);
  });

  it('given a view when chosen then the view is emitted with its app', async () => {
    await render({ mode: 'app', appId: 'app-1', viewId: 'view-a' });

    choose('screen-view', 'view-b');

    expect(emitted).toEqual([{ mode: 'app', appId: 'app-1', viewId: 'view-b' }]);
  });

  it('given an app screen when switching back to the default then the mode is emitted', async () => {
    await render({ mode: 'app', appId: 'app-1', viewId: 'view-a' });

    choose('screen-mode', 'default');

    expect(emitted).toEqual([{ mode: 'default', appId: 'app-1', viewId: 'view-a' }]);
  });

  it('given an error when shown then the view choice is marked invalid', async () => {
    await render({ mode: 'app', appId: 'app-1', viewId: '' }, 'Choose a view');

    expect(select('screen-view')?.getAttribute('aria-invalid')).toBe('true');
    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Choose a view');
  });
});
