import { tokenizeJson } from './json-tokens';

describe('tokenizeJson', () => {
  it('given an object when tokenizing then keys, strings, numbers, literals and punctuation are told apart', () => {
    const tokens = tokenizeJson('{"name": "Studio", "count": 3, "on": true, "none": null}');

    const kinds = tokens
      .filter((token) => token.kind !== 'text')
      .map((token) => `${token.kind}:${token.text}`);
    expect(kinds).toEqual([
      'punctuation:{',
      'key:"name"',
      'punctuation::',
      'string:"Studio"',
      'punctuation:,',
      'key:"count"',
      'punctuation::',
      'number:3',
      'punctuation:,',
      'key:"on"',
      'punctuation::',
      'literal:true',
      'punctuation:,',
      'key:"none"',
      'punctuation::',
      'literal:null',
      'punctuation:}',
    ]);
  });

  it('given any text when tokenizing then joining the tokens gives the text back', () => {
    const source = '[\n  { "a": -1.5e3, "b": "x \\" y" },\n  oops\n]';

    const joined = tokenizeJson(source)
      .map((token) => token.text)
      .join('');

    expect(joined).toBe(source);
  });

  it('given an unfinished string when tokenizing then it is still shown as a string', () => {
    const tokens = tokenizeJson('{"a": "half');

    expect(tokens.at(-1)).toEqual({ kind: 'string', text: '"half' });
  });
});
