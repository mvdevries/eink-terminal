import { elementOf, renderComponent, requireElement } from '../render-component';
import { SectionComponent } from './section.component';

describe('SectionComponent', () => {
  it('given a heading when rendered then it is a level two heading', () => {
    const fixture = renderComponent(SectionComponent, { heading: 'Heading' });

    const heading = requireElement(elementOf(fixture), 'h2');

    expect(heading.textContent).toBe('Heading');
  });

  it('given meta when rendered then it is shown', () => {
    const fixture = renderComponent(SectionComponent, { heading: 'Heading', meta: '4 items' });

    expect(requireElement(elementOf(fixture), '.meta').textContent).toBe('4 items');
  });

  it('given no meta when rendered then no meta exists', () => {
    const fixture = renderComponent(SectionComponent, { heading: 'Heading' });

    expect(elementOf(fixture).querySelector('.meta')).toBeNull();
  });
});
