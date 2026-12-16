import { elementOf, renderComponent } from '../render-component';
import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { TableColumn, TableComponent, cardRoleOf } from './table.component';

const columns: readonly TableColumn[] = [
  { id: 'name', label: 'Name' },
  { id: 'status', label: 'Status', align: 'end' },
];

describe('TableComponent', () => {
  it('given columns when rendered then each is a column header with its alignment', () => {
    const fixture = renderComponent(TableComponent, { columns });

    const heads = elementOf(fixture).querySelectorAll<HTMLElement>('th');

    expect(Array.from(heads).map((head) => head.textContent)).toEqual(['Name', 'Status']);
    expect(heads[0]?.dataset['align']).toBe('start');
    expect(heads[1]?.dataset['align']).toBe('end');
    expect(heads[0]?.getAttribute('scope')).toBe('col');
  });

  it('given a caption when rendered then it is present for assistive technology', () => {
    const fixture = renderComponent(TableComponent, { columns, caption: 'Apps' });

    expect(elementOf(fixture).querySelector('caption')?.textContent.trim()).toBe('Apps');
  });

  it('given no caption when rendered then there is no caption', () => {
    const fixture = renderComponent(TableComponent, { columns });

    expect(elementOf(fixture).querySelector('caption')).toBeNull();
  });

  it('given rendered rows when the view settles then each cell carries its column label and card role', async () => {
    const fixture = TestBed.createComponent(TableHost);
    fixture.detectChanges();
    await fixture.whenStable();

    const cells = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('td'));

    expect(cells.map((cell) => cell.dataset['label'])).toEqual(['Name', 'Status', 'Name', 'Status']);
    expect(cells.map((cell) => cell.dataset['card'])).toEqual(['title', 'actions', 'title', 'actions']);
  });
});

describe('cardRoleOf', () => {
  it('given the first column without a role when resolved then it is the title', () => {
    expect(cardRoleOf({ id: 'name', label: 'Name' }, 0)).toBe('title');
  });

  it('given a later column without a role when resolved then it is a field', () => {
    expect(cardRoleOf({ id: 'status', label: 'Status' }, 1)).toBe('field');
  });

  it('given a column with a role when resolved then that role wins', () => {
    expect(cardRoleOf({ id: 'monday', label: 'Mo', card: 'inline' }, 0)).toBe('inline');
  });
});

@Component({
  imports: [TableComponent],
  template: `<eink-table [columns]="columns">
    @for (row of rows; track row) {
      <tr>
        <td>{{ row }}</td>
        <td>ok</td>
      </tr>
    }
  </eink-table>`,
})
class TableHost {
  protected readonly columns: readonly TableColumn[] = [
    { id: 'name', label: 'Name' },
    { id: 'status', label: 'Status', card: 'actions' },
  ];
  protected readonly rows = ['one', 'two'];
}
