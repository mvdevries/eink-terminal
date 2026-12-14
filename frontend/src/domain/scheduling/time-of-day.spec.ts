import {
  endMinutesAfterMidnight,
  formatBlockEnd,
  formatBlockRange,
  formatTimeOfDay,
  minutesAfterMidnight,
} from './time-of-day';

describe('minutesAfterMidnight', () => {
  it('given a time with seconds when reading it then the minutes after midnight are returned', () => {
    const minutes = minutesAfterMidnight('17:44:00');

    expect(minutes).toBe(1064);
  });

  it('given a time without seconds when reading it then the minutes after midnight are returned', () => {
    const minutes = minutesAfterMidnight('06:30');

    expect(minutes).toBe(390);
  });

  it('given an hour outside the day when reading it then nothing is returned', () => {
    const minutes = minutesAfterMidnight('24:00');

    expect(minutes).toBeUndefined();
  });

  it('given text that is not a time when reading it then nothing is returned', () => {
    const minutes = minutesAfterMidnight('noon');

    expect(minutes).toBeUndefined();
  });
});

describe('formatTimeOfDay', () => {
  it('given minutes after midnight when formatting then a 24-hour time is returned', () => {
    const time = formatTimeOfDay(1064);

    expect(time).toBe('17:44');
  });

  it('given minutes past the end of the day when formatting then the time wraps around', () => {
    const time = formatTimeOfDay(1440 + 5);

    expect(time).toBe('00:05');
  });

  it('given negative minutes when formatting then the time counts back from midnight', () => {
    const time = formatTimeOfDay(-60);

    expect(time).toBe('23:00');
  });
});

describe('endMinutesAfterMidnight', () => {
  it('given midnight as an end when reading it then it is the end of the day', () => {
    const minutes = endMinutesAfterMidnight('00:00:00');

    expect(minutes).toBe(1440);
  });

  it('given a regular end when reading it then the minutes after midnight are returned', () => {
    const minutes = endMinutesAfterMidnight('23:59');

    expect(minutes).toBe(1439);
  });
});

describe('formatBlockEnd', () => {
  it('given midnight as an end when formatting it then it shows 00:00 as set', () => {
    const label = formatBlockEnd('00:00:00');

    expect(label).toBe('00:00');
  });

  it('given a regular end with seconds when formatting it then hours and minutes show', () => {
    const label = formatBlockEnd('17:30:00');

    expect(label).toBe('17:30');
  });
});

describe('formatBlockRange', () => {
  it('given a block until midnight when formatting the range then it ends at 00:00', () => {
    const label = formatBlockRange('18:00:00', '00:00:00');

    expect(label).toBe('18:00–00:00');
  });
});
