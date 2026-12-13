export type JsonTokenKind = 'key' | 'string' | 'number' | 'literal' | 'punctuation' | 'text';

export interface JsonToken {
  readonly kind: JsonTokenKind;
  readonly text: string;
}

const TOKEN_PATTERN =
  /("(?:\\.|[^"\\])*"(?=\s*:))|("(?:\\.|[^"\\])*"?)|(-?\d+(?:\.\d+)?(?:[eE][+-]?\d+)?)|\b(true|false|null)\b|([{}[\],:])|(\s+|[^\s"{}[\],:]+)/g;

function kindOf(match: RegExpExecArray): JsonTokenKind {
  if (match[1] !== undefined) {
    return 'key';
  }
  if (match[2] !== undefined) {
    return 'string';
  }
  if (match[3] !== undefined) {
    return 'number';
  }
  if (match[4] !== undefined) {
    return 'literal';
  }
  return match[5] !== undefined ? 'punctuation' : 'text';
}

export function tokenizeJson(source: string): readonly JsonToken[] {
  const tokens: JsonToken[] = [];
  for (const match of source.matchAll(TOKEN_PATTERN)) {
    tokens.push({ kind: kindOf(match), text: match[0] });
  }
  return tokens;
}
