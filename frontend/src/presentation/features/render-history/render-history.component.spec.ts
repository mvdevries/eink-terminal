import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { TranslocoLoader, provideTransloco } from '@jsverse/transloco';
import { of } from 'rxjs';
import { AppsFeature } from '../../../application/apps/apps.feature';
import { Loadable } from '../../../application/loadable';
import { Result, failure, success } from '../../../domain/common/result';
import { AppSummary } from '../../../domain/apps/app';
import { EntityId } from '../../../domain/common/values';
import {
  OnDemandRender,
  Render,
  RenderPage,
  RenderQuery,
  RenderSummary,
} from '../../../domain/rendering/render';
import { RenderRepository } from '../../../domain/repositories/render-repository';
import { provideTestDoubles } from '../../../testing/testing.providers';
import { RenderHistoryComponent } from './render-history.component';

class KeyLoader implements TranslocoLoader {
  getTranslation(): ReturnType<TranslocoLoader['getTranslation']> {
    return of({});
  }
}

function summary(id: string, status: 'ok' | 'failed', appName: string): RenderSummary {
  return {
    id,
    viewId: 'view-1',
    appName,
    viewName: 'Sample view',
    status,
    durationMs: 120,
    createdAt: '2026-01-01T10:00:00Z',
  };
}

class FakeRenderRepository extends RenderRepository {
  page: Result<RenderPage> = success({ items: [], nextCursor: null });
  queries: RenderQuery[] = [];

  list(query: RenderQuery): Promise<Result<RenderPage>> {
    this.queries.push(query);
    return Promise.resolve(this.page);
  }

  get(): Promise<Result<Render>> {
    return Promise.reject(new Error('not used'));
  }

  getImage(id: EntityId): Promise<Result<Blob>> {
    return Promise.resolve(failure({ kind: 'notFound', code: id }));
  }

  renderNow(request: OnDemandRender): Promise<Result<Render>> {
    return Promise.reject(new Error(`not used ${request.viewId}`));
  }
}

const APPS: readonly AppSummary[] = [
  {
    id: 'app-1',
    slug: 'first',
    name: 'First app',
    version: '1.0.0',
    status: 'ok',
    lastError: null,
    viewCount: 1,
    usedInCount: 2,
    templates: ['full'],
  },
];

describe('RenderHistoryComponent', () => {
  let repository: FakeRenderRepository;
  let fixture: ComponentFixture<RenderHistoryComponent>;

  async function render(): Promise<void> {
    fixture = TestBed.createComponent(RenderHistoryComponent);
    await settle();
  }

  async function settle(): Promise<void> {
    for (let round = 0; round < 3; round++) {
      fixture.detectChanges();
      await fixture.whenStable();
    }
  }

  function text(): string {
    return (fixture.nativeElement as HTMLElement).textContent;
  }

  beforeEach(() => {
    repository = new FakeRenderRepository();
    const apps = signal<Loadable<readonly AppSummary[]>>({ status: 'loaded', value: APPS });
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideTransloco({
          config: { availableLangs: ['en'], defaultLang: 'en', prodMode: true },
          loader: KeyLoader,
        }),
        ...provideTestDoubles(),
        { provide: RenderRepository, useValue: repository },
        { provide: AppsFeature, useValue: { apps, load: () => Promise.resolve() } },
      ],
    });
  });

  it('given renders when shown then each render gets a card with its app and status', async () => {
    repository.page = success({
      items: [summary('a', 'ok', 'Weather'), summary('b', 'failed', 'Calendar')],
      nextCursor: null,
    });

    await render();

    expect((fixture.nativeElement as HTMLElement).querySelectorAll('eink-render-card')).toHaveLength(2);
    expect(text()).toContain('Weather');
    expect(text()).toContain('Calendar');
    expect(text()).toContain('rendering.history.statusOk');
    expect(text()).toContain('rendering.history.statusFailed');
  });

  it('given no renders and no filter when shown then the empty state is shown', async () => {
    await render();

    expect(text()).toContain('rendering.history.empty.heading');
  });

  it('given a failing list when shown then the error state with a retry is shown', async () => {
    repository.page = failure({ kind: 'unavailable', code: 'unavailable' });

    await render();

    expect(text()).toContain('rendering.history.loadFailed');
    expect(text()).toContain('rendering.history.retry');
  });

  it('given the only errors filter when switched on then failed renders are requested', async () => {
    await render();

    const checkbox = (fixture.nativeElement as HTMLElement).querySelector<HTMLInputElement>(
      'input[type=checkbox]',
    );
    checkbox?.click();
    await settle();

    expect(repository.queries.at(-1)?.status).toBe('failed');
    expect(text()).toContain('rendering.history.emptyFiltered.heading');
  });

  it('given a more page when load more is chosen then the cursor is requested', async () => {
    repository.page = success({ items: [summary('a', 'ok', 'Weather')], nextCursor: 'cursor-1' });
    await render();

    const button = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button')).find(
      (candidate) => candidate.textContent.includes('rendering.history.loadMore'),
    );
    button?.click();
    await settle();

    expect(repository.queries.at(-1)?.cursor).toBe('cursor-1');
  });

  it('given a card when opened then the render detail is opened', async () => {
    repository.page = success({ items: [summary('a', 'ok', 'Weather')], nextCursor: null });
    await render();
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);

    (fixture.nativeElement as HTMLElement)
      .querySelector<HTMLButtonElement>('eink-render-card button')
      ?.click();

    expect(navigate).toHaveBeenCalledWith(['/history', 'a']);
  });
});
