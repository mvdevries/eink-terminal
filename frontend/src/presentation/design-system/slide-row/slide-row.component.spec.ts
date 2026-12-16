import { elementOf, renderComponent, requireElement } from '../render-component';
import { SlideRowComponent } from './slide-row.component';

const required = { position: 3, title: 'Slide', imageAlt: 'Preview', removeLabel: 'Remove' };

describe('SlideRowComponent', () => {
  it('given a position when rendered then it is zero padded', () => {
    const fixture = renderComponent(SlideRowComponent, required);

    expect(requireElement(elementOf(fixture), '.position').textContent).toBe('03');
  });

  it('given a tone when rendered then the matching block fill is used', () => {
    const fixture = renderComponent(SlideRowComponent, { ...required, tone: 11 });

    expect(requireElement(elementOf(fixture), '.position').getAttribute('data-fill')).toBe('12');
  });

  it('given no tone when rendered then no block fill is set', () => {
    const fixture = renderComponent(SlideRowComponent, required);

    expect(requireElement(elementOf(fixture), '.position').hasAttribute('data-fill')).toBe(false);
  });

  it('given a title and sources when rendered then both are shown', () => {
    const fixture = renderComponent(SlideRowComponent, { ...required, sources: 'A, B' });

    const root = elementOf(fixture);

    expect(requireElement(root, '.title').textContent).toBe('Slide');
    expect(requireElement(root, '.sources').textContent).toBe('A, B');
  });

  it('given a layout label when rendered then a pill is shown', () => {
    const fixture = renderComponent(SlideRowComponent, { ...required, layoutLabel: 'Full' });

    expect(requireElement(elementOf(fixture), 'eink-pill').textContent).toContain('Full');
  });

  it('given no layout label or sources when rendered then neither is shown', () => {
    const fixture = renderComponent(SlideRowComponent, required);

    const root = elementOf(fixture);

    expect(root.querySelector('eink-pill')).toBeNull();
    expect(root.querySelector('.sources')).toBeNull();
  });

  it('given selected when rendered then the selected state is set', () => {
    const fixture = renderComponent(SlideRowComponent, { ...required, selected: true });

    expect(requireElement(elementOf(fixture), '.row').hasAttribute('data-selected')).toBe(true);
  });

  it('given the open button when clicked then it emits opened', () => {
    const fixture = renderComponent(SlideRowComponent, required);
    const openings: number[] = [];
    fixture.componentInstance.opened.subscribe(() => openings.push(1));

    requireElement(elementOf(fixture), '.open').click();

    expect(openings).toHaveLength(1);
  });

  it('given the remove button when clicked then it emits removed with its label shown', () => {
    const fixture = renderComponent(SlideRowComponent, required);
    const removals: number[] = [];
    fixture.componentInstance.removed.subscribe(() => removals.push(1));

    const remove = requireElement(elementOf(fixture), '.remove button');
    remove.click();

    expect(remove.textContent.trim()).toBe('Remove');
    expect(remove.getAttribute('aria-label')).toBe('Remove');
    expect(removals).toHaveLength(1);
  });
});
