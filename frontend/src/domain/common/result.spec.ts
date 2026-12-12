import { failure, success } from './result';

describe('result helpers', () => {
  it('given a value when wrapping it as success then it is ok with that value', () => {
    const result = success(5);

    expect(result).toEqual({ ok: true, value: 5 });
  });

  it('given an error when wrapping it as failure then it is not ok with that error', () => {
    const result = failure({ kind: 'notFound', code: 'device.not_found' });

    expect(result).toEqual({ ok: false, error: { kind: 'notFound', code: 'device.not_found' } });
  });
});
