import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideApiConfiguration } from './generated/api-configuration';
import { MgmtApiTokenRepository } from './mgmt-api-token-repository';

describe('MgmtApiTokenRepository', () => {
  let repository: MgmtApiTokenRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideApiConfiguration(''),
        MgmtApiTokenRepository,
      ],
    });
    repository = TestBed.inject(MgmtApiTokenRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('given tokens when listed then they are mapped', async () => {
    const token = {
      id: 'token-1',
      name: 'Script',
      keyId: 'key-1',
      createdAt: '2026-01-01T10:00:00Z',
      lastUsedAt: null,
    };
    const pending = repository.list();
    http.expectOne('/mgmt/api-tokens').flush([token]);

    const result = await pending;

    expect(result).toEqual({ ok: true, value: [token] });
  });

  it('given a name when created then the secret is returned', async () => {
    const pending = repository.create('Script');
    const request = http.expectOne('/mgmt/api-tokens');
    request.flush({ id: 'token-1', name: 'Script', keyId: 'key-1', secret: 'generated-secret' });

    const result = await pending;

    expect(request.request.body).toEqual({ name: 'Script' });
    expect(result.ok && result.value.secret).toBe('generated-secret');
  });

  it('given a token when revoked then a delete request succeeds', async () => {
    const pending = repository.revoke('token-1');
    const request = http.expectOne('/mgmt/api-tokens/token-1');
    request.flush(null);

    const result = await pending;

    expect(request.request.method).toBe('DELETE');
    expect(result.ok).toBe(true);
  });
});
