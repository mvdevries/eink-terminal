import { distinctViewName, renderTitle } from './render-names';

describe('render names', () => {
  it('given a view named like its app when building the title then the name shows once', () => {
    const title = renderTitle('Sun path', 'Sun path');

    expect(title).toBe('Sun path');
  });

  it('given a view with its own name when building the title then app and view are joined', () => {
    const title = renderTitle('Weather', 'Today');

    expect(title).toBe('Weather · Today');
  });

  it('given a view named like its app when asking for a distinct view name then there is none', () => {
    const view = distinctViewName('Sun path', 'Sun path');

    expect(view).toBeNull();
  });

  it('given a view with its own name when asking for a distinct view name then it is that name', () => {
    const view = distinctViewName('Weather', 'Today');

    expect(view).toBe('Today');
  });
});
