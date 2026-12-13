import { SettingField } from '../../domain/apps/app';
import { ViewOption, appValueOf } from './view-catalog';

function field(key: string, defaultValue: SettingField['default'] = null): SettingField {
  return {
    key,
    label: key,
    type: 'string',
    required: false,
    default: defaultValue,
    options: null,
    min: null,
    max: null,
  };
}

function option(appSettings: ViewOption['appSettings']): ViewOption {
  return {
    viewId: 'view-1',
    viewName: 'View',
    template: 'full',
    appId: 'app-1',
    appName: 'App',
    appSlug: 'app',
    settingsSchema: [],
    appSettings,
  };
}

describe('appValueOf', () => {
  it('given a value set on the app when reading it then that value is shown', () => {
    const value = appValueOf(option({ start: '13' }), field('start', 'auto'));

    expect(value).toBe('13');
  });

  it('given no value on the app when reading it then the manifest default is shown', () => {
    const value = appValueOf(option({}), field('start', 'auto'));

    expect(value).toBe('auto');
  });

  it('given neither a value nor a default when reading it then nothing is shown', () => {
    const value = appValueOf(option(null), field('start'));

    expect(value).toBeUndefined();
  });

  it('given a number or a list when reading it then it is shown as text', () => {
    expect(appValueOf(option({ hours: 6 }), field('hours'))).toBe('6');
    expect(appValueOf(option({ rooms: { Werk: 'a' } }), field('rooms'))).toBe('{"Werk":"a"}');
  });
});
