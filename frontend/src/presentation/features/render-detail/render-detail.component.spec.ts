import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { of } from 'rxjs';
import { Result, failure, success } from '../../../domain/common/result';
import { OnDemandRender, Render, RenderPage, RenderQuery } from '../../../domain/rendering/render';
import { RenderRepository } from '../../../domain/repositories/render-repository';
import { provideTestDoubles } from '../../../testing/testing.providers';
import { RenderDetailComponent } from './render-detail.component';

class KeyLoader implements TranslocoLoader {
  getTranslation(): ReturnType<TranslocoLoader['getTranslation']> {
    return of({});
  }
}

const RENDER: Render = {
  id: 'render-2',
  viewId: 'view-1',
  slideViewId: 'slide-view-1',
  width: 800,
  height: 480,
  contentHash: 'hash-1',
  filename: 'file-1.png',
  durationMs: 150,
  status: 'ok',
  error: null,
  createdAt: '2026-01-01T10:00:00Z',
  expiresAt: '2026-01-08T10:00:00Z',
  previousId: 'render-1',
  nextId: null,
  previousCreatedAt: null,
  nextCreatedAt: null,
  appName: null,
  viewName: null,
  placement: null,
};

class FakeRenderRepository extends RenderRepository {
  getResult: Result<Render> = success(RENDER);
  imageResult: Result<Blob> = success(new Blob(['image']));
  requests: OnDemandRender[] = [];

  list(query: RenderQuery): Promise<Result<RenderPage>> {
    return Promise.reject(new Error(`not used ${query.take}`));
  }

  get(): Promise<Result<Render>> {
    return Promise.resolve(this.getResult);
  }

  getImage(): Promise<Result<Blob>> {
    return Promise.resolve(this.imageResult);
  }

  renderNow(request: OnDemandRender): Promise<Result<Render>> {
    this.requests.push(request);
    return Promise.resolve(success({ ...RENDER, id: 'render-9' }));
  }
}

describe('RenderDetailComponent', () => {
  let repository: FakeRenderRepository;
  let fixture: ComponentFixture<RenderDetailComponent>;

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(RenderDetailComponent);
    fixture.componentRef.setInput('renderId', 'render-2');
    await settle();
  }

  async function settle(): Promise<void> {
    for (let round = 0; round < 4; round++) {
      fixture.detectChanges();
      await fixture.whenStable();
    }
  }

  function text(): string {
    return (fixture.nativeElement as HTMLElement).textContent;
  }

  function buttonWith(label: string): HTMLButtonElement | undefined {
    return Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button')).find((candidate) =>
      candidate.textContent.includes(label),
    );
  }

  beforeEach(() => {
    repository = new FakeRenderRepository();
    Object.assign(URL, { createObjectURL: () => 'blob:test-image', revokeObjectURL: () => undefined });
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideTransloco({
          config: { availableLangs: ['en'], defaultLang: 'en', prodMode: true },
          loader: KeyLoader,
        }),
        ...provideTestDoubles(),
        { provide: RenderRepository, useValue: repository },
      ],
    });
  });

  it('given an ok render when shown then its meta and a download link are shown', async () => {
    await render();

    expect(text()).toContain('file-1.png');
    expect(text()).toContain('hash-1');
    expect(buttonWith('rendering.detail.downloadPng')).toBeDefined();
  });

  it('given a render without a next one when shown then only previous is offered in the action bar', async () => {
    await render();

    const actions = (fixture.nativeElement as HTMLElement).querySelector('[einkPageActions]');
    expect(actions?.textContent).toContain('rendering.detail.previous');
    expect(buttonWith('rendering.detail.next')).toBeUndefined();
  });

  it('given a render of a planned app when shown then the title, view and place in the planning use names', async () => {
    repository.getResult = success({
      ...RENDER,
      appName: 'Weather',
      viewName: 'Today',
      placement: { dayPlanName: 'Workday', start: '07:00', end: '12:00' },
    });

    await render();

    expect((fixture.nativeElement as HTMLElement).querySelector('h1')?.textContent).toBe('Weather · Today');
    expect(text()).toContain('Workday · 07:00–12:00');
    expect(text()).not.toContain('view-1');
    expect(text()).not.toContain('slide-view-1');
  });

  it('given a previous render when previous is chosen then that render is opened', async () => {
    await render();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    buttonWith('rendering.detail.previous')?.click();

    expect(navigate).toHaveBeenCalledWith(['/history', 'render-1']);
  });

  it('given a failed render when shown then the error is shown and there is no download', async () => {
    repository.getResult = success({ ...RENDER, status: 'failed', error: 'Timeout while rendering' });

    await render();

    expect(text()).toContain('Timeout while rendering');
    expect((fixture.nativeElement as HTMLElement).querySelector('a[download]')).toBeNull();
  });

  it('given a missing render when shown then the load error with a retry is shown', async () => {
    repository.getResult = failure({ kind: 'notFound', code: 'not_found' });

    await render();

    expect(text()).toContain('rendering.detail.loadFailed');
    expect(text()).toContain('rendering.detail.retry');
  });

  it('given a render when re-rendering now then the same view is rendered and the new render is opened', async () => {
    await render();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    buttonWith('rendering.detail.reRender')?.click();
    await settle();

    expect(repository.requests).toEqual([
      { slideId: null, slideViewId: 'slide-view-1', viewId: 'view-1', settings: null },
    ]);
    expect(navigate).toHaveBeenCalledWith(['/history', 'render-9']);
  });
});
