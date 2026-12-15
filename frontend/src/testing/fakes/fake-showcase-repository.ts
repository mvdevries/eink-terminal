import { ShowcaseItem } from '../../domain/apps/showcase';
import { Result, failure, success } from '../../domain/common/result';
import { ShowcaseRepository } from '../../domain/repositories/showcase-repository';

export class FakeShowcaseRepository extends ShowcaseRepository {
  items: readonly ShowcaseItem[] = [];
  readonly requestedImages: ShowcaseItem[] = [];
  readonly missingImages = new Set<string>();

  list(): Promise<Result<readonly ShowcaseItem[]>> {
    return Promise.resolve(success(this.items));
  }

  getImage(item: ShowcaseItem): Promise<Result<Blob>> {
    this.requestedImages.push(item);
    return Promise.resolve(
      this.missingImages.has(item.viewId)
        ? failure({ kind: 'notFound', code: 'not_found' })
        : success(new Blob([item.viewId])),
    );
  }
}
