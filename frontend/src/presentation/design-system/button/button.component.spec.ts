import { elementOf, renderComponent, requireElement } from '../render-component';
import { ButtonComponent } from './button.component';

describe('ButtonComponent', () => {
  it('given no inputs when rendered then it is a secondary button of type button', () => {
    const fixture = renderComponent(ButtonComponent);

    const button = requireElement(elementOf(fixture), 'button');

    expect(button.dataset['variant']).toBe('secondary');
    expect(button.getAttribute('type')).toBe('button');
  });

  it('given a variant when rendered then it is reflected on the button', () => {
    const fixture = renderComponent(ButtonComponent, { variant: 'danger', type: 'submit' });

    const button = requireElement(elementOf(fixture), 'button');

    expect(button.dataset['variant']).toBe('danger');
    expect(button.getAttribute('type')).toBe('submit');
  });

  it('given an enabled button when clicked then it emits activated', () => {
    const fixture = renderComponent(ButtonComponent);
    const activations: number[] = [];
    fixture.componentInstance.activated.subscribe(() => activations.push(1));

    requireElement(elementOf(fixture), 'button').click();

    expect(activations).toHaveLength(1);
  });

  it('given a disabled button when rendered then the native button is disabled and clicks are ignored', () => {
    const fixture = renderComponent(ButtonComponent, { disabled: true });
    const activations: number[] = [];
    fixture.componentInstance.activated.subscribe(() => activations.push(1));

    const button = requireElement(elementOf(fixture), 'button');
    button.click();

    expect(button.hasAttribute('disabled')).toBe(true);
    expect(activations).toHaveLength(0);
  });

  it('given a busy button when clicked then it exposes busy state and does not emit', () => {
    const fixture = renderComponent(ButtonComponent, { busy: true });
    const activations: number[] = [];
    fixture.componentInstance.activated.subscribe(() => activations.push(1));

    const button = requireElement(elementOf(fixture), 'button');
    button.click();

    expect(button.getAttribute('aria-busy')).toBe('true');
    expect(button.getAttribute('aria-disabled')).toBe('true');
    expect(button.hasAttribute('data-busy')).toBe(true);
    expect(activations).toHaveLength(0);
  });

  it('given an idle button when rendered then it carries no busy attributes', () => {
    const fixture = renderComponent(ButtonComponent);

    const button = requireElement(elementOf(fixture), 'button');

    expect(button.hasAttribute('aria-busy')).toBe(false);
    expect(button.hasAttribute('data-busy')).toBe(false);
  });
});
