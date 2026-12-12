import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideApiConfiguration } from './generated/api-configuration';
import { MgmtSettingsRepository } from './mgmt-settings-repository';

const settingsBody = {
  refreshMinSeconds: 60,
  refreshMaxSeconds: 900,
  retentionDays: 7,
  idleMessage: 'Nothing planned',
  timeZone: 'UTC',
  baseUrl: 'http://localhost',
};

describe('MgmtSettingsRepository', () => {
  let repository: MgmtSettingsRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideApiConfiguration(''),
        MgmtSettingsRepository,
      ],
    });
    repository = TestBed.inject(MgmtSettingsRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('given settings when fetched then they are mapped', async () => {
    const pending = repository.get();
    http.expectOne('/mgmt/settings').flush(settingsBody);

    const result = await pending;

    expect(result).toEqual({ ok: true, value: settingsBody });
  });

  it('given a change when updated then the editable fields are put', async () => {
    const pending = repository.update({
      refreshMinSeconds: 60,
      refreshMaxSeconds: 900,
      retentionDays: 7,
      idleMessage: 'Nothing planned',
      timeZone: 'UTC',
    });
    const request = http.expectOne('/mgmt/settings');
    request.flush(settingsBody);

    const result = await pending;

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).not.toHaveProperty('baseUrl');
    expect(result).toEqual({ ok: true, value: settingsBody });
  });
});
