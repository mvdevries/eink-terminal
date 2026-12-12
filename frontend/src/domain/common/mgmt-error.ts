export type MgmtErrorKind =
  | 'invalid'
  | 'unauthorized'
  | 'forbidden'
  | 'notFound'
  | 'conflict'
  | 'notImplemented'
  | 'unavailable'
  | 'unexpected';

export interface MgmtError {
  readonly kind: MgmtErrorKind;
  readonly code: string;
}
