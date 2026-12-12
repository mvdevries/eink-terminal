import { elementOf, renderComponent, requireElement } from '../render-component';
import { ChoiceComponent } from './choice.component';

describe('ChoiceComponent', () => {
  it('given a checkbox kind when rendered then it uses a checkbox input with the label', () => {
    const fixture = renderComponent(ChoiceComponent, { label: 'Option' });

    const root = elementOf(fixture);

    expect(requireElement(root, 'input').getAttribute('type')).toBe('checkbox');
    expect(requireElement(root, '.label').textContent).toBe('Option');
  });

  it('given a radio or card kind when rendered then it uses a radio input', () => {
    const radio = renderComponent(ChoiceComponent, { label: 'A', kind: 'radio' });
    const card = renderComponent(ChoiceComponent, { label: 'B', kind: 'card' });

    expect(requireElement(elementOf(radio), 'input').getAttribute('type')).toBe('radio');
    expect(requireElement(elementOf(card), 'input').getAttribute('type')).toBe('radio');
    expect(requireElement(elementOf(card), '.choice').dataset['kind']).toBe('card');
  });

  it('given a description when rendered then it is shown', () => {
    const fixture = renderComponent(ChoiceComponent, { label: 'Option', description: 'Details' });

    expect(requireElement(elementOf(fixture), '.description').textContent).toBe('Details');
  });

  it('given no description when rendered then no description element exists', () => {
    const fixture = renderComponent(ChoiceComponent, { label: 'Option' });

    expect(elementOf(fixture).querySelector('.description')).toBeNull();
  });

  it('given an unchecked choice when the input is toggled then checked becomes true', () => {
    const fixture = renderComponent(ChoiceComponent, { label: 'Option' });

    requireElement(elementOf(fixture), 'input').click();

    expect(fixture.componentInstance.checked()).toBe(true);
  });

  it('given a checked choice when rendered then the checked state is reflected', () => {
    const fixture = renderComponent(ChoiceComponent, { label: 'Option', kind: 'card', checked: true });

    const choice = requireElement(elementOf(fixture), '.choice');

    expect(choice.hasAttribute('data-checked')).toBe(true);
  });

  it('given a disabled choice when rendered then the input is disabled and marked', () => {
    const fixture = renderComponent(ChoiceComponent, { label: 'Option', disabled: true });

    const root = elementOf(fixture);

    expect(requireElement(root, 'input').hasAttribute('disabled')).toBe(true);
    expect(requireElement(root, '.choice').hasAttribute('data-disabled')).toBe(true);
  });
});
