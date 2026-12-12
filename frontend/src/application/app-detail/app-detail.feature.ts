import { Injectable, Signal, computed, inject, signal } from '@angular/core';
import { App, AppPackage } from '../../domain/apps/app';
import { MgmtError } from '../../domain/common/mgmt-error';
import { EntityId } from '../../domain/common/values';
import { AppRepository } from '../../domain/repositories/app-repository';
import { appErrorKey } from '../apps/app-errors';
import { validatePackage } from '../apps/app-upload';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';
import {
  FieldErrors,
  FormValue,
  FormValues,
  emptySecretValues,
  initialSettingValues,
  toSettings,
  typedSecrets,
  validateSecrets,
  validateSettings,
} from './settings-form';

const APP_IN_USE_ERROR: MgmtError = { kind: 'conflict', code: 'app.in_use' };

@Injectable({ providedIn: 'root' })
export class AppDetailFeature {
  private readonly repository = inject(AppRepository);
  private readonly toasts = inject(ToastsFeature);
  private readonly appState = signal<Loadable<App>>(IDLE);
  private readonly savingState = signal(false);
  private readonly savingSecretsState = signal(false);
  private readonly uploadingState = signal(false);
  private readonly removingState = signal(false);
  private readonly settingValuesState = signal<FormValues>({});
  private readonly secretValuesState = signal<FormValues>({});
  private readonly settingErrorsState = signal<FieldErrors>({});
  private readonly secretErrorsState = signal<FieldErrors>({});
  private readonly uploadErrorState = signal<MgmtError | undefined>(undefined);

  readonly app: Signal<Loadable<App>> = this.appState.asReadonly();
  readonly saving: Signal<boolean> = this.savingState.asReadonly();
  readonly savingSecrets: Signal<boolean> = this.savingSecretsState.asReadonly();
  readonly uploading: Signal<boolean> = this.uploadingState.asReadonly();
  readonly removing: Signal<boolean> = this.removingState.asReadonly();
  readonly settingValues: Signal<FormValues> = this.settingValuesState.asReadonly();
  readonly secretValues: Signal<FormValues> = this.secretValuesState.asReadonly();
  readonly settingErrors: Signal<FieldErrors> = this.settingErrorsState.asReadonly();
  readonly secretErrors: Signal<FieldErrors> = this.secretErrorsState.asReadonly();
  readonly uploadError: Signal<MgmtError | undefined> = this.uploadErrorState.asReadonly();

  readonly removalBlocked = computed(() => {
    const state = this.appState();
    return state.status === 'loaded' && state.value.usedIn.length > 0;
  });

  async load(id: EntityId): Promise<void> {
    this.appState.set({ status: 'loading' });
    const result = await this.repository.get(id);
    if (!result.ok) {
      this.appState.set({ status: 'failed', error: result.error });
      return;
    }
    this.applyApp(result.value);
  }

  setSettingValue(key: string, value: FormValue): void {
    this.settingValuesState.update((values) => ({ ...values, [key]: value }));
  }

  setSecretValue(key: string, value: string): void {
    this.secretValuesState.update((values) => ({ ...values, [key]: value }));
  }

  isSecretSet(key: string): boolean {
    const state = this.appState();
    return state.status === 'loaded' && state.value.secretKeysSet.includes(key);
  }

  async saveSettings(): Promise<boolean> {
    const app = this.loadedApp();
    if (app === undefined) {
      return false;
    }
    const errors = validateSettings(app.settingsSchema, this.settingValuesState());
    this.settingErrorsState.set(errors);
    if (Object.keys(errors).length > 0) {
      return false;
    }
    this.savingState.set(true);
    const result = await this.repository.updateSettings(
      app.id,
      toSettings(app.settingsSchema, this.settingValuesState()),
    );
    this.savingState.set(false);
    if (!result.ok) {
      this.showError(result.error);
      return false;
    }
    this.applyApp(result.value);
    this.toasts.show({ kind: 'success', messageKey: 'apps.toasts.settingsSaved' });
    return true;
  }

  async saveSecrets(): Promise<boolean> {
    const app = this.loadedApp();
    if (app === undefined) {
      return false;
    }
    const errors = validateSecrets(app.secretsSchema, this.secretValuesState(), app.secretKeysSet);
    this.secretErrorsState.set(errors);
    if (Object.keys(errors).length > 0) {
      return false;
    }
    const secrets = typedSecrets(this.secretValuesState());
    if (Object.keys(secrets).length === 0) {
      return false;
    }
    this.savingSecretsState.set(true);
    const result = await this.repository.updateSecrets(app.id, secrets);
    this.savingSecretsState.set(false);
    if (!result.ok) {
      this.showError(result.error);
      return false;
    }
    this.secretValuesState.set(emptySecretValues(app.secretsSchema));
    await this.refreshSecretKeys(app.id);
    this.toasts.show({ kind: 'success', messageKey: 'apps.toasts.secretsSaved' });
    return true;
  }

  async updatePackage(appPackage: AppPackage): Promise<boolean> {
    this.uploadErrorState.set(undefined);
    const invalid = validatePackage(appPackage);
    if (invalid !== undefined) {
      this.uploadErrorState.set(invalid);
      return false;
    }
    this.uploadingState.set(true);
    const result = await this.repository.upload(appPackage);
    this.uploadingState.set(false);
    if (!result.ok) {
      this.uploadErrorState.set(result.error);
      this.showError(result.error);
      return false;
    }
    this.applyApp(result.value);
    this.toasts.show({
      kind: 'success',
      messageKey: 'apps.toasts.updated',
      parameters: { version: result.value.version },
    });
    return true;
  }

  async remove(): Promise<boolean> {
    const app = this.loadedApp();
    if (app === undefined) {
      return false;
    }
    if (app.usedIn.length > 0) {
      this.showError(APP_IN_USE_ERROR);
      return false;
    }
    this.removingState.set(true);
    const result = await this.repository.remove(app.id);
    this.removingState.set(false);
    if (!result.ok) {
      this.showError(result.error);
      return false;
    }
    this.toasts.show({ kind: 'success', messageKey: 'apps.toasts.deleted', parameters: { name: app.name } });
    return true;
  }

  private loadedApp(): App | undefined {
    const state = this.appState();
    return state.status === 'loaded' ? state.value : undefined;
  }

  private applyApp(app: App): void {
    this.appState.set({ status: 'loaded', value: app });
    this.settingValuesState.set(initialSettingValues(app.settingsSchema, app.settings));
    this.secretValuesState.set(emptySecretValues(app.secretsSchema));
    this.settingErrorsState.set({});
    this.secretErrorsState.set({});
  }

  private async refreshSecretKeys(id: EntityId): Promise<void> {
    const result = await this.repository.get(id);
    if (result.ok) {
      this.appState.set({ status: 'loaded', value: result.value });
    }
  }

  private showError(error: MgmtError): void {
    this.toasts.show({ kind: 'error', messageKey: appErrorKey(error) });
  }
}
