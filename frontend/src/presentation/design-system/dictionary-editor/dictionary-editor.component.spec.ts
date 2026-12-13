import { elementOf, renderComponent, requireElement } from '../render-component';
import {
  DictionaryEditorComponent,
  DictionaryEditorLabels,
  DictionaryRow,
} from './dictionary-editor.component';

const LABELS: DictionaryEditorLabels = {
  name: 'Name',
  value: 'Value',
  add: 'Add row',
  remove: 'Remove',
  show: 'Show value',
  hide: 'Hide value',
  empty: 'No rows yet.',
};

const ROWS: readonly DictionaryRow[] = [
  { name: 'Work', value: 'https://example.com/a.ics' },
  { name: 'Home', value: 'https://example.com/b.ics' },
];

function render(inputs: Record<string, unknown>) {
  const fixture = renderComponent(DictionaryEditorComponent, {
    controlId: 'feeds',
    labels: LABELS,
    ...inputs,
  });
  const emitted: (readonly DictionaryRow[])[] = [];
  fixture.componentInstance.rowsChange.subscribe((rows) => emitted.push(rows));
  return { fixture, emitted, root: elementOf(fixture) };
}

function buttonWithText(root: HTMLElement, text: string): HTMLButtonElement {
  const button = [...root.querySelectorAll('button')].find(
    (candidate) => candidate.textContent.trim() === text,
  );
  if (button === undefined) {
    throw new Error(`Expected a button with ${text}`);
  }
  return button;
}

describe('DictionaryEditorComponent', () => {
  it('given no rows when rendered then the empty text shows', () => {
    const { root } = render({ rows: [] });

    expect(root.textContent).toContain('No rows yet.');
  });

  it('given rows when rendered then each row shows its name and the first name carries the control id', () => {
    const { root } = render({ rows: ROWS });

    const names = [...root.querySelectorAll<HTMLInputElement>('.row > input:first-child')].map(
      (input) => input.value,
    );
    expect(names).toEqual(['Work', 'Home']);
    expect(requireElement(root, '#feeds')).toBeTruthy();
  });

  it('given rows when adding then an empty row is appended', () => {
    const { root, emitted } = render({ rows: ROWS });

    buttonWithText(root, 'Add row').click();

    expect(emitted.at(-1)).toEqual([...ROWS, { name: '', value: '' }]);
  });

  it('given rows when removing the first then only the second remains', () => {
    const { root, emitted } = render({ rows: ROWS });

    buttonWithText(root, 'Remove').click();

    expect(emitted.at(-1)).toEqual([ROWS[1]]);
  });

  it('given a masked editor when rendered then the values use the secret input', () => {
    const { root } = render({ rows: ROWS, masked: true });

    expect(root.querySelectorAll('eink-secret-input').length).toBe(2);
    expect(requireElement(root, 'eink-secret-input input').getAttribute('type')).toBe('password');
  });

  it('given a name edit when typing then the row gets the new name', () => {
    const { root, emitted } = render({ rows: ROWS });
    const input = requireElement(root, '#feeds') as HTMLInputElement;

    input.value = 'Office';
    input.dispatchEvent(new Event('input'));

    expect(emitted.at(-1)?.[0]).toEqual({ name: 'Office', value: 'https://example.com/a.ics' });
  });
});
