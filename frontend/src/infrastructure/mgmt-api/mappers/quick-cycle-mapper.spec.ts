import { toQuickCycle, toUpdateQuickCycleRequest } from './quick-cycle-mapper';

describe('quick-cycle-mapper', () => {
  it('given a quick-cycle response when mapped then every field is carried over', () => {
    const response = { enabled: true, viewIds: ['view-1', 'view-2'], timeoutSeconds: 45 };

    const cycle = toQuickCycle(response);

    expect(cycle).toEqual(response);
  });

  it('given a quick cycle when mapped to a request then the order of the views is kept', () => {
    const cycle = { enabled: false, viewIds: ['view-2', 'view-1'], timeoutSeconds: 30 };

    const request = toUpdateQuickCycleRequest(cycle);

    expect(request).toEqual({ enabled: false, viewIds: ['view-2', 'view-1'], timeoutSeconds: 30 });
  });
});
