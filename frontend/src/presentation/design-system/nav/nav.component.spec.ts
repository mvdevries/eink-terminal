import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { elementOf, renderComponent, requireElement } from '../render-component';
import { NavComponent, NavItem } from './nav.component';

const items: readonly NavItem[] = [
  { id: 'one', label: 'One', route: '/one' },
  { id: 'two', label: 'Two', route: '/two' },
];

const required = { label: 'Main', brandPrimary: 'Brand', signOutLabel: 'Sign out' };

describe('NavComponent', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('given a label when rendered then the navigation landmark is labelled', () => {
    const fixture = renderComponent(NavComponent, required);

    expect(requireElement(elementOf(fixture), 'nav').getAttribute('aria-label')).toBe('Main');
  });

  it('given a brand when rendered then the shared brand shows primary and secondary parts', () => {
    const fixture = renderComponent(NavComponent, { ...required, brandSecondary: 'secondary' });

    const root = elementOf(fixture);

    expect(requireElement(root, 'eink-brand').textContent.replace(/\s+/g, ' ').trim()).toBe(
      'Brand secondary',
    );
  });

  it('given no secondary brand when rendered then it is absent', () => {
    const fixture = renderComponent(NavComponent, required);

    expect(requireElement(elementOf(fixture), 'eink-brand').textContent.trim()).toBe('Brand');
  });

  it('given items and footer items when rendered then each becomes a link', () => {
    const fixture = renderComponent(NavComponent, {
      ...required,
      items,
      footerItems: [{ id: 'settings', label: 'Settings', route: '/settings' }],
    });

    const labels = Array.from(elementOf(fixture).querySelectorAll('a.item')).map((link) =>
      link.textContent.trim(),
    );

    expect(labels).toEqual(['One', 'Two', 'Settings']);
  });

  it('given a username when rendered then it is shown', () => {
    const fixture = renderComponent(NavComponent, { ...required, username: 'someone' });

    expect(requireElement(elementOf(fixture), '.username').textContent).toBe('someone');
  });

  it('given no username when rendered then none is shown', () => {
    const fixture = renderComponent(NavComponent, required);

    expect(elementOf(fixture).querySelector('.username')).toBeNull();
  });

  it('given the sign out button when clicked then it emits signOutRequested', () => {
    const fixture = renderComponent(NavComponent, required);
    const requests: number[] = [];
    fixture.componentInstance.signOutRequested.subscribe(() => requests.push(1));

    const button = requireElement(elementOf(fixture), '.sign-out');
    button.click();

    expect(button.textContent).toBe('Sign out');
    expect(requests).toHaveLength(1);
  });

  it('given compact when rendered then all items become tabs with their short labels', () => {
    const fixture = renderComponent(NavComponent, {
      ...required,
      compact: true,
      items: [...items, { id: 'three', label: 'Three long', shortLabel: 'Three', route: '/three' }],
      footerItems: [{ id: 'settings', label: 'Settings', route: '/settings' }],
    });

    const labels = Array.from(elementOf(fixture).querySelectorAll('.tab-bar a.item')).map((link) =>
      link.textContent.trim(),
    );

    expect(labels).toEqual(['One', 'Two', 'Three', 'Settings']);
    expect(elementOf(fixture).querySelectorAll('.tab-bar a.item')[2]?.getAttribute('aria-label')).toBe(
      'Three long',
    );
  });

  it('given not compact when rendered then the full label is shown and there is no tab bar', () => {
    const fixture = renderComponent(NavComponent, {
      ...required,
      items: [{ id: 'three', label: 'Three long', shortLabel: 'Three', route: '/three' }],
    });

    const root = elementOf(fixture);

    expect(requireElement(root, 'a.item').textContent.trim()).toBe('Three long');
    expect(root.querySelector('.tab-bar')).toBeNull();
  });

  it('given compact when rendered then the brand and sign out sit in the top bar', () => {
    const fixture = renderComponent(NavComponent, { ...required, compact: true, username: 'someone' });

    const topBar = requireElement(elementOf(fixture), '.top-bar');

    expect(topBar.querySelector('eink-brand')).not.toBeNull();
    expect(topBar.querySelector('.sign-out')?.textContent).toBe('Sign out');
  });
});
