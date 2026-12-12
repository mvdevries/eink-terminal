import { DayPlanResponse } from '../generated/models/day-plan-response';
import {
  toBlockRequest,
  toDayPlan,
  toDayPlanSummary,
  toSchedule,
  toScheduleDayRequest,
  toSlideRequest,
} from './schedule-mapper';

describe('schedule-mapper', () => {
  it('given a schedule response when mapped then days are mapped', () => {
    const schedule = toSchedule({
      id: 'schedule-1',
      deviceId: 'device-1',
      days: [{ weekday: 'monday', dayPlanId: 'plan-1' }],
    });

    expect(schedule).toEqual({
      id: 'schedule-1',
      deviceId: 'device-1',
      days: [{ weekday: 'monday', dayPlanId: 'plan-1' }],
    });
  });

  it('given a day plan response when mapped then blocks slides and views are mapped', () => {
    const response: DayPlanResponse = {
      id: 'plan-1',
      name: 'Weekday',
      blocks: [
        {
          id: 'block-1',
          start: '08:00',
          end: '17:00',
          intervalSeconds: 600,
          order: 0,
          rotation: 'shuffle',
          slides: [
            {
              id: 'slide-1',
              order: 0,
              layout: 'split',
              views: [
                { id: 'slide-view-1', position: 'left', viewId: 'view-1', settings: { unit: 'metric' } },
                { id: 'slide-view-2', position: 'right', viewId: 'view-2', settings: null },
              ],
            },
          ],
        },
      ],
    };

    const dayPlan = toDayPlan(response);

    expect(dayPlan).toEqual(response);
  });

  it('given a day plan summary response when mapped then usage is carried over', () => {
    const summary = toDayPlanSummary({ id: 'plan-1', name: 'Weekday', usedOn: ['monday', 'friday'] });

    expect(summary).toEqual({ id: 'plan-1', name: 'Weekday', usedOn: ['monday', 'friday'] });
  });

  it('given domain inputs when mapped to requests then the fields are carried over', () => {
    const day = toScheduleDayRequest({ weekday: 'sunday', dayPlanId: 'plan-1' });
    const block = toBlockRequest({
      start: '08:00',
      end: '09:00',
      intervalSeconds: 300,
      rotation: 'sequence',
    });
    const slide = toSlideRequest({
      layout: 'full',
      views: [{ position: 'full', viewId: 'view-1', settings: { key: 'value' } }],
    });

    expect(day).toEqual({ weekday: 'sunday', dayPlanId: 'plan-1' });
    expect(block).toEqual({ start: '08:00', end: '09:00', intervalSeconds: 300, rotation: 'sequence' });
    expect(slide).toEqual({
      layout: 'full',
      views: [{ position: 'full', viewId: 'view-1', settings: { key: 'value' } }],
    });
  });
});
