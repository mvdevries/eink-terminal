import { ChangeDetectionStrategy, Component, computed, effect, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { errorMessageKey } from '../../../application/errors/error-message-key';
import { AppDetailFeature } from '../../../application/app-detail/app-detail.feature';
import {
  DictionaryEntries,
  FieldErrors,
  FormValue,
  FormValues,
  isDictionaryField,
  isDictionaryValue,
} from '../../../application/app-detail/settings-form';
import { App, SettingField } from '../../../domain/apps/app';
import { ButtonComponent } from '../../design-system/button/button.component';
import { ChoiceComponent } from '../../design-system/choice/choice.component';
import { CodeEditorComponent } from '../../design-system/code-editor/code-editor.component';
import {
  DictionaryEditorComponent,
  DictionaryEditorLabels,
} from '../../design-system/dictionary-editor/dictionary-editor.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { PillComponent } from '../../design-system/pill/pill.component';
import { DevicePreviewComponent } from '../../design-system/device-preview/device-preview.component';
import { ViewPreviews } from '../../../application/block-editor/view-previews';
import { SecretInputComponent } from '../../design-system/secret-input/secret-input.component';
import { SectionComponent } from '../../design-system/section/section.component';
import { LocalizedText } from '../../i18n/localized-text.service';

@Component({
  selector: 'eink-app-detail',
  imports: [
    TranslocoDirective,
    PageHeaderComponent,
    ButtonComponent,
    ChoiceComponent,
    CodeEditorComponent,
    DictionaryEditorComponent,
    FieldComponent,
    SecretInputComponent,
    PanelComponent,
    PillComponent,
    SectionComponent,
    DevicePreviewComponent,
  ],
  templateUrl: './app-detail.component.html',
  styleUrl: './app-detail.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppDetailComponent {
  readonly appId = input<string>();

  protected readonly feature = inject(AppDetailFeature);
  protected readonly previews = inject(ViewPreviews);
  private readonly router = inject(Router);
  private readonly localized = inject(LocalizedText);

  protected readonly confirmingDelete = signal(false);
  protected readonly isDictionaryField = isDictionaryField;
  protected readonly dictionaryLabels = computed<DictionaryEditorLabels>(() => ({
    name: this.localized.translate('apps.detail.dictionary.name'),
    value: this.localized.translate('apps.detail.dictionary.value'),
    add: this.localized.translate('apps.detail.dictionary.add'),
    remove: this.localized.translate('apps.detail.dictionary.remove'),
    show: this.localized.translate('apps.detail.secretShow'),
    hide: this.localized.translate('apps.detail.secretHide'),
    empty: this.localized.translate('apps.detail.dictionary.empty'),
  }));

  constructor() {
    effect(() => {
      const id = this.appId();
      if (id !== undefined) {
        void this.feature.load(id);
      }
    });
    effect(() => {
      const app = this.feature.app();
      if (app.status === 'loaded') {
        void this.previews.load(
          app.value.views.map((view) => ({
            appId: app.value.id,
            viewId: view.id,
            hasPreview: view.hasPreview,
          })),
        );
      }
    });
  }

  protected title(app: App): string {
    return this.localized.translate('apps.detail.versionLine', { slug: app.slug, version: app.version });
  }

  protected textValue(values: FormValues, key: string): string {
    const value = values[key];
    return typeof value === 'string' ? value : '';
  }

  protected flagValue(values: FormValues, key: string): boolean {
    return values[key] === true;
  }

  protected errorText(errors: FieldErrors, key: string): string | undefined {
    const error = errors[key];
    return error === undefined ? undefined : this.localized.translate(error.key, error.parameters);
  }

  protected uploadErrorText(): string | undefined {
    const error = this.feature.packageError();
    return error === undefined ? undefined : this.localized.translate(errorMessageKey(error));
  }

  protected secretHelp(field: SettingField): string {
    return this.localized.translate(
      this.feature.isSecretSet(field.key) ? 'apps.detail.secretSet' : 'apps.detail.secretNotSet',
    );
  }

  protected optionsOf(field: SettingField): readonly string[] {
    return field.options ?? [];
  }

  protected offersEmptyOption(field: SettingField): boolean {
    return !field.required && field.default === null;
  }

  protected dictionaryValue(values: FormValues, key: string): DictionaryEntries {
    const value = values[key];
    return isDictionaryValue(value) ? value : [];
  }

  protected changeDictionarySetting(key: string, rows: DictionaryEntries): void {
    this.feature.setSettingValue(key, rows);
  }

  protected changeDictionarySecret(key: string, rows: DictionaryEntries): void {
    this.feature.setSecretValue(key, rows);
  }

  protected changeSettingText(key: string, value: string): void {
    this.feature.setSettingValue(key, value);
  }

  protected changeSecretText(key: string, value: string): void {
    this.feature.setSecretValue(key, value);
  }

  protected changeSetting(key: string, event: Event): void {
    const target = event.target;
    if (
      target instanceof HTMLInputElement ||
      target instanceof HTMLTextAreaElement ||
      target instanceof HTMLSelectElement
    ) {
      this.feature.setSettingValue(key, target.value);
    }
  }

  protected changeFlag(key: string, value: FormValue): void {
    this.feature.setSettingValue(key, value);
  }

  protected submitSettings(event: Event): void {
    event.preventDefault();
    void this.feature.saveSettings();
  }

  protected submitSecrets(event: Event): void {
    event.preventDefault();
    void this.feature.saveSecrets();
  }

  protected async chooseFile(event: Event): Promise<void> {
    const input = event.target;
    if (!(input instanceof HTMLInputElement)) {
      return;
    }
    const file = input.files?.item(0);
    input.value = '';
    if (file !== null && file !== undefined) {
      await this.feature.updatePackage({ fileName: file.name, content: file });
    }
  }

  protected askDelete(): void {
    this.confirmingDelete.set(true);
  }

  protected cancelDelete(): void {
    this.confirmingDelete.set(false);
  }

  protected async confirmDelete(): Promise<void> {
    const removed = await this.feature.remove();
    this.confirmingDelete.set(false);
    if (removed) {
      await this.router.navigate(['/apps']);
    }
  }
}
