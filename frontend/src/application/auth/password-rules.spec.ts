import { MINIMUM_PASSWORD_LENGTH, passwordIssue } from './password-rules';

describe('passwordIssue', () => {
  const valid = 'a'.repeat(MINIMUM_PASSWORD_LENGTH);

  it('given a password shorter than the minimum when checked then it is too short', () => {
    const short = 'a'.repeat(MINIMUM_PASSWORD_LENGTH - 1);

    const issue = passwordIssue(short, short);

    expect(issue).toBe('tooShort');
  });

  it('given a repeat that differs when checked then it is a mismatch', () => {
    const issue = passwordIssue(valid, `${valid}x`);

    expect(issue).toBe('mismatch');
  });

  it('given a long enough matching pair when checked then there is no issue', () => {
    const issue = passwordIssue(valid, valid);

    expect(issue).toBeUndefined();
  });
});
