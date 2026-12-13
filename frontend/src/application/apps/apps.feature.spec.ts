import { TestBed } from '@angular/core/testing';
import { App, AppPackage, AppSummary } from '../../domain/apps/app';
import { failure, success } from '../../domain/common/result';
import { AppRepository } from '../../domain/repositories/app-repository';
import { createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { appErrorKey } from './app-errors';
import { AppsFeature } from './apps.feature';

const SUMMARY: AppSummary = {
  id: 'app-1',
  slug: 'sample',
  name: 'Sample',
  version: '1.0.0',
  status: 'ok',
  lastError: null,
  viewCount: 2,
  usedInCount: 3,
};

class FakeAppRepository extends AppRepository {
  apps: readonly AppSummary[] = [SUMMARY];
  listFails = false;
  uploadCalls = 0;
  uploadFails = false;

  list() {
    return Promise.resolve(
      this.listFails ? failure({ kind: 'unavailable' as const, code: 'down' }) : success(this.apps),
    );
  }
  get() {
    return Promise.reject(new Error('unused'));
  }
  upload() {
    this.uploadCalls += 1;
    if (this.uploadFails) {
      return Promise.resolve(failure({ kind: 'invalid' as const, code: 'app.file.missing' }));
    }
    return Promise.resolve(success({ id: 'app-2', name: 'Other' } as App));
  }
  remove() {
    return Promise.reject(new Error('unused'));
  }
  updateSettings() {
    return Promise.reject(new Error('unused'));
  }
  updateSecrets() {
    return Promise.reject(new Error('unused'));
  }
}

function zip(name: string, size = 4): AppPackage {
  return { fileName: name, content: new Blob([new Uint8Array(size)]) };
}

describe('AppsFeature', () => {
  let repository: FakeAppRepository;
  let feature: AppsFeature;
  let toasts: ToastsFeature;

  beforeEach(() => {
    repository = new FakeAppRepository();
    TestBed.configureTestingModule({
      providers: [
        ...provideTestDoubles(createTestDoubles()),
        { provide: AppRepository, useValue: repository },
      ],
    });
    feature = TestBed.inject(AppsFeature);
    toasts = TestBed.inject(ToastsFeature);
  });

  it('given apps when loaded then the list is loaded', async () => {
    await feature.load();

    expect(feature.apps()).toEqual({ status: 'loaded', value: [SUMMARY] });
  });

  it('given an empty list when loaded then it is loaded and empty', async () => {
    repository.apps = [];

    await feature.load();

    expect(feature.apps()).toEqual({ status: 'loaded', value: [] });
  });

  it('given a failing list when loaded then the state is failed', async () => {
    repository.listFails = true;

    await feature.load();

    expect(feature.apps().status).toBe('failed');
  });

  it('given a file that is not a zip when uploading then it is rejected and toasted without calling the server', async () => {
    const id = await feature.upload(zip('notes.txt'));

    expect(id).toBeUndefined();
    expect(repository.uploadCalls).toBe(0);
    expect(toasts.toasts().at(-1)?.kind).toBe('error');
    expect(toasts.toasts().at(-1)?.messageKey).toBe(
      appErrorKey({ kind: 'invalid', code: 'app.package.not_zip' }),
    );
  });

  it('given a valid zip when uploading then the new id is returned and the list reloads', async () => {
    const id = await feature.upload(zip('other.ZIP'));

    expect(id).toBe('app-2');
    expect(feature.uploading()).toBe(false);
    expect(feature.apps().status).toBe('loaded');
    expect(toasts.toasts().at(-1)?.messageKey).toBe('apps.toasts.uploaded');
  });

  it('given a failing upload when uploading then the error is toasted', async () => {
    repository.uploadFails = true;

    const id = await feature.upload(zip('other.zip'));

    expect(id).toBeUndefined();
    expect(toasts.toasts().at(-1)?.messageKey).toBe('apps.errors.fileMissing');
  });

  it('given an unknown error code when translating then the generic kind text is used', () => {
    expect(appErrorKey({ kind: 'unavailable', code: 'whatever' })).toBe('errors.unavailable');
    expect(appErrorKey({ kind: 'conflict', code: 'app.in_use' })).toBe('apps.errors.appInUse');
  });
});
