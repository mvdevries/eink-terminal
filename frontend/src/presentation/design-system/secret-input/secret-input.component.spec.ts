import { elementOf, renderComponent, requireElement } from '../render-component';
import { SecretInputComponent } from './secret-input.component';

const LABELS = { controlId: 'secret-token', showLabel: 'Show value', hideLabel: 'Hide value' };

describe('SecretInputComponent', () => {
  it('given a value when rendered then it is masked and the toggle offers to show it', () => {
    const fixture = renderComponent(SecretInputComponent, { ...LABELS, value: 'sample-value' });

    const root = elementOf(fixture);

    expect(requireElement(root, 'input').getAttribute('type')).toBe('password');
    expect(requireElement(root, 'button').getAttribute('aria-label')).toBe('Show value');
    expect(requireElement(root, 'button').getAttribute('aria-pressed')).toBe('false');
  });

  it('given a masked value when the eye is pressed then the value becomes readable', () => {
    const fixture = renderComponent(SecretInputComponent, { ...LABELS, value: 'sample-value' });
    const root = elementOf(fixture);

    requireElement(root, 'button').click();
    fixture.detectChanges();

    expect(requireElement(root, 'input').getAttribute('type')).toBe('text');
    expect(requireElement(root, 'button').getAttribute('aria-label')).toBe('Hide value');
    expect(requireElement(root, 'button').getAttribute('aria-pressed')).toBe('true');
  });

  it('given typing when the value changes then the new value is emitted', () => {
    const fixture = renderComponent(SecretInputComponent, LABELS);
    const values: string[] = [];
    fixture.componentInstance.valueChange.subscribe((value) => values.push(value));
    const input = requireElement(elementOf(fixture), 'input') as HTMLInputElement;

    input.value = 'typed-value';
    input.dispatchEvent(new Event('input'));

    expect(values).toEqual(['typed-value']);
  });
});
