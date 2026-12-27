var DAY = 86400000;
var HOUR = 3600000;
var WINDOW_HOURS = 8;
var TEXTS = {
  en: {
    days: ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'],
    months: ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'],
    untitled: '(untitled)'
  },
  nl: {
    days: ['zo', 'ma', 'di', 'wo', 'do', 'vr', 'za'],
    months: ['januari', 'februari', 'maart', 'april', 'mei', 'juni', 'juli', 'augustus', 'september', 'oktober', 'november', 'december'],
    untitled: '(zonder titel)'
  }
};
var DAY_NAMES = TEXTS.en.days;
var MONTH_NAMES = TEXTS.en.months;
var UNTITLED = TEXTS.en.untitled;

function useLanguage(settings) {
  var texts = settings && settings.locale === 'nl' ? TEXTS.nl : TEXTS.en;
  DAY_NAMES = texts.days;
  MONTH_NAMES = texts.months;
  UNTITLED = texts.untitled;
}
var RULE_DAYS = { MO: 0, TU: 1, WE: 2, TH: 3, FR: 4, SA: 5, SU: 6 };
var KINDS = ['x', 'p', 'v'];

function configuredCalendars(ctx) {
  var feeds = ctx.secrets.calendars;
  if (!feeds || typeof feeds !== 'object') {
    return [];
  }
  return Object.keys(feeds).map(function (name, index) {
    return { name: name, url: String(feeds[name] || ''), kind: KINDS[index % KINDS.length] };
  });
}

function lastSunday(year, month) {
  var last = new Date(Date.UTC(year, month + 1, 0));
  return last.getUTCDate() - last.getUTCDay();
}

function offsetAt(utcMs) {
  var year = new Date(utcMs).getUTCFullYear();
  var start = Date.UTC(year, 2, lastSunday(year, 2), 1);
  var end = Date.UTC(year, 9, lastSunday(year, 9), 1);
  return utcMs >= start && utcMs < end ? 2 * HOUR : HOUR;
}

function toWall(utcMs) {
  return utcMs + offsetAt(utcMs);
}

function pad(number) {
  return (number < 10 ? '0' : '') + number;
}

function parseIcsDate(value) {
  var match = /^(\d{4})(\d{2})(\d{2})(?:T(\d{2})(\d{2})(\d{2})?)?(Z)?$/.exec(value);
  if (!match) {
    return null;
  }
  var wall = Date.UTC(Number(match[1]), Number(match[2]) - 1, Number(match[3]), Number(match[4] || 0), Number(match[5] || 0), Number(match[6] || 0));
  if (match[7]) {
    wall = toWall(wall);
  }
  return { ms: wall, allDay: match[4] === undefined };
}

function unescapeText(text) {
  return text.replace(/\\[nN]/g, ' ').replace(/\\([,;\\])/g, '$1');
}

function unfold(text) {
  return text.replace(/\r?\n[ \t]/g, '').split(/\r?\n/);
}

function parseRule(value) {
  var rule = {};
  value.split(';').forEach(function (part) {
    var pair = part.split('=');
    rule[pair[0].toUpperCase()] = pair[1];
  });
  return rule;
}

function finishEvent(raw, calendar) {
  if (!raw.start || raw.cancelled) {
    return null;
  }
  var end = raw.end;
  if (!end) {
    end = { ms: raw.start.allDay ? raw.start.ms + DAY : raw.start.ms, allDay: raw.start.allDay };
  }
  return {
    title: raw.title || UNTITLED,
    uid: raw.uid,
    kind: calendar.kind,
    allDay: raw.start.allDay,
    start: raw.start.ms,
    end: Math.max(end.ms, raw.start.ms),
    rule: raw.rule,
    exdates: raw.exdates,
    recurrenceId: raw.recurrenceId
  };
}

function applyProperty(raw, name, value) {
  if (name === 'SUMMARY') {
    raw.title = unescapeText(value);
  } else if (name === 'DTSTART') {
    raw.start = parseIcsDate(value);
  } else if (name === 'DTEND') {
    raw.end = parseIcsDate(value);
  } else if (name === 'RRULE') {
    raw.rule = parseRule(value);
  } else if (name === 'EXDATE') {
    value.split(',').forEach(function (item) {
      var parsed = parseIcsDate(item);
      if (parsed) {
        raw.exdates.push(parsed.ms);
      }
    });
  } else if (name === 'RECURRENCE-ID') {
    var parsedId = parseIcsDate(value);
    raw.recurrenceId = parsedId ? parsedId.ms : null;
  } else if (name === 'UID') {
    raw.uid = value;
  } else if (name === 'STATUS') {
    raw.cancelled = value.toUpperCase() === 'CANCELLED';
  }
}

function parseCalendar(text, calendar) {
  var events = [];
  var raw = null;
  unfold(text).forEach(function (line) {
    if (line === 'BEGIN:VEVENT') {
      raw = { exdates: [] };
      return;
    }
    if (line === 'END:VEVENT') {
      var finished = raw ? finishEvent(raw, calendar) : null;
      if (finished) {
        events.push(finished);
      }
      raw = null;
      return;
    }
    var colon = line.indexOf(':');
    if (!raw || colon < 0) {
      return;
    }
    applyProperty(raw, line.substring(0, colon).split(';')[0].toUpperCase(), line.substring(colon + 1));
  });
  return events;
}

function weeklyOffsets(event) {
  var list = event.rule.BYDAY;
  if (!list) {
    return [(new Date(event.start).getUTCDay() + 6) % 7];
  }
  var offsets = [];
  list.split(',').forEach(function (code) {
    var offset = RULE_DAYS[code.replace(/[^A-Z]/g, '')];
    if (offset !== undefined) {
      offsets.push(offset);
    }
  });
  return offsets.sort(function (a, b) { return a - b; });
}

function candidatesFor(event, step, k, timeOfDay, startDay) {
  var frequency = event.rule.FREQ;
  if (frequency === 'DAILY') {
    return [startDay + k * step * DAY + timeOfDay];
  }
  if (frequency === 'WEEKLY') {
    var weekStart = startDay - ((new Date(event.start).getUTCDay() + 6) % 7) * DAY + k * step * 7 * DAY;
    return weeklyOffsets(event).map(function (offset) { return weekStart + offset * DAY + timeOfDay; });
  }
  var first = new Date(event.start);
  var month = frequency === 'MONTHLY' ? first.getUTCMonth() + k * step : first.getUTCMonth() + k * step * 12;
  var moved = new Date(Date.UTC(first.getUTCFullYear(), month, first.getUTCDate()));
  var expectedMonth = ((month % 12) + 12) % 12;
  return moved.getUTCMonth() === expectedMonth ? [moved.getTime() + timeOfDay] : [];
}

function firstIndex(event, step, from, duration) {
  var frequency = event.rule.FREQ;
  if (event.rule.COUNT || (frequency !== 'DAILY' && frequency !== 'WEEKLY')) {
    return 0;
  }
  var period = step * DAY * (frequency === 'DAILY' ? 1 : 7);
  return Math.max(0, Math.floor((from - duration - event.start) / period) - 1);
}

function expand(event, from, to, overrides) {
  var duration = event.end - event.start;
  var found = [];
  if (!event.rule) {
    if (event.end > from && event.start < to) {
      found.push(event.start);
    }
    return found;
  }
  var step = Math.max(1, parseInt(event.rule.INTERVAL || '1', 10));
  var limit = event.rule.COUNT ? parseInt(event.rule.COUNT, 10) : 0;
  var untilParsed = event.rule.UNTIL ? parseIcsDate(event.rule.UNTIL) : null;
  var until = untilParsed ? untilParsed.ms + (untilParsed.allDay ? DAY : 0) : Infinity;
  var timeOfDay = event.start % DAY;
  var startDay = event.start - timeOfDay;
  var produced = 0;
  for (var k = firstIndex(event, step, from, duration), guard = 0; guard < 4000; k++, guard++) {
    var candidates = candidatesFor(event, step, k, timeOfDay, startDay);
    for (var i = 0; i < candidates.length; i++) {
      var candidate = candidates[i];
      if (candidate < event.start) {
        continue;
      }
      produced++;
      if (candidate >= until || candidate >= to || (limit && produced > limit)) {
        return found;
      }
      var skipped = event.exdates.indexOf(candidate) >= 0 || overrides[event.uid + '|' + candidate] === true;
      if (candidate + duration > from && !skipped) {
        found.push(candidate);
      }
    }
  }
  return found;
}

function collectOccurrences(events, from, to) {
  var overrides = {};
  events.forEach(function (event) {
    if (event.recurrenceId) {
      overrides[event.uid + '|' + event.recurrenceId] = true;
    }
  });
  var result = [];
  events.forEach(function (event) {
    expand(event, from, to, overrides).forEach(function (start) {
      result.push({
        title: event.title,
        kind: event.kind,
        allDay: event.allDay,
        start: start,
        end: start + (event.end - event.start)
      });
    });
  });
  return result;
}

function layoutColumn(items) {
  items.sort(function (a, b) { return a.st - b.st || b.en - a.en; });
  var cluster = [];
  var clusterEnd = -1;
  var slotEnds = [];

  function flush() {
    var total = Math.min(3, slotEnds.length);
    cluster.forEach(function (item) {
      item.of = total;
      item.slot = Math.min(item.slot, total - 1);
    });
    cluster = [];
    slotEnds = [];
  }

  items.forEach(function (item) {
    if (cluster.length && item.st >= clusterEnd) {
      flush();
    }
    var slot = 0;
    while (slotEnds[slot] !== undefined && slotEnds[slot] > item.st) {
      slot++;
    }
    slotEnds[slot] = item.en;
    item.slot = slot;
    clusterEnd = Math.max(clusterEnd, item.en);
    cluster.push(item);
  });
  if (cluster.length) {
    flush();
  }
  return items;
}

function chooseStart(setting, nowHour) {
  var fixed = parseInt(setting, 10);
  if (fixed === 7 || fixed === 13 || fixed === 22) {
    return fixed;
  }
  return Math.max(0, Math.floor(nowHour) - 1);
}

function round2(value) {
  return Math.round(value * 100) / 100;
}

function mergeAllDay(items) {
  var merged = [];
  items.forEach(function (item) {
    var previous = merged[merged.length - 1];
    var continues = previous
      && previous.occurrence === item.occurrence
      && previous.col + previous.span === item.col
      && previous.extra === 0
      && item.extra === 0;
    if (continues) {
      previous.span += 1;
    } else {
      merged.push({ col: item.col, span: item.span, occurrence: item.occurrence, extra: item.extra });
    }
  });
  return merged.map(function (item) {
    return {
      col: item.col,
      span: item.span,
      title: item.occurrence.title + (item.extra > 0 ? ' +' + item.extra : ''),
      kind: item.occurrence.kind
    };
  });
}

function buildColumns(occurrences, todayStart, startHour) {
  var columns = [];
  var allDay = [];
  for (var column = 0; column < 7; column++) {
    var dayStart = todayStart + (column - 1) * DAY;
    var date = new Date(dayStart);
    columns.push({
      name: DAY_NAMES[date.getUTCDay()],
      num: date.getUTCDate(),
      weekend: date.getUTCDay() === 0 || date.getUTCDay() === 6,
      today: column === 1
    });
  }
  var events = [];
  for (var c = 0; c < 7; c++) {
    var start = todayStart + (c - 1) * DAY;
    var items = [];
    var dayAllDay = [];
    occurrences.forEach(function (occurrence) {
      if (occurrence.allDay) {
        if (occurrence.end > start && occurrence.start < start + DAY) {
          dayAllDay.push(occurrence);
        }
        return;
      }
      var st = round2((occurrence.start - start) / HOUR);
      var en = round2((occurrence.end - start) / HOUR);
      if (en > startHour && st < startHour + WINDOW_HOURS && en > st) {
        items.push({ col: c, st: st, en: en, title: occurrence.title, kind: occurrence.kind });
      }
    });
    layoutColumn(items).forEach(function (item) {
      events.push(item);
    });
    if (dayAllDay.length) {
      dayAllDay.sort(function (a, b) { return a.start - b.start; });
      allDay.push({ col: c, span: 1, occurrence: dayAllDay[0], extra: dayAllDay.length - 1 });
    }
  }
  return { columns: columns, events: events, allDay: mergeAllDay(allDay) };
}

function fetchCalendars(calendars, ctx) {
  var all = [];
  calendars.forEach(function (calendar) {
    var url = calendar.url.replace(/^webcal:\/\//i, 'https://');
    if (!url) {
      return;
    }
    if (url.indexOf('https://') !== 0) {
      throw new Error('Calendar URL must use https: ' + calendar.name);
    }
    parseCalendar(ctx.http.getText(url), calendar).forEach(function (event) {
      all.push(event);
    });
  });
  return all;
}

function isBlank(value) {
  return value === undefined || value === null || String(value).trim() === '';
}

function isSetUp(calendars) {
  return calendars.some(function (calendar) { return !isBlank(calendar.url); });
}

function data(ctx) {
  var calendars = configuredCalendars(ctx);
  if (!isSetUp(calendars)) {
    return { notSetUp: true };
  }
  useLanguage(ctx.settings);
  var events = fetchCalendars(calendars, ctx);
  var now = toWall(Date.now());
  var todayStart = now - (now % DAY);
  var nowHour = (now - todayStart) / HOUR;
  var startHour = chooseStart(ctx.settings.windowStart, nowHour);
  var occurrences = collectOccurrences(events, todayStart - DAY, todayStart + 6 * DAY);
  var built = buildColumns(occurrences, todayStart, startHour);
  var first = new Date(todayStart - DAY);
  var last = new Date(todayStart + 5 * DAY);

  return {
    sub: DAY_NAMES[first.getUTCDay()] + ' ' + first.getUTCDate() + ' – ' + DAY_NAMES[last.getUTCDay()] + ' ' + last.getUTCDate() + ' ' + MONTH_NAMES[last.getUTCMonth()],
    meta: pad(startHour % 24) + ':00 – ' + pad((startHour + WINDOW_HOURS) % 24) + ':00',
    startHour: startHour,
    windowHours: WINDOW_HOURS,
    nowHour: round2(nowHour),
    nowLabel: pad(Math.floor(nowHour)) + ':' + pad(Math.floor((nowHour % 1) * 60)),
    nextDayNote: startHour + WINDOW_HOURS > 24,
    columns: built.columns,
    allDay: built.allDay,
    events: built.events,
    calendars: calendars.map(function (calendar) {
      return { name: calendar.name, kind: calendar.kind };
    })
  };
}
