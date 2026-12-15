import { formatDateTime, formatPeriod, formatTime, sameDay } from './date-time-format';

describe('date time format', () => {
  it('given a Dutch locale when formatting a moment then the date is written out in Dutch with a 24-hour time', () => {
    const text = formatDateTime('2026-12-15T21:07:00', 'nl');

    expect(text).toBe('15 dec 2026, 21:07');
  });

  it('given an English locale when formatting a moment then the same medium date style with a 24-hour time is used', () => {
    const text = formatDateTime('2026-12-15T21:07:00', 'en');

    expect(text).toContain('Dec 15, 2026');
    expect(text).toContain('21:07');
  });

  it('given an English locale when formatting a time then it is still a 24-hour time', () => {
    const text = formatTime('2026-12-15T09:07:00', 'en');

    expect(text).toBe('09:07');
  });

  it('given an unreadable timestamp when formatting a moment then the raw text is kept', () => {
    const text = formatDateTime('not a date', 'nl');

    expect(text).toBe('not a date');
  });

  it('given a Dutch locale when formatting a time then only the 24-hour time shows', () => {
    const text = formatTime('2026-12-15T21:07:00', 'nl');

    expect(text).toBe('21:07');
  });

  it('given no timestamp when formatting a time then there is no text', () => {
    const text = formatTime(null, 'nl');

    expect(text).toBeUndefined();
  });

  it('given a period within one minute when formatting then only the start shows', () => {
    const text = formatPeriod('2026-12-15T10:00:00', '2026-12-15T10:00:30', 'nl');

    expect(text).toBe('15 dec 2026, 10:00');
  });

  it('given a period on one day when formatting then the end shows only its time', () => {
    const text = formatPeriod('2026-12-15T10:00:00', '2026-12-15T11:30:00', 'nl');

    expect(text).toBe('15 dec 2026, 10:00 – 11:30');
  });

  it('given a period over two days when formatting then the end shows its date as well', () => {
    const text = formatPeriod('2026-12-15T10:00:00', '2026-12-16T11:30:00', 'nl');

    expect(text).toBe('15 dec 2026, 10:00 – 16 dec 2026, 11:30');
  });

  it('given two moments on the same day when comparing then they are the same day', () => {
    const same = sameDay('2026-12-15T08:00:00', '2026-12-15T22:00:00');

    expect(same).toBe(true);
  });

  it('given moments on different days when comparing then they are not the same day', () => {
    const same = sameDay('2026-12-15T23:59:00', '2026-12-16T00:01:00');

    expect(same).toBe(false);
  });
});
