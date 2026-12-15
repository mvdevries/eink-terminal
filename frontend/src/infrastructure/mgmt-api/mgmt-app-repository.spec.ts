import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideApiConfiguration } from './generated/api-configuration';
import { MgmtAppRepository } from './mgmt-app-repository';

const appBody = {
  id: 'app-1',
  slug: 'sample',
  name: 'Sample',
  version: '1.0.0',
  status: 'ok',
  lastError: null,
  views: [],
  files: [],
  settingsSchema: [],
  secretsSchema: [],
  settings: { city: 'Sample' },
  secretKeysSet: [],
  source: { type: 'zip', originalFileName: 'sample.zip', importedAt: '2026-01-01T10:00:00Z' },
  usedIn: [],
  dataTtlSeconds: null,
};

describe('MgmtAppRepository', () => {
  let repository: MgmtAppRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideApiConfiguration(''),
        MgmtAppRepository,
      ],
    });
    repository = TestBed.inject(MgmtAppRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('given apps when listed then summaries are mapped', async () => {
    const summary = {
      id: 'app-1',
      slug: 'sample',
      name: 'Sample',
      version: '1.0.0',
      status: 'ok',
      lastError: null,
      viewCount: 1,
      usedInCount: 2,
      templates: ['full'],
    };
    const pending = repository.list();
    http.expectOne('/mgmt/apps').flush([summary]);

    const result = await pending;

    expect(result).toEqual({ ok: true, value: [summary] });
  });

  it('given an app when fetched then it is mapped with its settings', async () => {
    const pending = repository.get('app-1');
    http.expectOne('/mgmt/apps/app-1').flush(appBody);

    const result = await pending;

    expect(result.ok && result.value.settings).toEqual({ city: 'Sample' });
  });

  it('given a view with a preview when fetching it then the preview image is requested as a blob', async () => {
    const pending = repository.getViewPreview('app-1', 'view-1');
    const request = http.expectOne('/mgmt/apps/app-1/views/view-1/preview');
    request.flush(new Blob(['png'], { type: 'image/png' }));

    const result = await pending;

    expect(request.request.responseType).toBe('blob');
    expect(result.ok).toBe(true);
  });

  it('given a package when uploaded then it is sent as a multipart file', async () => {
    const pending = repository.upload({ fileName: 'sample.zip', content: new Blob(['zip-bytes']) });
    const request = http.expectOne('/mgmt/apps');
    request.flush(appBody);

    const result = await pending;

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toBeInstanceOf(FormData);
    const file = (request.request.body as FormData).get('file');
    expect(file instanceof File && file.name).toBe('sample.zip');
    expect(result.ok).toBe(true);
  });

  it('given an invalid package when uploaded then an invalid failure is returned', async () => {
    const pending = repository.upload({ fileName: 'broken.zip', content: new Blob([]) });
    http
      .expectOne('/mgmt/apps')
      .flush({ code: 'app.invalid_package' }, { status: 422, statusText: 'Unprocessable' });

    const result = await pending;

    expect(result).toEqual({ ok: false, error: { kind: 'invalid', code: 'app.invalid_package' } });
  });

  it('given an app when removed then a delete request succeeds', async () => {
    const pending = repository.remove('app-1');
    const request = http.expectOne('/mgmt/apps/app-1');
    request.flush(null);

    const result = await pending;

    expect(request.request.method).toBe('DELETE');
    expect(result.ok).toBe(true);
  });

  it('given settings when updated then they are wrapped in the request body', async () => {
    const pending = repository.updateSettings('app-1', { city: 'Sample' });
    const request = http.expectOne('/mgmt/apps/app-1/settings');
    request.flush(appBody);

    await pending;

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ settings: { city: 'Sample' } });
  });

  it('given secrets when updated then they are wrapped in the request body', async () => {
    const pending = repository.updateSecrets('app-1', { token: 'sample-secret' });
    const request = http.expectOne('/mgmt/apps/app-1/secrets');
    request.flush(null);

    const result = await pending;

    expect(request.request.body).toEqual({ secrets: { token: 'sample-secret' } });
    expect(result.ok).toBe(true);
  });
});
