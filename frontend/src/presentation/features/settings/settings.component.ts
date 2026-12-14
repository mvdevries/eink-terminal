import { ChangeDetectionStrategy, Component, computed, effect, inject, signal } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { ViewCatalog, ViewOption } from '../../../application/block-editor/view-catalog';
import {
  SETTINGS_LIMITS,
  ScreenDraft,
  ScreenField,
  SettingsDraft,
  SettingsErrorCode,
  SettingsErrors,
  SettingsField,
  SettingsTextField,
  DEFAULT_SCREEN,
  hasChanges,
  hasErrors,
  toChange,
  toDraft,
  validateSettingsDraft,
} from '../../../application/settings/settings-validation';
import { SettingsFeature } from '../../../application/settings/settings.feature';
import { Settings } from '../../../domain/settings/settings';
import { ButtonComponent } from '../../design-system/button/button.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';
import { SectionComponent } from '../../design-system/section/section.component';
import { LocalizedText } from '../../i18n/localized-text.service';
import { ApiTokensSectionComponent } from './api-tokens-section.component';
import { PasswordSectionComponent } from './password-section.component';
import { ProfileSectionComponent } from './profile-section.component';
import { ScreenChoiceComponent } from './screen-choice.component';

const EMPTY_DRAFT: SettingsDraft = {
  refreshMinSeconds: '',
  refreshMaxSeconds: '',
  retentionHours: '',
  timeZone: '',
  sleepScreen: DEFAULT_SCREEN,
  nothingScheduledScreen: DEFAULT_SCREEN,
};

const NO_ERRORS: SettingsErrors = {};
const NO_OPTIONS: readonly ViewOption[] = [];

@Component({
  selector: 'eink-settings',
  imports: [
    TranslocoDirective,
    PageHeaderComponent,
    SectionComponent,
    FieldComponent,
    ButtonComponent,
    EmptyStateComponent,
    ScreenChoiceComponent,
    ProfileSectionComponent,
    PasswordSectionComponent,
    ApiTokensSectionComponent,
  ],
  templateUrl: './settings.component.html',
  styleUrl: './settings.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SettingsComponent {
  private readonly feature = inject(SettingsFeature);
  private readonly catalog = inject(ViewCatalog);
  private readonly text = inject(LocalizedText);
  private readonly draftState = signal<SettingsDraft>(EMPTY_DRAFT);
  private readonly submitAttempted = signal(false);
  private seeded = false;

  protected readonly settings = this.feature.settings;
  protected readonly saving = this.feature.saving;
  protected readonly draft = this.draftState.asReadonly();
  protected readonly limits = SETTINGS_LIMITS;
  protected readonly validationParameters = {
    min: SETTINGS_LIMITS.refreshMinSeconds,
    max: SETTINGS_LIMITS.refreshMaxSeconds,
    retentionMin: SETTINGS_LIMITS.retentionMinHours,
    retentionMax: SETTINGS_LIMITS.retentionMaxHours,
  };

  protected readonly loadedSettings = computed<Settings | undefined>(() => {
    const state = this.settings();
    return state.status === 'loaded' ? state.value : undefined;
  });

  protected readonly viewOptions = computed<readonly ViewOption[]>(() => {
    const state = this.catalog.options();
    return state.status === 'loaded' ? state.value : NO_OPTIONS;
  });

  protected readonly changed = computed(() => {
    const stored = this.loadedSettings();
    return stored !== undefined && hasChanges(this.draftState(), stored);
  });

  protected readonly errors = computed<SettingsErrors>(() => {
    const errors = validateSettingsDraft(this.draftState());
    return this.submitAttempted() ? errors : NO_ERRORS;
  });

  protected readonly timeZones = computed<readonly string[]>(() => {
    const current = this.draftState().timeZone;
    const known = Intl.supportedValuesOf('timeZone');
    return current === '' || known.includes(current) ? known : [current, ...known];
  });

  constructor() {
    void this.feature.load();
    void this.catalog.load();
    effect(() => {
      this.seedDraft(this.loadedSettings());
    });
  }

  protected errorText(field: SettingsField): string | undefined {
    const code: SettingsErrorCode | undefined = this.errors()[field];
    return code === undefined
      ? undefined
      : this.text.translate(`settings.validation.${code}`, this.validationParameters);
  }

  protected submit(event: Event): void {
    event.preventDefault();
    void this.save();
  }

  protected update(field: SettingsTextField, event: Event): void {
    const target = event.target;
    if (target instanceof HTMLInputElement || target instanceof HTMLSelectElement) {
      this.draftState.update((draft) => ({ ...draft, [field]: target.value }));
    }
  }

  protected chooseScreen(field: ScreenField, screen: ScreenDraft): void {
    this.draftState.update((draft) => ({ ...draft, [field]: screen }));
  }

  protected retry(): void {
    void this.feature.load();
  }

  private async save(): Promise<void> {
    this.submitAttempted.set(true);
    const draft = this.draftState();
    if (hasErrors(validateSettingsDraft(draft))) {
      return;
    }
    const saved = await this.feature.save(toChange(draft));
    if (saved) {
      this.submitAttempted.set(false);
    }
  }

  private seedDraft(settings: Settings | undefined): void {
    if (settings !== undefined && !this.seeded) {
      this.seeded = true;
      this.draftState.set(toDraft(settings));
    }
  }
}
