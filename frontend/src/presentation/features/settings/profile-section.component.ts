import { ChangeDetectionStrategy, Component, computed, effect, inject, signal } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { AuthFeature } from '../../../application/auth/auth.feature';
import { ButtonComponent } from '../../design-system/button/button.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { SectionComponent } from '../../design-system/section/section.component';
import { LanguageSelection } from '../../i18n/language-selection';
import { LocalizedText } from '../../i18n/localized-text.service';
import { ThemeSelection } from '../../theme/theme-selection';
import { LanguageOption } from '../../../application/interfaces/language-provider';

@Component({
  selector: 'eink-profile-section',
  imports: [TranslocoDirective, SectionComponent, PanelComponent, FieldComponent, ButtonComponent],
  templateUrl: './profile-section.component.html',
  styleUrl: './password-section.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProfileSectionComponent {
  private readonly auth = inject(AuthFeature);
  private readonly localized = inject(LocalizedText);
  private readonly languageSelection = inject(LanguageSelection);
  private readonly themeSelection = inject(ThemeSelection);

  protected readonly name = signal('');
  protected readonly submitted = signal(false);
  protected readonly busy = this.auth.busy;
  protected readonly languages = signal<readonly LanguageOption[]>([]);
  protected readonly activeLanguage = this.languageSelection.activeLanguage;
  protected readonly themes = this.themeSelection.choices;
  protected readonly activeTheme = this.themeSelection.activeTheme;

  protected readonly storedName = computed(() => {
    const status = this.auth.status();
    return status.status === 'loaded' ? (status.value.name ?? '') : '';
  });

  protected readonly changed = computed(() => this.name().trim() !== this.storedName());

  protected readonly nameError = computed(() =>
    this.submitted() && this.name().trim() === ''
      ? this.localized.translate('auth.errors.nameRequired')
      : undefined,
  );

  constructor() {
    effect(() => {
      this.name.set(this.storedName());
    });
    void this.loadLanguages();
  }

  protected chooseLanguage(event: Event): void {
    if (event.target instanceof HTMLSelectElement) {
      void this.languageSelection.choose(event.target.value);
    }
  }

  protected chooseTheme(event: Event): void {
    if (event.target instanceof HTMLSelectElement) {
      this.themeSelection.choose(event.target.value);
    }
  }

  private async loadLanguages(): Promise<void> {
    this.languages.set(await this.languageSelection.availableLanguages());
  }

  protected updateName(event: Event): void {
    this.name.set(event.target instanceof HTMLInputElement ? event.target.value : '');
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    this.submitted.set(true);
    if (this.name().trim() === '') {
      return;
    }
    const renamed = await this.auth.rename(this.name().trim());
    if (renamed) {
      this.submitted.set(false);
    }
  }
}
