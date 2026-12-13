import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { ButtonComponent } from '../button/button.component';
import { SecretInputComponent } from '../secret-input/secret-input.component';

export interface DictionaryRow {
  readonly name: string;
  readonly value: string;
}

export interface DictionaryEditorLabels {
  readonly name: string;
  readonly value: string;
  readonly add: string;
  readonly remove: string;
  readonly show: string;
  readonly hide: string;
  readonly empty: string;
}

@Component({
  selector: 'eink-dictionary-editor',
  imports: [ButtonComponent, SecretInputComponent],
  templateUrl: './dictionary-editor.component.html',
  styleUrl: './dictionary-editor.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DictionaryEditorComponent {
  readonly controlId = input.required<string>();
  readonly rows = input<readonly DictionaryRow[]>([]);
  readonly labels = input.required<DictionaryEditorLabels>();
  readonly masked = input(false);
  readonly rowsChange = output<readonly DictionaryRow[]>();

  protected nameId(index: number): string {
    return index === 0 ? this.controlId() : `${this.controlId()}-name-${String(index)}`;
  }

  protected valueId(index: number): string {
    return `${this.controlId()}-value-${String(index)}`;
  }

  protected addRow(): void {
    this.rowsChange.emit([...this.rows(), { name: '', value: '' }]);
  }

  protected removeRow(index: number): void {
    this.rowsChange.emit(this.rows().filter((_, position) => position !== index));
  }

  protected changeName(index: number, event: Event): void {
    const target = event.target;
    if (target instanceof HTMLInputElement) {
      this.replaceRow(index, { name: target.value });
    }
  }

  protected changeValue(index: number, value: string): void {
    this.replaceRow(index, { value });
  }

  protected changeValueFromInput(index: number, event: Event): void {
    const target = event.target;
    if (target instanceof HTMLInputElement) {
      this.replaceRow(index, { value: target.value });
    }
  }

  private replaceRow(index: number, change: Partial<DictionaryRow>): void {
    this.rowsChange.emit(
      this.rows().map((row, position) => (position === index ? { ...row, ...change } : row)),
    );
  }
}
