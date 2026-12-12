import { elementOf, renderComponent, requireElement } from '../render-component';
import { PillComponent, PillVariant } from './pill.component';

describe('PillComponent', () => {
  it('given no variant when rendered then it is default', () => {
    const fixture = renderComponent(PillComponent);

    expect(requireElement(elementOf(fixture), '.pill').dataset['variant']).toBe('default');
  });

  it.each<PillVariant>(['default', 'ok', 'pending', 'slow', 'inverse', 'error', 'live'])(
    'given the %s variant when rendered then it is reflected',
    (variant) => {
      const fixture = renderComponent(PillComponent, { variant });

      expect(requireElement(elementOf(fixture), '.pill').dataset['variant']).toBe(variant);
    },
  );
});
