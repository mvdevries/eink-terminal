import { TestBed } from '@angular/core/testing';
import { ApiTokenRepository } from '../../domain/repositories/api-token-repository';
import { createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { ToastsFeature } from '../toasts/toasts.feature';
import { ApiTokensFeature } from './api-tokens.feature';
import { FakeApiTokenRepository } from './fake-api-token-repository';

describe('ApiTokensFeature', () => {
  let repository: FakeApiTokenRepository;
  let feature: ApiTokensFeature;

  beforeEach(() => {
    repository = new FakeApiTokenRepository();
    TestBed.configureTestingModule({
      providers: [
        { provide: ApiTokenRepository, useValue: repository },
        ...provideTestDoubles(createTestDoubles()),
      ],
    });
    feature = TestBed.inject(ApiTokensFeature);
  });

  it('given existing tokens when loaded then they are listed without any secret', async () => {
    repository.tokens = [
      { id: 'token-1', name: 'Client', keyId: 'key-1', createdAt: '2030-01-01T00:00:00Z', lastUsedAt: null },
    ];

    await feature.load();

    expect(feature.tokens()).toEqual({ status: 'loaded', value: repository.tokens });
    expect(JSON.stringify(feature.tokens())).not.toContain('secret');
  });

  it('given a name when created then the secret is exposed once and the list is refreshed', async () => {
    const created = await feature.create('Client');

    expect(created).toBe(true);
    expect(feature.createdToken()?.secret).toBe('secret-value');
    const tokens = feature.tokens();
    expect(tokens.status === 'loaded' && tokens.value.map((token) => token.name)).toEqual(['Client']);
  });

  it('given a created token when it is forgotten then the secret is no longer exposed', async () => {
    await feature.create('Client');

    feature.forgetCreatedToken();

    expect(feature.createdToken()).toBeUndefined();
  });

  it('given a created token when the list is reloaded then the list never holds the secret', async () => {
    await feature.create('Client');

    await feature.load();

    expect(JSON.stringify(feature.tokens())).not.toContain('secret-value');
  });

  it('given a failing create when created then the error is shown as a toast and no secret is shown', async () => {
    repository.failure = { kind: 'invalid', code: 'auth.api_token.name_required' };

    const created = await feature.create('');

    expect(created).toBe(false);
    expect(TestBed.inject(ToastsFeature).toasts().at(-1)).toMatchObject({
      kind: 'error',
      messageKey: 'auth.errors.tokenNameRequired',
    });
    expect(feature.createdToken()).toBeUndefined();
    expect(feature.busy()).toBe(false);
  });

  it('given a token when revoked then it disappears from the list', async () => {
    await feature.create('Client');

    const revoked = await feature.revoke('token-new');

    expect(revoked).toBe(true);
    expect(feature.tokens()).toEqual({ status: 'loaded', value: [] });
  });

  it('given a failing list when loaded then the feature reports the failure', async () => {
    repository.failure = { kind: 'unavailable', code: 'http_503' };

    await feature.load();

    expect(feature.tokens()).toEqual({ status: 'failed', error: repository.failure });
  });
});
