import { ChangeDetectionStrategy, Component } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';

@Component({
  selector: 'eink-sign-in',
  imports: [TranslocoDirective, PageHeaderComponent],
  templateUrl: './sign-in.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SignInComponent {}
