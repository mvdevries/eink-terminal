import { TestBed } from '@angular/core/testing';
import { DocumentTheme } from './document-theme';

function addBrowserColor(scheme: string): HTMLMetaElement {
  const meta = document.createElement('meta');
  meta.setAttribute('name', 'theme-color');
  meta.setAttribute('data-theme-color', scheme);
  document.head.append(meta);
  return meta;
}

describe('DocumentTheme', () => {
  let lightColor: HTMLMetaElement;
  let darkColor: HTMLMetaElement;
  let documentTheme: DocumentTheme;

  beforeEach(() => {
    lightColor = addBrowserColor('light');
    darkColor = addBrowserColor('dark');
    documentTheme = TestBed.inject(DocumentTheme);
  });

  afterEach(() => {
    lightColor.remove();
    darkColor.remove();
    document.documentElement.removeAttribute('data-theme');
  });

  it('given a page when dark is applied then the page and the browser colour are dark', () => {
    documentTheme.apply('dark');

    expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
    expect(darkColor.getAttribute('media')).toBe('all');
    expect(lightColor.getAttribute('media')).toBe('not all');
  });

  it('given a page when light is applied then the page and the browser colour are light', () => {
    documentTheme.apply('light');

    expect(document.documentElement.getAttribute('data-theme')).toBe('light');
    expect(lightColor.getAttribute('media')).toBe('all');
    expect(darkColor.getAttribute('media')).toBe('not all');
  });

  it('given a dark page when system is applied then the page and the browser colour follow the system', () => {
    documentTheme.apply('dark');

    documentTheme.apply('system');

    expect(document.documentElement.hasAttribute('data-theme')).toBe(false);
    expect(lightColor.getAttribute('media')).toBe('(prefers-color-scheme: light)');
    expect(darkColor.getAttribute('media')).toBe('(prefers-color-scheme: dark)');
  });
});
