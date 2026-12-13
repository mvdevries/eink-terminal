import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideApiConfiguration } from './generated/api-configuration';
import { MgmtQuickCycleRepository } from './mgmt-quick-cycle-repository';

const cycleBody = { enabled: true, viewIds: ['view-1', 'view-2'], timeoutSeconds: 30 };

describe('MgmtQuickCycleRepository', () => {
  let repository: MgmtQuickCycleRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideApiConfiguration(''),
        MgmtQuickCycleRepository,
      ],
    });
    repository = TestBed.inject(MgmtQuickCycleRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify();
  });

  it('given a stored cycle when fetched then it is mapped', async () => {
    const pending = repository.get('device-1');
    http.expectOne('/mgmt/devices/device-1/quick-cycle').flush(cycleBody);

    const result = await pending;

    expect(result).toEqual({ ok: true, value: cycleBody });
  });

  it('given a changed cycle when updated then the whole cycle is put', async () => {
    const pending = repository.update('device-1', cycleBody);
    const request = http.expectOne('/mgmt/devices/device-1/quick-cycle');
    request.flush(cycleBody);

    const result = await pending;

    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(cycleBody);
    expect(result).toEqual({ ok: true, value: cycleBody });
  });

  it('given a timeout out of range when updated then the error code is returned', async () => {
    const pending = repository.update('device-1', { ...cycleBody, timeoutSeconds: 5 });
    http
      .expectOne('/mgmt/devices/device-1/quick-cycle')
      .flush({ code: 'quick_cycle.timeout_out_of_range' }, { status: 400, statusText: 'Bad Request' });

    const result = await pending;

    expect(result).toEqual({
      ok: false,
      error: { kind: 'invalid', code: 'quick_cycle.timeout_out_of_range' },
    });
  });
});
