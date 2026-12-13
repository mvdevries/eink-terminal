import { elementOf, renderComponent, requireElement } from '../render-component';
import { CodeEditorComponent } from './code-editor.component';

describe('CodeEditorComponent', () => {
  it('given json when rendered then the highlight shows the tokens by kind and the textarea holds the text', () => {
    const fixture = renderComponent(CodeEditorComponent, { controlId: 'setting-rooms', value: '{"a": 1}' });
    const root = elementOf(fixture);

    expect((requireElement(root, 'textarea') as HTMLTextAreaElement).value).toBe('{"a": 1}');
    expect(requireElement(root, '[data-kind="key"]').textContent).toBe('"a"');
    expect(requireElement(root, '[data-kind="number"]').textContent).toBe('1');
    expect(requireElement(root, 'textarea').id).toBe('setting-rooms');
  });

  it('given typing when the text changes then the new text is emitted', () => {
    const fixture = renderComponent(CodeEditorComponent, { controlId: 'setting-rooms', value: '' });
    const values: string[] = [];
    fixture.componentInstance.valueChange.subscribe((value) => values.push(value));
    const textarea = requireElement(elementOf(fixture), 'textarea') as HTMLTextAreaElement;

    textarea.value = '{"b": true}';
    textarea.dispatchEvent(new Event('input'));

    expect(values).toEqual(['{"b": true}']);
  });
});
