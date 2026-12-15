import { elementOf, renderComponent, requireElement } from '../render-component';
import { DevicePreviewComponent } from './device-preview.component';

describe('DevicePreviewComponent', () => {
  it('given an image when rendered then it is the background and the alt is the label', () => {
    const fixture = renderComponent(DevicePreviewComponent, { imageUrl: '/image.png', alt: 'Preview' });

    const preview = requireElement(elementOf(fixture), '.preview');

    expect(preview.getAttribute('role')).toBe('img');
    expect(preview.getAttribute('aria-label')).toBe('Preview');
    expect(preview.style.backgroundImage).toContain('/image.png');
    expect(preview.hasAttribute('data-empty')).toBe(false);
  });

  it('given no image when rendered then it is marked empty', () => {
    const fixture = renderComponent(DevicePreviewComponent, { alt: 'Preview' });

    const preview = requireElement(elementOf(fixture), '.preview');

    expect(preview.hasAttribute('data-empty')).toBe(true);
    expect(preview.style.backgroundImage).toBe('');
  });

  it('given a url with a quote when rendered then the quote is escaped', () => {
    const fixture = renderComponent(DevicePreviewComponent, { imageUrl: '/a"b.png', alt: 'Preview' });

    expect(fixture.componentInstance['backgroundImage']()).toBe('url("/a%22b.png")');
  });

  it('given the half layout when rendered then the layout is reflected', () => {
    const fixture = renderComponent(DevicePreviewComponent, { alt: 'Preview', layout: 'half' });

    expect(requireElement(elementOf(fixture), '.preview').dataset['layout']).toBe('half');
  });

  it('given hero when rendered then the hero state is set', () => {
    const fixture = renderComponent(DevicePreviewComponent, { alt: 'Preview', hero: true });

    expect(requireElement(elementOf(fixture), '.preview').hasAttribute('data-hero')).toBe(true);
  });

  it('given the split layout when rendered then it keeps the full screen shape with a divider', () => {
    const fixture = renderComponent(DevicePreviewComponent, { alt: 'Preview', layout: 'split', hero: true });

    const preview = requireElement(elementOf(fixture), '.preview');

    expect(preview.dataset['layout']).toBe('split');
    expect(preview.dataset['hero']).toBe('true');
  });
});
