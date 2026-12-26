import { TestBed } from '@angular/core/testing';
import { provideTestDoubles } from '../../testing/testing.providers';
import { ThemeSelection } from './theme-selection';

describe('ThemeSelection', () => {
  let selection: ThemeSelection;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: provideTestDoubles() });
    selection = TestBed.inject(ThemeSelection);
  });

  it('given the system theme when dark is chosen then it becomes active', () => {
    const activated = selection.choose('dark');

    expect(activated).toBe(true);
    expect(selection.activeTheme()).toBe('dark');
  });

  it('given the system theme when an unknown theme is chosen then it stays active', () => {
    const activated = selection.choose('sepia');

    expect(activated).toBe(false);
    expect(selection.activeTheme()).toBe('system');
  });
});
