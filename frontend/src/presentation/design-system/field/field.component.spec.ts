import { elementOf, renderComponent, requireElement } from '../render-component';
import { FieldComponent } from './field.component';

describe('FieldComponent', () => {
  it('given a control id when rendered then the label targets it', () => {
    const fixture = renderComponent(FieldComponent, { controlId: 'name', label: 'Name' });

    const label = requireElement(elementOf(fixture), 'label');

    expect(label.getAttribute('for')).toBe('name');
    expect(label.textContent).toBe('Name');
  });

  it('given help text when rendered then it is shown with a help id', () => {
    const fixture = renderComponent(FieldComponent, { controlId: 'name', label: 'Name', helpText: 'Hint' });

    const message = requireElement(elementOf(fixture), '.message');

    expect(message.textContent).toBe('Hint');
    expect(message.id).toBe('name-help');
    expect(message.hasAttribute('role')).toBe(false);
  });

  it('given an error when rendered then it replaces the help as an alert and marks the field invalid', () => {
    const fixture = renderComponent(FieldComponent, {
      controlId: 'name',
      label: 'Name',
      helpText: 'Hint',
      errorText: 'Required',
    });

    const root = elementOf(fixture);
    const message = requireElement(root, '.message');

    expect(message.textContent).toBe('Required');
    expect(message.id).toBe('name-error');
    expect(message.getAttribute('role')).toBe('alert');
    expect(requireElement(root, '.field').hasAttribute('data-invalid')).toBe(true);
  });

  it('given no help or error when rendered then no message exists', () => {
    const fixture = renderComponent(FieldComponent, { controlId: 'name', label: 'Name' });

    expect(elementOf(fixture).querySelector('.message')).toBeNull();
  });

  it('given readonly when rendered then the readonly state is set', () => {
    const fixture = renderComponent(FieldComponent, { controlId: 'name', label: 'Name', readonly: true });

    expect(requireElement(elementOf(fixture), '.field').hasAttribute('data-readonly')).toBe(true);
  });
});
