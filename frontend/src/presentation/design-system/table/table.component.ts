import { ChangeDetectionStrategy, Component, input } from '@angular/core';

export type TableAlignment = 'start' | 'end' | 'center';

export interface TableColumn {
  readonly id: string;
  readonly label: string;
  readonly align?: TableAlignment;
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
}
