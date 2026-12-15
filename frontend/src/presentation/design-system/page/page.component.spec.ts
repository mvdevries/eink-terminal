import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { elementOf, renderComponent, requireElement } from '../render-component';
import { PageComponent } from './page.component';

describe('PageComponent', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('given a title when rendered then it is the level one heading', () => {
    const fixture = renderComponent(PageComponent, { title: 'Title' });

    expect(requireElement(elementOf(fixture), 'h1').textContent).toBe('Title');
  });

  it('given a subtitle and no breadcrumbs when rendered then the subtitle is shown', () => {
    const fixture = renderComponent(PageComponent, { title: 'Title', subtitle: 'Section' });

    const root = elementOf(fixture);

    expect(requireElement(root, '.eyebrow').textContent).toBe('Section');
    expect(root.querySelector('nav')).toBeNull();
  });

  it('given breadcrumbs when rendered then they replace the subtitle with a link and a current page', () => {
    const fixture = renderComponent(PageComponent, {
      title: 'Title',
      subtitle: 'Section',
      breadcrumbs: [{ label: 'Parent', route: '/parent' }, { label: 'Current' }],
      breadcrumbLabel: 'Breadcrumb',
    });

    const root = elementOf(fixture);

    expect(root.querySelector('.eyebrow')).toBeNull();
    expect(requireElement(root, 'nav').getAttribute('aria-label')).toBe('Breadcrumb');
    expect(requireElement(root, 'a').textContent).toBe('Parent');
    expect(requireElement(root, '[aria-current="page"]').textContent).toBe('Current');
  });

  it('given nothing extra when rendered then no subtitle or breadcrumbs exist', () => {
    const fixture = renderComponent(PageComponent, { title: 'Title' });

    const root = elementOf(fixture);

    expect(root.querySelector('.eyebrow')).toBeNull();
    expect(root.querySelector('nav')).toBeNull();
  });

  it('given a title and a subtitle when rendered then the subtitle sits below the title', () => {
    const fixture = renderComponent(PageComponent, { title: 'Title', subtitle: 'Section' });

    const heading = requireElement(elementOf(fixture), '.heading');

    expect(heading.firstElementChild?.tagName).toBe('H1');
    expect(heading.lastElementChild?.classList.contains('subtitle')).toBe(true);
  });

  it('given no subtitle when rendered then the subtitle row still reserves its place', () => {
    const fixture = renderComponent(PageComponent, { title: 'Title' });

    expect(elementOf(fixture).querySelector('.subtitle')).not.toBeNull();
  });
});
