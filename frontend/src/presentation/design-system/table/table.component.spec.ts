import { elementOf, renderComponent } from '../render-component';
import { TableColumn, TableComponent } from './table.component';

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

    expect(elementOf(fixture).querySelector('caption')?.textContent?.trim()).toBe('Apps');
  });

  it('given no caption when rendered then there is no caption', () => {
    const fixture = renderComponent(TableComponent, { columns });

    expect(elementOf(fixture).querySelector('caption')).toBeNull();
  });
});
