import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

@Component({
  selector: 'eink-field',
  templateUrl: './field.component.html',
  styleUrl: './field.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FieldComponent {
  readonly controlId = input.required<string>();
  readonly label = input.required<string>();
  readonly helpText = input<string>();
  readonly errorText = input<string>();
  readonly readonly = input(false);

  protected readonly helpId = computed(() => `${this.controlId()}-help`);
  protected readonly errorId = computed(() => `${this.controlId()}-error`);
}
