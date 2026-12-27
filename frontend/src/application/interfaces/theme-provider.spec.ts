import { THEME_CHOICES, isThemeChoice } from './theme-provider';

describe('isThemeChoice', () => {
  it('given every offered theme when checked then it is a theme choice', () => {
    const accepted = THEME_CHOICES.filter((choice) => isThemeChoice(choice));

    expect(accepted).toEqual(['system', 'light', 'dark']);
  });

  it('given an unknown value when checked then it is not a theme choice', () => {
    const accepted = ['sepia', '', 'Dark', null, undefined].filter((value) => isThemeChoice(value));

    expect(accepted).toEqual([]);
  });
});
