import { ShowcaseItem } from '../apps/showcase';
import { Result } from '../common/result';

export abstract class ShowcaseRepository {
  abstract list(): Promise<Result<readonly ShowcaseItem[]>>;
  abstract getImage(item: ShowcaseItem): Promise<Result<Blob>>;
}
