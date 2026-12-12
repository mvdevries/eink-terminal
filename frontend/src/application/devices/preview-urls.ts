import { EntityId } from '../../domain/common/values';

export class PreviewUrls {
  private readonly urls = new Map<EntityId, string>();

  snapshot(): ReadonlyMap<EntityId, string> {
    return new Map(this.urls);
  }

  put(id: EntityId, blob: Blob): void {
    this.release(id);
    this.urls.set(id, URL.createObjectURL(blob));
  }

  release(id: EntityId): void {
    const existing = this.urls.get(id);
    if (existing !== undefined) {
      URL.revokeObjectURL(existing);
      this.urls.delete(id);
    }
  }

  releaseAll(): void {
    [...this.urls.keys()].forEach((id) => {
      this.release(id);
    });
  }
}
