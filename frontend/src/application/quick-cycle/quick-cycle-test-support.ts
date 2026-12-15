import { Provider } from '@angular/core';
import { App, AppSecrets, AppSummary, View } from '../../domain/apps/app';
import { Result, failure, success } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { DEFAULT_QUICK_CYCLE, QuickCycle } from '../../domain/quick-cycle/quick-cycle';
import { AppRepository } from '../../domain/repositories/app-repository';
import { QuickCycleRepository } from '../../domain/repositories/quick-cycle-repository';

export function aQuickCycle(overrides: Partial<QuickCycle> = {}): QuickCycle {
  return { ...DEFAULT_QUICK_CYCLE, ...overrides };
}

export class FakeQuickCycleRepository extends QuickCycleRepository {
  stored: QuickCycle = aQuickCycle();
  getResult: Result<QuickCycle> | undefined;
  updateResult: Result<QuickCycle> | undefined;
  readonly updates: { deviceId: EntityId; cycle: QuickCycle }[] = [];

  override get(): Promise<Result<QuickCycle>> {
    return Promise.resolve(this.getResult ?? success(this.stored));
  }

  override update(deviceId: EntityId, cycle: QuickCycle): Promise<Result<QuickCycle>> {
    this.updates.push({ deviceId, cycle });
    if (this.updateResult !== undefined) {
      return Promise.resolve(this.updateResult);
    }
    this.stored = cycle;
    return Promise.resolve(success(cycle));
  }
}

export function aCatalogView(id: EntityId, name: string): View {
  return { id, key: id, name, template: 'full' };
}

export function aCatalogApp(id: EntityId, name: string, views: readonly View[]): App {
  return {
    id,
    slug: id,
    name,
    version: '1.0.0',
    status: 'ok',
    lastError: null,
    views,
    files: [],
    settingsSchema: [],
    secretsSchema: [],
    settings: null,
    secretKeysSet: [],
    source: { type: 'zip', originalFileName: `${id}.zip`, importedAt: '2026-01-01T00:00:00Z' },
    usedIn: [],
    dataTtlSeconds: null,
  };
}

function summaryOf(app: App): AppSummary {
  return {
    id: app.id,
    slug: app.slug,
    name: app.name,
    version: app.version,
    status: app.status,
    lastError: app.lastError,
    viewCount: app.views.length,
    usedInCount: 0,
    templates: ['full'],
  };
}

export class FakeCatalogAppRepository extends AppRepository {
  apps: readonly App[] = [];
  preview: Blob | undefined;
  previewRequests: EntityId[] = [];

  override list(): Promise<Result<readonly AppSummary[]>> {
    return Promise.resolve(success(this.apps.map(summaryOf)));
  }

  override get(id: EntityId): Promise<Result<App>> {
    const found = this.apps.find((app) => app.id === id);
    const result: Result<App> =
      found === undefined ? failure({ kind: 'notFound', code: 'app.not_found' }) : success(found);
    return Promise.resolve(result);
  }

  override getViewPreview(_appId: EntityId, viewId: EntityId): Promise<Result<Blob>> {
    this.previewRequests.push(viewId);
    const result: Result<Blob> =
      this.preview === undefined
        ? failure({ kind: 'notFound', code: 'app.not_found' })
        : success(this.preview);
    return Promise.resolve(result);
  }

  override upload(): Promise<Result<App>> {
    return Promise.resolve(failure({ kind: 'notImplemented', code: 'notImplemented' }));
  }

  override remove(): Promise<Result<void>> {
    return Promise.resolve(success(undefined));
  }

  override updateSettings(): Promise<Result<App>> {
    return Promise.resolve(failure({ kind: 'notImplemented', code: 'notImplemented' }));
  }

  override getSecrets(): Promise<Result<AppSecrets>> {
    return Promise.resolve(success({}));
  }

  override updateSecrets(): Promise<Result<void>> {
    return Promise.resolve(success(undefined));
  }
}

export function quickCycleProviders(
  cycles: FakeQuickCycleRepository = new FakeQuickCycleRepository(),
  apps: FakeCatalogAppRepository = new FakeCatalogAppRepository(),
): Provider[] {
  return [
    { provide: QuickCycleRepository, useValue: cycles },
    { provide: AppRepository, useValue: apps },
  ];
}
