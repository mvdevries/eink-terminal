import { ChangeDetectionStrategy, Component, input, output, signal } from '@angular/core';

@Component({
  selector: 'eink-secret-input',
  templateUrl: './secret-input.component.html',
  styleUrl: './secret-input.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SecretInputComponent {
  readonly controlId = input.required<string>();
  readonly value = input('');
  readonly showLabel = input.required<string>();
  readonly hideLabel = input.required<string>();
  readonly ariaLabel = input<string>();
  readonly valueChange = output<string>();

  protected readonly revealed = signal(false);

  protected toggle(): void {
    this.revealed.update((revealed) => !revealed);
  }

  protected change(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLInputElement) {
      this.valueChange.emit(target.value);
    }
  }
}
