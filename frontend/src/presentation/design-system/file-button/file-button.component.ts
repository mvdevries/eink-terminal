import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { ButtonComponent, ButtonVariant } from '../button/button.component';

@Component({
  selector: 'eink-file-button',
  imports: [ButtonComponent],
  templateUrl: './file-button.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FileButtonComponent {
  readonly accept = input.required<string>();
  readonly variant = input<ButtonVariant>('secondary');
  readonly busy = input(false);
  readonly fileChosen = output<File>();

  protected emitChosenFile(event: Event): void {
    const picker = event.target;
    if (!(picker instanceof HTMLInputElement)) {
      return;
    }
    const file = picker.files?.item(0);
    picker.value = '';
    if (file !== null && file !== undefined) {
      this.fileChosen.emit(file);
    }
  }
}
