import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Params, RouterLink } from '@angular/router';

export type ButtonVariant = 'primary' | 'secondary' | 'danger' | 'add' | 'link';

export type ButtonType = 'button' | 'submit';

@Component({
  selector: 'eink-button',
  imports: [RouterLink, NgTemplateOutlet],
  templateUrl: './button.component.html',
  styleUrl: './button.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ButtonComponent {
  readonly variant = input<ButtonVariant>('secondary');
  readonly type = input<ButtonType>('button');
  readonly busy = input(false);
  readonly disabled = input(false);
  readonly route = input<string>();
  readonly label = input<string>();
  readonly queryParams = input<Params>();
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
