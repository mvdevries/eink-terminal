import { toJsonValue, toNullableJsonValue } from './json-value-mapper';

describe('json-value-mapper', () => {
  it('given a nested structure when mapped then it is copied value by value', () => {
    const input: unknown = { name: 'sample', items: [1, true, null, { deep: 'value' }] };

    const result = toJsonValue(input);

    expect(result).toEqual({ name: 'sample', items: [1, true, null, { deep: 'value' }] });
  });

  it('given a non finite number when mapped then it becomes null', () => {
    const input: unknown = [Number.NaN, Number.POSITIVE_INFINITY];

    const result = toJsonValue(input);

    expect(result).toEqual([null, null]);
  });

  it('given a value that is not json when mapped then it becomes null', () => {
    const input: unknown = () => 'function';

    const result = toJsonValue(input);

    expect(result).toBeNull();
  });

  it('given undefined or null when mapped as nullable then null is returned', () => {
    const results = [toNullableJsonValue(undefined), toNullableJsonValue(null)];

    expect(results).toEqual([null, null]);
  });

  it('given a value when mapped as nullable then it is mapped', () => {
    const result = toNullableJsonValue({ key: 'value' });

    expect(result).toEqual({ key: 'value' });
  });
});
