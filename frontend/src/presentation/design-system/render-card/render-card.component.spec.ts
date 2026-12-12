import { elementOf, renderComponent, requireElement } from '../render-component';
import { RenderCardComponent } from './render-card.component';

const required = { imageAlt: 'Render', timeLabel: '12:00', title: 'Title' };

describe('RenderCardComponent', () => {
  it('given the required inputs when rendered then time and title are shown', () => {
    const fixture = renderComponent(RenderCardComponent, required);

    const root = elementOf(fixture);

    expect(requireElement(root, '.time').textContent).toBe('12:00');
    expect(requireElement(root, '.title').textContent).toBe('Title');
  });

  it('given a status label when rendered then a pill is shown', () => {
    const fixture = renderComponent(RenderCardComponent, {
      ...required,
      statusLabel: 'On device',
      statusVariant: 'inverse',
    });

    const pill = requireElement(elementOf(fixture), 'eink-pill');

    expect(pill.textContent).toContain('On device');
  });

  it('given no status or meta when rendered then neither is shown', () => {
    const fixture = renderComponent(RenderCardComponent, required);

    const root = elementOf(fixture);

    expect(root.querySelector('eink-pill')).toBeNull();
    expect(root.querySelector('.meta')).toBeNull();
  });

  it('given meta when rendered then it is shown', () => {
    const fixture = renderComponent(RenderCardComponent, { ...required, meta: '3 slides' });

    expect(requireElement(elementOf(fixture), '.meta').textContent).toBe('3 slides');
  });

  it('given selected when rendered then the selected state is set', () => {
    const fixture = renderComponent(RenderCardComponent, { ...required, selected: true });

    expect(requireElement(elementOf(fixture), '.card').hasAttribute('data-selected')).toBe(true);
  });

  it('given a card when clicked then it emits opened', () => {
    const fixture = renderComponent(RenderCardComponent, required);
    const openings: number[] = [];
    fixture.componentInstance.opened.subscribe(() => openings.push(1));

    requireElement(elementOf(fixture), '.card').click();

    expect(openings).toHaveLength(1);
  });
});
