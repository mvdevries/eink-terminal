import { QuickCycle } from '../../../domain/quick-cycle/quick-cycle';
import { QuickCycleResponse } from '../generated/models/quick-cycle-response';
import { UpdateQuickCycleRequest } from '../generated/models/update-quick-cycle-request';

export function toQuickCycle(response: QuickCycleResponse): QuickCycle {
  return {
    enabled: response.enabled,
    viewIds: [...response.viewIds],
    timeoutSeconds: response.timeoutSeconds,
  };
}

export function toUpdateQuickCycleRequest(cycle: QuickCycle): UpdateQuickCycleRequest {
  return {
    enabled: cycle.enabled,
    viewIds: [...cycle.viewIds],
    timeoutSeconds: cycle.timeoutSeconds,
  };
}
