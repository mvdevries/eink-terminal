import { TestBed } from '@angular/core/testing';
import { TestDoubles, createTestDoubles, provideTestDoubles } from '../../testing/testing.providers';
import { ShowcaseFeature } from './showcase.feature';

describe('ShowcaseFeature', () => {
  let doubles: TestDoubles;
  let feature: ShowcaseFeature;

  function seed(count: number): void {
    doubles.showcase.items = Array.from({ length: count }, (_, index) => ({
      appId: `app-${String(index)}`,
      viewId: `view-${String(index)}`,
    }));
  }

  beforeEach(() => {
    doubles = createTestDoubles();
    Object.assign(URL, {
      createObjectURL: (blob: Blob) => `blob:${String(blob.size)}`,
      revokeObjectURL: () => undefined,
    });
    TestBed.configureTestingModule({ providers: [...provideTestDoubles(doubles)] });
    feature = TestBed.inject(ShowcaseFeature);
  });

  it('given four apps with a preview when loading then three images are shown', async () => {
    seed(4);

    await feature.load();

    expect(feature.images()).toHaveLength(3);
  });

  it('given five previews of which two fail when loading then the three that loaded are shown', async () => {
    seed(5);
    doubles.showcase.missingImages.add('view-0');
    doubles.showcase.missingImages.add('view-3');

    await feature.load();

    expect(feature.images()).toHaveLength(3);
  });

  it('given five previews of which one fails when loading then an odd number of three is shown', async () => {
    seed(5);
    doubles.showcase.missingImages.add('view-2');

    await feature.load();

    expect(feature.images()).toHaveLength(3);
  });

  it('given no apps with a preview when loading then no images are shown', async () => {
    seed(0);

    await feature.load();

    expect(feature.images()).toHaveLength(0);
  });

  it('given a loaded showcase when loading again then nothing is fetched twice', async () => {
    seed(1);

    await feature.load();
    await feature.load();

    expect(doubles.showcase.requestedImages).toHaveLength(1);
  });
});
