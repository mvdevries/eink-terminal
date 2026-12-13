import { Injectable, Signal, computed, inject, signal } from '@angular/core';
import { App, AppPackage } from '../../domain/apps/app';
import { MgmtError } from '../../domain/common/mgmt-error';
import { EntityId } from '../../domain/common/values';
import { AppRepository } from '../../domain/repositories/app-repository';
import { validatePackage } from '../apps/app-upload';
import { IDLE, Loadable } from '../loadable';
import { ToastsFeature } from '../toasts/toasts.feature';
import {
  FieldErrors,
  FormValue,
  FormValues,
  changedSecrets,
  emptySecretValues,
  initialSecretValues,
  initialSettingValues,
  toSettings,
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
  private readonly savedSecretValuesState = signal<FormValues>({});
  private readonly settingErrorsState = signal<FieldErrors>({});
  private readonly secretErrorsState = signal<FieldErrors>({});
  private readonly packageErrorState = signal<MgmtError | undefined>(undefined);

  readonly app: Signal<Loadable<App>> = this.appState.asReadonly();
  readonly saving: Signal<boolean> = this.savingState.asReadonly();
  readonly savingSecrets: Signal<boolean> = this.savingSecretsState.asReadonly();
  readonly uploading: Signal<boolean> = this.uploadingState.asReadonly();
  readonly removing: Signal<boolean> = this.removingState.asReadonly();
  readonly settingValues: Signal<FormValues> = this.settingValuesState.asReadonly();
  readonly secretValues: Signal<FormValues> = this.secretValuesState.asReadonly();
  readonly settingErrors: Signal<FieldErrors> = this.settingErrorsState.asReadonly();
  readonly secretErrors: Signal<FieldErrors> = this.secretErrorsState.asReadonly();
  readonly packageError: Signal<MgmtError | undefined> = this.packageErrorState.asReadonly();

  readonly removalBlocked = computed(() => {
    const state = this.appState();
    return state.status === 'loaded' && state.value.usedIn.length > 0;
  });

  async load(id: EntityId): Promise<void> {
    this.appState.set({ status: 'loading' });
    const result = await this.repository.get(id);
    if (!result.ok) {
      this.appState.set({ status: 'failed', error: result.error });
      this.toasts.showError(result.error);
      return;
    }
    this.applyApp(result.value);
    await this.loadSecrets(result.value);
  }

  setSettingValue(key: string, value: FormValue): void {
    this.settingValuesState.update((values) => ({ ...values, [key]: value }));
  }

  setSecretValue(key: string, value: FormValue): void {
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
      this.toasts.showError(result.error);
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
    const secrets = changedSecrets(
      app.secretsSchema,
      this.secretValuesState(),
      this.savedSecretValuesState(),
    );
    if (Object.keys(secrets).length === 0) {
      return false;
    }
    this.savingSecretsState.set(true);
    const result = await this.repository.updateSecrets(app.id, secrets);
    this.savingSecretsState.set(false);
    if (!result.ok) {
      this.toasts.showError(result.error);
      return false;
    }
    await this.refreshSecretKeys(app.id);
    await this.loadSecrets(app);
    this.toasts.show({ kind: 'success', messageKey: 'apps.toasts.secretsSaved' });
    return true;
  }

  async updatePackage(appPackage: AppPackage): Promise<boolean> {
    this.packageErrorState.set(undefined);
    const invalid = validatePackage(appPackage);
    if (invalid !== undefined) {
      this.packageErrorState.set(invalid);
      return false;
    }
    this.uploadingState.set(true);
    const result = await this.repository.upload(appPackage);
    this.uploadingState.set(false);
    if (!result.ok) {
      this.toasts.showError(result.error);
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
      this.toasts.showError(APP_IN_USE_ERROR);
      return false;
    }
    this.removingState.set(true);
    const result = await this.repository.remove(app.id);
    this.removingState.set(false);
    if (!result.ok) {
      this.toasts.showError(result.error);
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
    this.savedSecretValuesState.set(emptySecretValues(app.secretsSchema));
    this.settingErrorsState.set({});
    this.secretErrorsState.set({});
  }

  private async loadSecrets(app: App): Promise<void> {
    if (app.secretsSchema.length === 0) {
      return;
    }
    const result = await this.repository.getSecrets(app.id);
    if (!result.ok) {
      this.toasts.showError(result.error);
      return;
    }
    const values = initialSecretValues(app.secretsSchema, result.value);
    this.secretValuesState.set(values);
    this.savedSecretValuesState.set(values);
  }

  private async refreshSecretKeys(id: EntityId): Promise<void> {
    const result = await this.repository.get(id);
    if (result.ok) {
      this.appState.set({ status: 'loaded', value: result.value });
    }
  }
}
