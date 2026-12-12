import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { Toast, ToastsFeature } from '../../../application/toasts/toasts.feature';
import { LocalizedText } from '../../i18n/localized-text.service';

@Component({
  selector: 'eink-toast-host',
  imports: [TranslocoDirective],
  templateUrl: './toast-host.component.html',
  styleUrl: './toast-host.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ToastHostComponent {
  private readonly localized = inject(LocalizedText);

  protected readonly feature = inject(ToastsFeature);
  protected readonly toasts = this.feature.toasts;

  protected message(toast: Toast): string {
    return this.localized.translate(toast.messageKey, toast.parameters);
  }
}
