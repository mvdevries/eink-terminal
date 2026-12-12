import { SettingField } from '../../domain/apps/app';
import {
  emptySecretValues,
  initialSettingValues,
  toSettings,
  typedSecrets,
  validateSecrets,
  validateSettings,
} from './settings-form';

function field(overrides: Partial<SettingField> & Pick<SettingField, 'key'>): SettingField {
  return {
    label: overrides.key,
    type: 'string',
    required: false,
    default: null,
    options: null,
    min: null,
    max: null,
    ...overrides,
  };
}

describe('settings form', () => {
  it('given stored settings when building initial values then stored values win over defaults', () => {
    const schema = [field({ key: 'city', default: 'Sample' }), field({ key: 'show', type: 'boolean' })];

    const values = initialSettingValues(schema, { city: 'Example', show: true });

    expect(values).toEqual({ city: 'Example', show: true });
  });

  it('given no stored settings when building initial values then defaults are used', () => {
    const schema = [
      field({ key: 'city', default: 'Sample' }),
      field({ key: 'count', type: 'number', default: 5 }),
    ];

    const values = initialSettingValues(schema, null);

    expect(values).toEqual({ city: 'Sample', count: '5' });
  });

  it('given a json field when building initial values then it is pretty printed', () => {
    const values = initialSettingValues([field({ key: 'data', type: 'json' })], { data: { a: 1 } });

    expect(values['data']).toBe('{\n  "a": 1\n}');
  });

  it('given a required empty field when validating then it reports required', () => {
    const errors = validateSettings([field({ key: 'city', required: true })], { city: '  ' });

    expect(errors['city']?.key).toBe('apps.validation.required');
  });

  it('given a number outside its bounds when validating then it reports the bound', () => {
    const schema = [field({ key: 'count', type: 'number', min: 1, max: 10 })];

    expect(validateSettings(schema, { count: '0' })['count']).toEqual({
      key: 'apps.validation.min',
      parameters: { min: 1 },
    });
    expect(validateSettings(schema, { count: '11' })['count']).toEqual({
      key: 'apps.validation.max',
      parameters: { max: 10 },
    });
    expect(validateSettings(schema, { count: 'abc' })['count']?.key).toBe('apps.validation.number');
    expect(validateSettings(schema, { count: '5' })).toEqual({});
  });

  it('given invalid json when validating then it reports json', () => {
    const errors = validateSettings([field({ key: 'data', type: 'json' })], { data: '{nope' });

    expect(errors['data']?.key).toBe('apps.validation.json');
  });

  it('given a select value outside the options when validating then it reports select', () => {
    const schema = [field({ key: 'window', type: 'select', options: ['2h', '6h'] })];

    expect(validateSettings(schema, { window: '9h' })['window']?.key).toBe('apps.validation.select');
    expect(validateSettings(schema, { window: '2h' })).toEqual({});
  });

  it('given typed values when converting then settings use their json types', () => {
    const schema = [
      field({ key: 'city' }),
      field({ key: 'count', type: 'number' }),
      field({ key: 'show', type: 'boolean' }),
      field({ key: 'data', type: 'json' }),
      field({ key: 'empty' }),
    ];

    const settings = toSettings(schema, { city: 'Example', count: '3', show: true, data: '[1]', empty: '' });

    expect(settings).toEqual({ city: 'Example', count: 3, show: true, data: [1], empty: null });
  });

  it('given a required secret that is already set when validating then an empty value is allowed', () => {
    const schema = [field({ key: 'token', required: true })];

    expect(validateSecrets(schema, { token: '' }, ['token'])).toEqual({});
    expect(validateSecrets(schema, { token: '' }, [])['token']?.key).toBe('apps.validation.required');
  });

  it('given secret values when collecting then only typed values are included', () => {
    const secrets = typedSecrets({ token: 'sample-value', other: '' });

    expect(secrets).toEqual({ token: 'sample-value' });
  });

  it('given a secrets schema when building empty values then every key starts empty', () => {
    expect(emptySecretValues([field({ key: 'token' })])).toEqual({ token: '' });
  });
});
