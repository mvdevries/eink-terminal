import { ViewOption } from '../../../../application/block-editor/view-catalog';
import {
  addableViewChoices,
  parseTimeoutSeconds,
  quickCycleRows,
  viewChoiceLabel,
} from './quick-cycle.view-model';

function anOption(viewId: string, appName: string, viewName: string): ViewOption {
  return {
    viewId,
    viewName,
    template: 'full',
    appId: `app-${appName}`,
    appName,
    appSlug: appName.toLowerCase(),
    settingsSchema: [],
  };
}

const options: readonly ViewOption[] = [
  anOption('view-1', 'Weather', 'Today'),
  anOption('view-2', 'Clock', 'Large'),
  anOption('view-3', 'Weather', 'Week'),
];

describe('viewChoiceLabel', () => {
  it('given a view option when labelled then app and view are joined', () => {
    const label = viewChoiceLabel(anOption('view-1', 'Weather', 'Today'));

    expect(label).toBe('Weather · Today');
  });
});

describe('quickCycleRows', () => {
  it('given view ids when mapped then each row has its position and label', () => {
    const rows = quickCycleRows(['view-3', 'view-1'], options);

    expect(rows).toEqual([
      { viewId: 'view-3', index: 0, position: 1, positionLabel: '01', label: 'Weather · Week' },
      { viewId: 'view-1', index: 1, position: 2, positionLabel: '02', label: 'Weather · Today' },
    ]);
  });

  it('given a view that is not in the catalog when mapped then its label is missing', () => {
    const rows = quickCycleRows(['view-gone'], options);

    expect(rows[0]?.label).toBeUndefined();
  });
});

describe('addableViewChoices', () => {
  it('given views in the cycle when listed then only the other views remain sorted by label', () => {
    const choices = addableViewChoices(options, ['view-1']);

    expect(choices).toEqual([
      { viewId: 'view-2', label: 'Clock · Large' },
      { viewId: 'view-3', label: 'Weather · Week' },
    ]);
  });

  it('given every view in the cycle when listed then nothing remains', () => {
    const choices = addableViewChoices(options, ['view-1', 'view-2', 'view-3']);

    expect(choices).toEqual([]);
  });
});

describe('parseTimeoutSeconds', () => {
  it('given a number when parsed then it is returned', () => {
    const seconds = parseTimeoutSeconds('45');

    expect(seconds).toBe(45);
  });

  it('given an empty text when parsed then it is not a number', () => {
    const seconds = parseTimeoutSeconds('  ');

    expect(seconds).toBeNaN();
  });
});
