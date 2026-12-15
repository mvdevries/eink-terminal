import { elementOf, renderComponent, requireElement } from '../render-component';
import { DragHandleComponent } from './drag-handle.component';

describe('DragHandleComponent', () => {
  it('given a label when rendered then the handle button is named by it', () => {
    const fixture = renderComponent(DragHandleComponent, { label: 'Move screen 1' });

    const button = requireElement(elementOf(fixture), 'button');

    expect(button.getAttribute('aria-label')).toBe('Move screen 1');
    expect(button.getAttribute('type')).toBe('button');
  });

  it('given the handle when rendered then the grip icon is hidden from assistive technology', () => {
    const fixture = renderComponent(DragHandleComponent, { label: 'Move screen 1' });

    expect(requireElement(elementOf(fixture), 'svg').getAttribute('aria-hidden')).toBe('true');
  });
});
