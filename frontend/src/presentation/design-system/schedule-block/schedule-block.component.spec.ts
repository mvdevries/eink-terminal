import { elementOf, renderComponent, requireElement } from '../render-component';
import { ScheduleBlockComponent, ScheduleBlockFill } from './schedule-block.component';

describe('ScheduleBlockComponent', () => {
  it('given a label when rendered then it is shown and the fill defaults to focus', () => {
    const fixture = renderComponent(ScheduleBlockComponent, { label: 'Morning' });

    const root = elementOf(fixture);

    expect(requireElement(root, '.label').textContent).toBe('Morning');
    expect(requireElement(root, '.block').dataset['fill']).toBe('focus');
  });

  it.each<ScheduleBlockFill>(['morning', 'focus', 'evening', 'night'])(
    'given the %s fill when rendered then it is reflected',
    (fill) => {
      const fixture = renderComponent(ScheduleBlockComponent, { label: 'Block', fill });

      expect(requireElement(elementOf(fixture), '.block').dataset['fill']).toBe(fill);
    },
  );

  it('given a summary when rendered then it is shown', () => {
    const fixture = renderComponent(ScheduleBlockComponent, { label: 'Block', summary: '3 apps' });

    expect(requireElement(elementOf(fixture), '.summary').textContent).toBe('3 apps');
  });

  it('given no summary when rendered then no summary exists', () => {
    const fixture = renderComponent(ScheduleBlockComponent, { label: 'Block' });

    expect(elementOf(fixture).querySelector('.summary')).toBeNull();
  });

  it('given selected when rendered then it is pressed', () => {
    const fixture = renderComponent(ScheduleBlockComponent, { label: 'Block', selected: true });

    const block = requireElement(elementOf(fixture), '.block');

    expect(block.getAttribute('aria-pressed')).toBe('true');
    expect(block.hasAttribute('data-selected')).toBe(true);
  });

  it('given a block when clicked then it emits activated', () => {
    const fixture = renderComponent(ScheduleBlockComponent, { label: 'Block' });
    const activations: number[] = [];
    fixture.componentInstance.activated.subscribe(() => activations.push(1));

    requireElement(elementOf(fixture), '.block').click();

    expect(activations).toHaveLength(1);
  });
});
