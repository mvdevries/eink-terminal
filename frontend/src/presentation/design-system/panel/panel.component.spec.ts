import { elementOf, renderComponent, requireElement } from '../render-component';
import { PanelComponent, PanelVariant } from './panel.component';

describe('PanelComponent', () => {
  it('given no variant when rendered then it is plain', () => {
    const fixture = renderComponent(PanelComponent);

    expect(requireElement(elementOf(fixture), '.panel').dataset['variant']).toBe('plain');
  });

  it.each<PanelVariant>(['plain', 'sunken', 'add'])(
    'given the %s variant when rendered then it is reflected',
    (variant) => {
      const fixture = renderComponent(PanelComponent, { variant });

      expect(requireElement(elementOf(fixture), '.panel').dataset['variant']).toBe(variant);
    },
  );
});
