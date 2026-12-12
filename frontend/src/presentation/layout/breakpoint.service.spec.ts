import { WIDE_QUERY, layoutFromMatches } from './breakpoint.service';

describe('layoutFromMatches', () => {
  it('given the wide query matches when resolved then the layout is wide', () => {
    expect(layoutFromMatches({ [WIDE_QUERY]: true })).toBe('wide');
  });

  it('given the wide query does not match when resolved then the layout is narrow', () => {
    expect(layoutFromMatches({ [WIDE_QUERY]: false })).toBe('narrow');
  });

  it('given no matches when resolved then the layout is narrow', () => {
    expect(layoutFromMatches({})).toBe('narrow');
  });
});
