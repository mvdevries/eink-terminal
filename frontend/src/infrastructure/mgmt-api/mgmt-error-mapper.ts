import { HttpErrorResponse } from '@angular/common/http';
import { MgmtError, MgmtErrorKind } from '../../domain/common/mgmt-error';
import { Result, failure, success } from '../../domain/common/result';

const STATUS_KINDS: Readonly<Record<number, MgmtErrorKind>> = {
  0: 'unavailable',
  400: 'invalid',
  401: 'unauthorized',
  403: 'forbidden',
  404: 'notFound',
  409: 'conflict',
  422: 'invalid',
  501: 'notImplemented',
  502: 'unavailable',
  503: 'unavailable',
  504: 'unavailable',
};

function codeFrom(body: unknown, status: number): string {
  if (typeof body === 'object' && body !== null && 'code' in body && typeof body.code === 'string') {
    return body.code;
  }
  return `http_${String(status)}`;
}

export function toMgmtError(error: unknown): MgmtError {
  if (error instanceof HttpErrorResponse) {
    return { kind: STATUS_KINDS[error.status] ?? 'unexpected', code: codeFrom(error.error, error.status) };
  }
  return { kind: 'unexpected', code: 'unexpected' };
}

export async function toResult<Value>(operation: () => Promise<Value>): Promise<Result<Value>> {
  try {
    return success(await operation());
  } catch (error) {
    return failure(toMgmtError(error));
  }
}
