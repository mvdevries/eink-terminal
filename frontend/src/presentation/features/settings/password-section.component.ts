import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { AuthFeature } from '../../../application/auth/auth.feature';
import { passwordIssue } from '../../../application/auth/password-rules';
import { ToastsFeature } from '../../../application/toasts/toasts.feature';
import { ButtonComponent } from '../../design-system/button/button.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { SectionComponent } from '../../design-system/section/section.component';
import { LocalizedText } from '../../i18n/localized-text.service';

@Component({
  selector: 'eink-password-section',
  imports: [TranslocoDirective, SectionComponent, PanelComponent, FieldComponent, ButtonComponent],
  templateUrl: './password-section.component.html',
  styleUrl: './password-section.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PasswordSectionComponent {
  private readonly auth = inject(AuthFeature);
  private readonly toasts = inject(ToastsFeature);
  private readonly localized = inject(LocalizedText);

  protected readonly currentPassword = signal('');
  protected readonly newPassword = signal('');
  protected readonly repeatPassword = signal('');
  protected readonly submitted = signal(false);
  protected readonly busy = this.auth.busy;

  protected readonly filled = computed(
    () => this.currentPassword() !== '' || this.newPassword() !== '' || this.repeatPassword() !== '',
  );

  protected readonly currentError = computed(() => {
    if (this.submitted() && this.currentPassword() === '') {
      return this.localized.translate('auth.errors.currentPasswordRequired');
    }
    return this.auth.error() === undefined
      ? undefined
      : this.localized.translate('auth.errors.currentPasswordIncorrect');
  });

  protected readonly newError = computed(() =>
    this.submitted() && passwordIssue(this.newPassword(), this.repeatPassword()) === 'tooShort'
      ? this.localized.translate('auth.errors.passwordTooShort')
      : undefined,
  );

  protected readonly repeatError = computed(() =>
    this.submitted() && passwordIssue(this.newPassword(), this.repeatPassword()) === 'mismatch'
      ? this.localized.translate('auth.errors.passwordMismatch')
      : undefined,
  );

  constructor() {
    this.auth.clearError();
  }

  protected updateCurrent(event: Event): void {
    this.currentPassword.set(this.valueOf(event));
  }

  protected updateNew(event: Event): void {
    this.newPassword.set(this.valueOf(event));
  }

  protected updateRepeat(event: Event): void {
    this.repeatPassword.set(this.valueOf(event));
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    this.submitted.set(true);
    if (this.hasLocalIssue()) {
      return;
    }
    const changed = await this.auth.changePassword({
      currentPassword: this.currentPassword(),
      newPassword: this.newPassword(),
    });
    if (changed) {
      this.reset();
      this.toasts.show({ kind: 'success', messageKey: 'auth.toasts.passwordChanged' });
    }
  }

  private hasLocalIssue(): boolean {
    return (
      this.currentPassword() === '' || passwordIssue(this.newPassword(), this.repeatPassword()) !== undefined
    );
  }

  private reset(): void {
    this.currentPassword.set('');
    this.newPassword.set('');
    this.repeatPassword.set('');
    this.submitted.set(false);
  }

  private valueOf(event: Event): string {
    return event.target instanceof HTMLInputElement ? event.target.value : '';
  }
}
