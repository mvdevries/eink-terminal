import { ChangeDetectionStrategy, Component, computed, input, model } from '@angular/core';

export type ChoiceKind = 'checkbox' | 'radio' | 'card';

@Component({
  selector: 'eink-choice',
  templateUrl: './choice.component.html',
  styleUrl: './choice.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChoiceComponent {
  readonly kind = input<ChoiceKind>('checkbox');
  readonly label = input.required<string>();
  readonly description = input<string>();
  readonly name = input<string>();
  readonly value = input<string>();
  readonly disabled = input(false);
  readonly checked = model(false);

  protected readonly inputType = computed(() => (this.kind() === 'checkbox' ? 'checkbox' : 'radio'));

  protected handleChange(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLInputElement) {
      this.checked.set(target.checked);
    }
  }
}
