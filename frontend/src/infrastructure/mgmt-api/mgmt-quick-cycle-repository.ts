import { Injectable, inject } from '@angular/core';
import { Result } from '../../domain/common/result';
import { EntityId } from '../../domain/common/values';
import { QuickCycle } from '../../domain/quick-cycle/quick-cycle';
import { QuickCycleRepository } from '../../domain/repositories/quick-cycle-repository';
import { Api } from './generated/api';
import { getQuickCycle } from './generated/fn/devices/get-quick-cycle';
import { updateQuickCycle } from './generated/fn/devices/update-quick-cycle';
import { toQuickCycle, toUpdateQuickCycleRequest } from './mappers/quick-cycle-mapper';
import { toResult } from './mgmt-error-mapper';

@Injectable()
export class MgmtQuickCycleRepository extends QuickCycleRepository {
  private readonly api = inject(Api);

  get(deviceId: EntityId): Promise<Result<QuickCycle>> {
    return toResult(async () => toQuickCycle(await this.api.invoke(getQuickCycle, { deviceId })));
  }

  update(deviceId: EntityId, cycle: QuickCycle): Promise<Result<QuickCycle>> {
    return toResult(async () =>
      toQuickCycle(
        await this.api.invoke(updateQuickCycle, { deviceId, body: toUpdateQuickCycleRequest(cycle) }),
      ),
    );
  }
}
