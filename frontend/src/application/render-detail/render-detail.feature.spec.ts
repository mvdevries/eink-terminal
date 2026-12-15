import { TestBed } from '@angular/core/testing';
import { Result, failure, success } from '../../domain/common/result';
import { OnDemandRender, Render, RenderPage, RenderQuery } from '../../domain/rendering/render';
import { RenderRepository } from '../../domain/repositories/render-repository';
import { provideTestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { RenderDetailFeature } from './render-detail.feature';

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
  nextId: 'render-3',
  previousCreatedAt: null,
  nextCreatedAt: null,
  appName: null,
  viewName: null,
  placement: null,
};

class FakeRenderRepository extends RenderRepository {
  getResult: Result<Render> = success(RENDER);
  imageResult: Result<Blob> = success(new Blob(['image']));
  renderNowResult: Result<Render> = success({ ...RENDER, id: 'render-9' });
  requests: OnDemandRender[] = [];
  imageRequests = 0;

  list(query: RenderQuery): Promise<Result<RenderPage>> {
    return Promise.reject(new Error(`not used ${query.take}`));
  }

  get(): Promise<Result<Render>> {
    return Promise.resolve(this.getResult);
  }

  getImage(): Promise<Result<Blob>> {
    this.imageRequests++;
    return Promise.resolve(this.imageResult);
  }

  renderNow(request: OnDemandRender): Promise<Result<Render>> {
    this.requests.push(request);
    return Promise.resolve(this.renderNowResult);
  }
}

describe('RenderDetailFeature', () => {
  let repository: FakeRenderRepository;
  let feature: RenderDetailFeature;
  let toasts: ToastsFeature;

  beforeEach(() => {
    repository = new FakeRenderRepository();
    TestBed.configureTestingModule({
      providers: [...provideTestDoubles(), { provide: RenderRepository, useValue: repository }],
    });
    feature = TestBed.inject(RenderDetailFeature);
    toasts = TestBed.inject(ToastsFeature);
  });

  it('given an ok render when loading then the render and its image are loaded', async () => {
    await feature.load('render-2');

    expect(feature.render()).toEqual({ status: 'loaded', value: RENDER });
    expect(feature.image().status).toBe('loaded');
  });

  it('given a failed render when loading then no image is requested', async () => {
    repository.getResult = success({ ...RENDER, status: 'failed', error: 'Timeout' });

    await feature.load('render-2');

    expect(repository.imageRequests).toBe(0);
    expect(feature.image().status).toBe('idle');
  });

  it('given a missing render when loading then the load fails with the error', async () => {
    repository.getResult = failure({ kind: 'notFound', code: 'not_found' });

    await feature.load('render-2');

    expect(feature.render()).toEqual({ status: 'failed', error: { kind: 'notFound', code: 'not_found' } });
  });

  it('given a failing image when loading then the render stays loaded and the image fails', async () => {
    repository.imageResult = failure({ kind: 'notFound', code: 'not_found' });

    await feature.load('render-2');

    expect(feature.render().status).toBe('loaded');
    expect(feature.image().status).toBe('failed');
  });

  it('given a request when rendering now then the new render id is returned and a toast is shown', async () => {
    const request: OnDemandRender = {
      slideId: null,
      slideViewId: 'slide-view-1',
      viewId: 'view-1',
      settings: null,
    };

    const id = await feature.renderNow(request);

    expect(id).toBe('render-9');
    expect(repository.requests).toEqual([request]);
    expect(toasts.toasts().map((toast) => toast.messageKey)).toEqual(['rendering.detail.toasts.rendered']);
    expect(feature.renderingNow()).toBe(false);
  });

  it('given a failing render when rendering now then nothing is returned and an error toast is shown', async () => {
    repository.renderNowResult = failure({ kind: 'unavailable', code: 'unavailable' });

    const id = await feature.renderNow({
      slideId: null,
      slideViewId: null,
      viewId: 'view-1',
      settings: null,
    });

    expect(id).toBeUndefined();
    expect(toasts.toasts().map((toast) => toast.messageKey)).toEqual(['errors.unavailable']);
  });
});
