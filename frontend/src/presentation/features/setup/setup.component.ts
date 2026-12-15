import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { AuthFeature } from '../../../application/auth/auth.feature';
import { passwordIssue } from '../../../application/auth/password-rules';
import { ButtonComponent } from '../../design-system/button/button.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { AuthLayoutComponent } from '../../design-system/auth-layout/auth-layout.component';
import { LocalizedText } from '../../i18n/localized-text.service';
import { ShowcaseFeature } from '../../../application/showcase/showcase.feature';

@Component({
  selector: 'eink-setup',
  imports: [TranslocoDirective, AuthLayoutComponent, FieldComponent, ButtonComponent],
  templateUrl: './setup.component.html',
  styleUrl: './setup.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SetupComponent implements OnInit {
  protected readonly showcase = inject(ShowcaseFeature);

  ngOnInit(): void {
    void this.showcase.load();
  }

  private readonly auth = inject(AuthFeature);
  private readonly router = inject(Router);
  private readonly localized = inject(LocalizedText);

  protected readonly name = signal('');
  protected readonly username = signal('');
  protected readonly password = signal('');
  protected readonly repeatPassword = signal('');
  protected readonly submitted = signal(false);
  protected readonly busy = this.auth.busy;

  protected readonly nameError = computed(() =>
    this.submitted() && this.name().trim() === ''
      ? this.localized.translate('auth.errors.nameRequired')
      : undefined,
  );

  protected readonly usernameError = computed(() =>
    this.submitted() && this.username().trim() === ''
      ? this.localized.translate('auth.errors.usernameRequired')
      : undefined,
  );

  protected readonly passwordError = computed(() =>
    this.submitted() && passwordIssue(this.password(), this.repeatPassword()) === 'tooShort'
      ? this.localized.translate('auth.errors.passwordTooShort')
      : undefined,
  );

  protected readonly repeatError = computed(() =>
    this.submitted() && passwordIssue(this.password(), this.repeatPassword()) === 'mismatch'
      ? this.localized.translate('auth.errors.passwordMismatch')
      : undefined,
  );

  constructor() {
    this.auth.clearError();
    void this.redirectWhenAlreadySetUp();
  }

  protected updateName(event: Event): void {
    this.name.set(this.valueOf(event));
  }

  protected updateUsername(event: Event): void {
    this.username.set(this.valueOf(event));
  }

  protected updatePassword(event: Event): void {
    this.password.set(this.valueOf(event));
  }

  protected updateRepeatPassword(event: Event): void {
    this.repeatPassword.set(this.valueOf(event));
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    this.submitted.set(true);
    if (this.hasLocalIssue()) {
      return;
    }
    const created = await this.auth.setUp({
      username: this.username().trim(),
      password: this.password(),
      name: this.name().trim(),
    });
    if (created) {
      await this.router.navigateByUrl('/overview');
    }
  }

  private hasLocalIssue(): boolean {
    return (
      this.name().trim() === '' ||
      this.username().trim() === '' ||
      passwordIssue(this.password(), this.repeatPassword()) !== undefined
    );
  }

  private valueOf(event: Event): string {
    return event.target instanceof HTMLInputElement ? event.target.value : '';
  }

  private async redirectWhenAlreadySetUp(): Promise<void> {
    await this.auth.loadStatus();
    const status = this.auth.status();
    if (status.status !== 'loaded' || status.value.setupRequired) {
      return;
    }
    await this.router.navigateByUrl(status.value.authenticated ? '/overview' : '/sign-in');
  }
}
