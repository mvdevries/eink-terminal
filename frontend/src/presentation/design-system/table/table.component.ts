import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  afterEveryRender,
  inject,
  input,
} from '@angular/core';

export type TableAlignment = 'start' | 'end' | 'center';

export type TableCardRole = 'title' | 'field' | 'wide' | 'inline' | 'actions';

export interface TableColumn {
  readonly id: string;
  readonly label: string;
  readonly align?: TableAlignment;
  readonly card?: TableCardRole;
}

export function cardRoleOf(column: TableColumn, index: number): TableCardRole {
  return column.card ?? (index === 0 ? 'title' : 'field');
}

function setAttributeWhenChanged(element: Element, name: string, value: string): void {
  if (element.getAttribute(name) !== value) {
    element.setAttribute(name, value);
  }
}

@Component({
  selector: 'eink-table',
  templateUrl: './table.component.html',
  styleUrl: './table.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TableComponent {
  readonly columns = input.required<readonly TableColumn[]>();
  readonly caption = input<string>();

  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);

  constructor() {
    afterEveryRender({
      write: () => {
        this.describeCellsForCardLayout();
      },
    });
  }

  private describeCellsForCardLayout(): void {
    const columns = this.columns();
    for (const row of Array.from(this.host.nativeElement.querySelectorAll('tbody > tr'))) {
      Array.from(row.children).forEach((cell, index) => {
        const column = columns[index];
        if (column) {
          setAttributeWhenChanged(cell, 'data-label', column.label);
          setAttributeWhenChanged(cell, 'data-card', cardRoleOf(column, index));
        }
      });
    }
  }
}
