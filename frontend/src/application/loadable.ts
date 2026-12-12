import { MgmtError } from '../domain/common/mgmt-error';

export type Loadable<Value> =
  | { readonly status: 'idle' }
  | { readonly status: 'loading' }
  | { readonly status: 'loaded'; readonly value: Value }
  | { readonly status: 'failed'; readonly error: MgmtError };

export const IDLE: Loadable<never> = { status: 'idle' };
