import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

export type ButtonVariant = 'primary' | 'secondary' | 'danger' | 'add' | 'link';

export type ButtonType = 'button' | 'submit';

@Component({
  selector: 'eink-button',
  templateUrl: './button.component.html',
  styleUrl: './button.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ButtonComponent {
  readonly variant = input<ButtonVariant>('secondary');
  readonly type = input<ButtonType>('button');
  readonly busy = input(false);
  readonly disabled = input(false);
  readonly activated = output();

  protected handleClick(event: Event): void {
    if (this.busy() || this.disabled()) {
      event.preventDefault();
      event.stopPropagation();
      return;
    }
    this.activated.emit();
  }
}
