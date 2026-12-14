import { Injectable, Signal, inject, signal } from '@angular/core';
import { SettingField, Template } from '../../domain/apps/app';
import { MgmtError } from '../../domain/common/mgmt-error';
import { EntityId, JsonValue } from '../../domain/common/values';
import { AppRepository } from '../../domain/repositories/app-repository';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';

export interface ViewOption {
  readonly viewId: EntityId;
  readonly viewName: string;
  readonly template: Template;
  readonly appId: EntityId;
  readonly appName: string;
  readonly appSlug: string;
  readonly settingsSchema: readonly SettingField[];
  readonly appSettings?: JsonValue | null;
  readonly hasPreview?: boolean;
}

function isRecord(value: JsonValue | null | undefined): value is Readonly<Record<string, JsonValue>> {
  return typeof value === 'object' && value !== null && !Array.isArray(value);
}

function asText(value: JsonValue): string {
  return typeof value === 'string' ? value : JSON.stringify(value);
}

export function appValueOf(option: ViewOption, field: SettingField): string | undefined {
  const settings = option.appSettings;
  const stored = isRecord(settings) && field.key in settings ? settings[field.key] : null;
  const value = stored ?? field.default;
  return value === null || value === '' ? undefined : asText(value);
}

@Injectable({ providedIn: 'root' })
export class ViewCatalog {
  private readonly repository = inject(AppRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly optionsState = signal<Loadable<readonly ViewOption[]>>(IDLE);

  readonly options: Signal<Loadable<readonly ViewOption[]>> = this.optionsState.asReadonly();

  async load(): Promise<void> {
    if (this.optionsState().status !== 'loaded') {
      this.optionsState.set({ status: 'loading' });
    }
    const summaries = await this.repository.list();
    if (!summaries.ok) {
      this.fail(summaries.error);
      return;
    }
    const apps = await Promise.all(
      summaries.value
        .filter((summary) => summary.status === 'ok')
        .map((summary) => this.repository.get(summary.id)),
    );
    const failed = apps.find((app) => !app.ok);
    if (failed !== undefined) {
      this.fail(failed.error);
      return;
    }
    const options = apps.flatMap((app) =>
      app.ok
        ? app.value.views.map((view) => ({
            viewId: view.id,
            viewName: view.name,
            template: view.template,
            appId: app.value.id,
            appName: app.value.name,
            appSlug: app.value.slug,
            settingsSchema: app.value.settingsSchema,
            appSettings: app.value.settings,
            hasPreview: view.hasPreview === true,
          }))
        : [],
    );
    this.optionsState.set({ status: 'loaded', value: options });
  }

  private fail(error: MgmtError): void {
    this.optionsState.set({ status: 'failed', error });
    this.toasts.showError(error);
  }
}
