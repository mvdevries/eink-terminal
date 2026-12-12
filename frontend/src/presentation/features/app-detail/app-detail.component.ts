import { ChangeDetectionStrategy, Component, effect, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { appErrorKey } from '../../../application/apps/app-errors';
import { AppDetailFeature } from '../../../application/app-detail/app-detail.feature';
import {
  FieldErrors,
  FormValue,
  FormValues,
} from '../../../application/app-detail/settings-form';
import { App, SettingField } from '../../../domain/apps/app';
import { ButtonComponent } from '../../design-system/button/button.component';
import { ChoiceComponent } from '../../design-system/choice/choice.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { PillComponent } from '../../design-system/pill/pill.component';
import { SectionComponent } from '../../design-system/section/section.component';
import { LocalizedText } from '../../i18n/localized-text.service';

@Component({
  selector: 'eink-app-detail',
  imports: [
    TranslocoDirective,
    PageHeaderComponent,
    ButtonComponent,
    ChoiceComponent,
    FieldComponent,
    PanelComponent,
    PillComponent,
    SectionComponent,
  ],
  templateUrl: './app-detail.component.html',
  styleUrl: './app-detail.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppDetailComponent {
  readonly appId = input<string>();

  protected readonly feature = inject(AppDetailFeature);
  private readonly router = inject(Router);
  private readonly localized = inject(LocalizedText);

  protected readonly errorKey = appErrorKey;
  protected readonly confirmingDelete = signal(false);

  constructor() {
    effect(() => {
      const id = this.appId();
      if (id !== undefined) {
        void this.feature.load(id);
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
    const error = this.feature.uploadError();
    return error === undefined ? undefined : this.localized.translate(appErrorKey(error));
  }

  protected secretHelp(field: SettingField): string {
    return this.localized.translate(
      this.feature.isSecretSet(field.key) ? 'apps.detail.secretSet' : 'apps.detail.secretNotSet',
    );
  }

  protected optionsOf(field: SettingField): readonly string[] {
    return field.options ?? [];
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

  protected changeSecret(key: string, event: Event): void {
    const target = event.target;
    if (target instanceof HTMLInputElement) {
      this.feature.setSecretValue(key, target.value);
    }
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
