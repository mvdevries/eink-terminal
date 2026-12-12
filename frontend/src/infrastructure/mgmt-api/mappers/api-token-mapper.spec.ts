import { toApiToken, toCreatedApiToken } from './api-token-mapper';

describe('api-token-mapper', () => {
  it('given an api token response when mapped then it has no secret', () => {
    const token = toApiToken({
      id: 'token-1',
      name: 'Script',
      keyId: 'key-1',
      createdAt: '2026-01-01T10:00:00Z',
      lastUsedAt: null,
    });

    expect(token).toEqual({
      id: 'token-1',
      name: 'Script',
      keyId: 'key-1',
      createdAt: '2026-01-01T10:00:00Z',
      lastUsedAt: null,
    });
  });

  it('given a created api token response when mapped then the secret is carried over', () => {
    const token = toCreatedApiToken({
      id: 'token-1',
      name: 'Script',
      keyId: 'key-1',
      secret: 'generated-secret',
    });

    expect(token).toEqual({ id: 'token-1', name: 'Script', keyId: 'key-1', secret: 'generated-secret' });
  });
});
