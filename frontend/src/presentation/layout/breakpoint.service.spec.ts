import {
  EXPANDED_QUERY,
  MEDIUM_QUERY,
  layoutOfWindowClass,
  windowClassFromMatches,
} from './breakpoint.service';

describe('windowClassFromMatches', () => {
  it('given both queries match when resolved then the window class is expanded', () => {
    const windowClass = windowClassFromMatches({ [MEDIUM_QUERY]: true, [EXPANDED_QUERY]: true });

    expect(windowClass).toBe('expanded');
  });

  it('given only the medium query matches when resolved then the window class is medium', () => {
    const windowClass = windowClassFromMatches({ [MEDIUM_QUERY]: true, [EXPANDED_QUERY]: false });

    expect(windowClass).toBe('medium');
  });

  it('given no query matches when resolved then the window class is compact', () => {
    const windowClass = windowClassFromMatches({ [MEDIUM_QUERY]: false, [EXPANDED_QUERY]: false });

    expect(windowClass).toBe('compact');
  });

  it('given no matches at all when resolved then the window class is compact', () => {
    const windowClass = windowClassFromMatches({});

    expect(windowClass).toBe('compact');
  });
});

describe('layoutOfWindowClass', () => {
  it('given the expanded window class when resolved then the layout is wide', () => {
    expect(layoutOfWindowClass('expanded')).toBe('wide');
  });

  it.each(['compact', 'medium'] as const)(
    'given the %s window class when resolved then the layout is narrow',
    (windowClass) => {
      expect(layoutOfWindowClass(windowClass)).toBe('narrow');
    },
  );
});
