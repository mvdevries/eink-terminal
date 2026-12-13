import { Result } from '../common/result';
import { EntityId } from '../common/values';
import { QuickCycle } from '../quick-cycle/quick-cycle';

export abstract class QuickCycleRepository {
  abstract get(deviceId: EntityId): Promise<Result<QuickCycle>>;
  abstract update(deviceId: EntityId, cycle: QuickCycle): Promise<Result<QuickCycle>>;
}
