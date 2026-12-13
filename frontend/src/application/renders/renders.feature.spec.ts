import { TestBed } from '@angular/core/testing';
import { createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { Result, failure, success } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import {
  OnDemandRender,
  Render,
  RenderPage,
  RenderQuery,
  RenderSummary,
} from '../../domain/rendering/render';
import { RenderRepository } from '../../domain/repositories/render-repository';
import { RENDER_PAGE_SIZE, RendersFeature } from './renders.feature';

function summary(id: string, status: 'ok' | 'failed' = 'ok'): RenderSummary {
  return {
    id,
    viewId: 'view-1',
    appName: 'Sample app',
    viewName: 'Sample view',
    status,
    durationMs: 120,
    createdAt: '2026-01-01T10:00:00Z',
  };
}

class FakeRenderRepository extends RenderRepository {
  pages: Result<RenderPage>[] = [];
  queries: RenderQuery[] = [];
  imageRequests: EntityId[] = [];
  imageResult: Result<Blob> = success(new Blob(['image']));

  list(query: RenderQuery): Promise<Result<RenderPage>> {
    this.queries.push(query);
    const page = this.pages.shift();
    return Promise.resolve(page ?? success({ items: [], nextCursor: null }));
  }

  get(): Promise<Result<Render>> {
    return Promise.reject(new Error('not used'));
  }

  getImage(id: EntityId): Promise<Result<Blob>> {
    this.imageRequests.push(id);
    return Promise.resolve(this.imageResult);
  }

  renderNow(request: OnDemandRender): Promise<Result<Render>> {
    return Promise.reject(new Error(`not used ${request.viewId}`));
  }
}

describe('RendersFeature', () => {
  let repository: FakeRenderRepository;
  let feature: RendersFeature;

  beforeEach(() => {
    repository = new FakeRenderRepository();
    TestBed.configureTestingModule({
      providers: [
        { provide: RenderRepository, useValue: repository },
        ...provideTestDoubles(createTestDoubles()),
      ],
    });
    feature = TestBed.inject(RendersFeature);
  });

  it('given a first page with a cursor when loading then the items are loaded and more is available', async () => {
    repository.pages = [success({ items: [summary('a'), summary('b')], nextCursor: 'cursor-1' })];

    await feature.load({});

    expect(feature.renders()).toEqual({ status: 'loaded', value: [summary('a'), summary('b')] });
    expect(feature.hasMore()).toBe(true);
    expect(repository.queries[0]?.take).toBe(RENDER_PAGE_SIZE);
  });

  it('given a filter when loading then the filter is passed to the repository without a cursor', async () => {
    await feature.load({ appId: 'app-1', status: 'failed' });

    expect(repository.queries).toEqual([
      { appId: 'app-1', status: 'failed', cursor: undefined, take: RENDER_PAGE_SIZE },
    ]);
    expect(feature.query()).toEqual({ appId: 'app-1', status: 'failed' });
  });

  it('given a next page when loading more then the items are appended using the cursor', async () => {
    repository.pages = [
      success({ items: [summary('a')], nextCursor: 'cursor-1' }),
      success({ items: [summary('b')], nextCursor: null }),
    ];
    await feature.load({ status: 'ok' });

    await feature.loadMore();

    expect(feature.renders()).toEqual({ status: 'loaded', value: [summary('a'), summary('b')] });
    expect(feature.hasMore()).toBe(false);
    expect(repository.queries[1]?.cursor).toBe('cursor-1');
    expect(repository.queries[1]?.status).toBe('ok');
  });

  it('given no further page when loading more then nothing is requested', async () => {
    repository.pages = [success({ items: [summary('a')], nextCursor: null })];
    await feature.load({});

    await feature.loadMore();

    expect(repository.queries).toHaveLength(1);
  });

  it('given a failing list when loading then the load fails with the error', async () => {
    repository.pages = [failure({ kind: 'unavailable', code: 'unavailable' })];

    await feature.load({});

    expect(feature.renders()).toEqual({
      status: 'failed',
      error: { kind: 'unavailable', code: 'unavailable' },
    });
    expect(feature.hasMore()).toBe(false);
  });

  it('given an image when loading it twice then it is requested once and stored', async () => {
    await feature.loadImage('a');
    await feature.loadImage('a');

    expect(repository.imageRequests).toEqual(['a']);
    expect(feature.images().has('a')).toBe(true);
  });

  it('given a failing image when loading it then it can be requested again later', async () => {
    repository.imageResult = failure({ kind: 'notFound', code: 'not_found' });
    await feature.loadImage('a');

    await feature.loadImage('a');

    expect(repository.imageRequests).toEqual(['a', 'a']);
    expect(feature.images().has('a')).toBe(false);
  });
});
