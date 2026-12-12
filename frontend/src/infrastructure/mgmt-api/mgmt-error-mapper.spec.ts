import { HttpErrorResponse } from '@angular/common/http';
import { toMgmtError, toResult } from './mgmt-error-mapper';

describe('mgmt-error-mapper', () => {
  it('given a conflict response with a code when mapped then kind and code are returned', () => {
    const error = new HttpErrorResponse({ status: 409, error: { code: 'device.name_taken' } });

    expect(toMgmtError(error)).toEqual({ kind: 'conflict', code: 'device.name_taken' });
  });

  it('given a response without a code when mapped then the code is derived from the status', () => {
    const error = new HttpErrorResponse({ status: 404, error: 'plain' });

    expect(toMgmtError(error)).toEqual({ kind: 'notFound', code: 'http_404' });
  });

  it('given a network failure when mapped then it is unavailable', () => {
    const error = new HttpErrorResponse({ status: 0 });

    expect(toMgmtError(error).kind).toBe('unavailable');
  });

  it('given an unknown status when mapped then it is unexpected', () => {
    const error = new HttpErrorResponse({ status: 418 });

    expect(toMgmtError(error).kind).toBe('unexpected');
  });

  it('given a non http error when mapped then it is unexpected', () => {
    expect(toMgmtError(new Error('boom'))).toEqual({ kind: 'unexpected', code: 'unexpected' });
  });

  it('given an operation that resolves when wrapped then a success is returned', async () => {
    const result = await toResult(() => Promise.resolve('value'));

    expect(result).toEqual({ ok: true, value: 'value' });
  });

  it('given an operation that rejects when wrapped then a failure is returned', async () => {
    const rejection: unknown = new HttpErrorResponse({ status: 401 });

    const result = await toResult(() => Promise.reject(rejection));

    expect(result).toEqual({ ok: false, error: { kind: 'unauthorized', code: 'http_401' } });
  });
});
