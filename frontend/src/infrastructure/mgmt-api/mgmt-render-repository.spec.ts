import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideApiConfiguration } from './generated/api-configuration';
import { MgmtRenderRepository } from './mgmt-render-repository';

describe('MgmtRenderRepository', () => {
  let repository: MgmtRenderRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideApiConfiguration(''),
        MgmtRenderRepository,
      ],
    });
    repository = TestBed.inject(MgmtRenderRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('given a query when listed then it is sent as query parameters', async () => {
    const pending = repository.list({ appId: 'app-1', status: 'failed', cursor: 'cursor-1', take: 20 });
    const request = http.expectOne((candidate) => candidate.url === '/mgmt/renders');
    request.flush({ items: [], nextCursor: null });

    const result = await pending;

    expect(request.request.params.get('appId')).toBe('app-1');
    expect(request.request.params.get('status')).toBe('failed');
    expect(request.request.params.get('cursor')).toBe('cursor-1');
    expect(request.request.params.get('take')).toBe('20');
    expect(result).toEqual({ ok: true, value: { items: [], nextCursor: null } });
  });

  it('given an empty query when listed then no parameters are sent', async () => {
    const pending = repository.list({});
    const request = http.expectOne('/mgmt/renders');
    request.flush({ items: [], nextCursor: null });

    await pending;

    expect(request.request.params.keys()).toEqual([]);
  });

  it('given an image when fetched then the binary body is returned', async () => {
    const pending = repository.getImage('render 1');
    const request = http.expectOne('/mgmt/renders/render%201/image');
    request.flush(new Blob(['png-bytes'], { type: 'image/png' }));

    const result = await pending;

    expect(request.request.responseType).toBe('blob');
    expect(result.ok && result.value.type).toBe('image/png');
  });

  it('given a missing image when fetched then a not found failure is returned', async () => {
    const pending = repository.getImage('render-1');
    http.expectOne('/mgmt/renders/render-1/image').flush(null, { status: 404, statusText: 'Not Found' });

    const result = await pending;

    expect(result).toEqual({ ok: false, error: { kind: 'notFound', code: 'http_404' } });
  });

  it('given an on demand request when rendered then the body is posted', async () => {
    const pending = repository.renderNow({
      slideId: 'slide-1',
      slideViewId: null,
      viewId: 'view-1',
      settings: null,
    });
    const request = http.expectOne('/mgmt/renders');
    request.flush({
      id: 'render-1',
      viewId: 'view-1',
      slideViewId: null,
      width: 800,
      height: 480,
      contentHash: 'hash',
      filename: 'render.png',
      durationMs: 10,
      status: 'ok',
      error: null,
      createdAt: '2026-01-01T10:00:00Z',
      expiresAt: '2026-01-08T10:00:00Z',
      previousId: null,
      nextId: null,
    });

    const result = await pending;

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      slideId: 'slide-1',
      slideViewId: null,
      viewId: 'view-1',
      settings: null,
    });
    expect(result.ok && result.value.id).toBe('render-1');
  });
});
