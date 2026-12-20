import { TestBed } from '@angular/core/testing';
import { FakeCatalogAppRepository } from '../quick-cycle/quick-cycle-test-support';
import { AppRepository } from '../../domain/repositories/app-repository';
import { ViewOption } from './view-catalog';
import { ViewPreviews, previewsByApp } from './view-previews';

function anOption(viewId: string, hasPreview: boolean): ViewOption {
  return {
    viewId,
    viewName: viewId,
    template: 'full',
    appId: 'app-1',
    appName: 'App',
    appSlug: 'app',
    settingsSchema: [],
    hasPreview,
  };
}

describe('ViewPreviews', () => {
  let repository: FakeCatalogAppRepository;
  let previews: ViewPreviews;

  beforeEach(() => {
    repository = new FakeCatalogAppRepository();
    repository.preview = new Blob(['png'], { type: 'image/png' });
    Object.assign(URL, { createObjectURL: () => 'blob:preview', revokeObjectURL: () => undefined });
    TestBed.configureTestingModule({ providers: [{ provide: AppRepository, useValue: repository }] });
    previews = TestBed.inject(ViewPreviews);
  });

  it('given views with and without a preview when loading then only views with a preview are fetched', async () => {
    await previews.load([anOption('with', true), anOption('without', false)]);

    expect(repository.previewRequests).toEqual(['with']);
    expect([...previews.byViewId().keys()]).toEqual(['with']);
  });

  it('given a preview that was already loaded when loading again then it is not fetched twice', async () => {
    await previews.load([anOption('with', true)]);

    await previews.load([anOption('with', true)]);

    expect(repository.previewRequests).toEqual(['with']);
  });
});

describe('previewsByApp', () => {
  it('given views of several apps with loaded previews when grouping then each app gets the preview of its first view', () => {
    const options = [
      { appId: 'app-1', viewId: 'view-a', hasPreview: true },
      { appId: 'app-1', viewId: 'view-b', hasPreview: true },
      { appId: 'app-2', viewId: 'view-c', hasPreview: false },
    ];

    const byApp = previewsByApp(
      options,
      new Map([
        ['view-a', 'blob:a'],
        ['view-b', 'blob:b'],
      ]),
    );

    expect([...byApp.entries()]).toEqual([['app-1', 'blob:a']]);
  });
});
