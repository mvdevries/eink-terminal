import { elementOf, renderComponent, requireElement } from '../render-component';
import { EmptyStateComponent } from './empty-state.component';

describe('EmptyStateComponent', () => {
  it('given a heading when rendered then it is shown', () => {
    const fixture = renderComponent(EmptyStateComponent, { heading: 'Nothing here' });

    expect(requireElement(elementOf(fixture), '.heading').textContent).toBe('Nothing here');
  });

  it('given a description when rendered then it is shown', () => {
    const fixture = renderComponent(EmptyStateComponent, { heading: 'Nothing', description: 'Add one' });

    expect(requireElement(elementOf(fixture), '.description').textContent).toBe('Add one');
  });

  it('given no description when rendered then no description element exists', () => {
    const fixture = renderComponent(EmptyStateComponent, { heading: 'Nothing' });

    expect(elementOf(fixture).querySelector('.description')).toBeNull();
  });
});
