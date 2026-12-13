import {
  ChangeDetectionStrategy,
  Component,
  computed,
  input,
  output,
  viewChild,
  ElementRef,
} from '@angular/core';
import { tokenizeJson } from './json-tokens';

@Component({
  selector: 'eink-code-editor',
  templateUrl: './code-editor.component.html',
  styleUrl: './code-editor.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CodeEditorComponent {
  readonly controlId = input.required<string>();
  readonly value = input('');
  readonly rows = input(8);
  readonly valueChange = output<string>();

  private readonly highlight = viewChild.required<ElementRef<HTMLElement>>('highlight');

  protected readonly tokens = computed(() => tokenizeJson(this.value()));

  protected change(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLTextAreaElement) {
      this.valueChange.emit(target.value);
    }
  }

  protected syncScroll(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLTextAreaElement) {
      const highlight = this.highlight().nativeElement;
      highlight.scrollTop = target.scrollTop;
      highlight.scrollLeft = target.scrollLeft;
    }
  }
}
