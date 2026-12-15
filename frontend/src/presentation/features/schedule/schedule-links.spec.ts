import { addSlideLink, blockLink, dayPlansLink, deviceLink, scheduleLink } from './schedule-links';

describe('schedule links', () => {
  it('given a device when linking to it then the path is its detail page', () => {
    const link = deviceLink('device-1');

    expect(link).toBe('/device/device-1');
  });

  it('given a device when linking to its planning then the path sits under the device', () => {
    const link = scheduleLink('device-1');

    expect(link).toBe('/device/device-1/schedule');
  });

  it('given a device when linking to its day plans then the path sits under its planning', () => {
    const link = dayPlansLink('device-1');

    expect(link).toBe('/device/device-1/schedule/day-plans');
  });

  it('given a device and a block when linking to the block then the path sits under its planning', () => {
    const link = blockLink('device-1', 'block-1');

    expect(link).toBe('/device/device-1/schedule/blocks/block-1');
  });

  it('given a device and a block when linking to a new slide then the path sits under the block', () => {
    const link = addSlideLink('device-1', 'block-1');

    expect(link).toBe('/device/device-1/schedule/blocks/block-1/slides/new');
  });
});
