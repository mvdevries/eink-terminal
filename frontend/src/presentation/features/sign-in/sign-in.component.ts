import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { AuthFeature } from '../../../application/auth/auth.feature';
import { ButtonComponent } from '../../design-system/button/button.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { AuthLayoutComponent } from '../../design-system/auth-layout/auth-layout.component';
import { ShowcaseFeature } from '../../../application/showcase/showcase.feature';

@Component({
  selector: 'eink-sign-in',
  imports: [TranslocoDirective, AuthLayoutComponent, FieldComponent, ButtonComponent],
  templateUrl: './sign-in.component.html',
  styleUrl: './sign-in.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SignInComponent implements OnInit {
  protected readonly showcase = inject(ShowcaseFeature);

  ngOnInit(): void {
    void this.showcase.load();
  }

  private readonly auth = inject(AuthFeature);
  private readonly router = inject(Router);

  protected readonly username = signal('');
  protected readonly password = signal('');
  protected readonly busy = this.auth.busy;

  constructor() {
    this.auth.clearError();
    void this.redirectWhenNotApplicable();
  }

  protected updateUsername(event: Event): void {
    this.username.set(this.valueOf(event));
  }

  protected updatePassword(event: Event): void {
    this.password.set(this.valueOf(event));
  }

  protected async submit(event: Event): Promise<void> {
    event.preventDefault();
    const signedIn = await this.auth.signIn({ username: this.username().trim(), password: this.password() });
    if (signedIn) {
      await this.router.navigateByUrl('/overview');
    }
  }

  private valueOf(event: Event): string {
    return event.target instanceof HTMLInputElement ? event.target.value : '';
  }

  private async redirectWhenNotApplicable(): Promise<void> {
    await this.auth.loadStatus();
    const status = this.auth.status();
    if (status.status !== 'loaded') {
      return;
    }
    if (status.value.setupRequired) {
      await this.router.navigateByUrl('/setup');
    } else if (status.value.authenticated) {
      await this.router.navigateByUrl('/overview');
    }
  }
}
