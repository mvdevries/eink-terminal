var DAY = 86400000;
var HOUR = 3600000;
var FORECAST_HOST = 'https://api.open-meteo.com/v1/forecast';
var TEXTS = {
  en: {
    dayLong: ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'],
    months: ['January', 'February', 'March', 'April', 'May', 'June', 'July', 'August', 'September', 'October', 'November', 'December'],
    dayLabel: function (day, date, month) { return day + ' ' + date + ' ' + month; },
    compass: ['N', 'NE', 'E', 'SE', 'S', 'SW', 'W', 'NW'],
    decimalSeparator: '.',
    untitled: '(untitled)',
    toWork: 'To work',
    conditions: {
      sun: 'Sunny', night: 'Clear', partlyCloudy: 'Partly cloudy', cloudy: 'Cloudy', fog: 'Fog', drizzle: 'Drizzle',
      rain: 'Rain', showers: 'Showers', thunder: 'Thunderstorm', snow: 'Snow', sleet: 'Sleet', hail: 'Hail',
      freezingRain: 'Freezing rain', frost: 'Frost', wind: 'Windy', storm: 'Storm', heat: 'Sunny and hot'
    }
  },
  nl: {
    dayLong: ['zondag', 'maandag', 'dinsdag', 'woensdag', 'donderdag', 'vrijdag', 'zaterdag'],
    months: ['januari', 'februari', 'maart', 'april', 'mei', 'juni', 'juli', 'augustus', 'september', 'oktober', 'november', 'december'],
    dayLabel: function (day, date, month) { return day + ' ' + date + ' ' + month; },
    compass: ['N', 'NO', 'O', 'ZO', 'Z', 'ZW', 'W', 'NW'],
    decimalSeparator: ',',
    untitled: '(zonder titel)',
    toWork: 'Naar werk',
    conditions: {
      sun: 'Zonnig', night: 'Helder', partlyCloudy: 'Half bewolkt', cloudy: 'Bewolkt', fog: 'Mist', drizzle: 'Motregen',
      rain: 'Regen', showers: 'Buien', thunder: 'Onweer', snow: 'Sneeuw', sleet: 'Natte sneeuw', hail: 'Hagel',
      freezingRain: 'IJzel', frost: 'Vorst', wind: 'Winderig', storm: 'Storm', heat: 'Zonnig en heet'
    }
  }
};
var T = TEXTS.en;

function useLanguage(settings) {
  T = settings && settings.locale === 'nl' ? TEXTS.nl : TEXTS.en;
}
var RULE_DAYS = { MO: 0, TU: 1, WE: 2, TH: 3, FR: 4, SA: 5, SU: 6 };
var CALENDARS = [
  { secret: 'icsWork', kind: 'x' },
  { secret: 'icsPrivate', kind: 'p' },
  { secret: 'icsBirthdays', kind: 'v' }
];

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
    title: raw.title || T.untitled,
    where: raw.where || '',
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
  } else if (name === 'LOCATION') {
    raw.where = unescapeText(value);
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
        where: event.where,
        kind: event.kind,
        allDay: event.allDay,
        start: start,
        end: start + (event.end - event.start)
      });
    });
  });
  return result;
}

var BEAUFORT_LIMITS = [1, 6, 12, 20, 29, 39, 50, 62, 75, 89, 103, 118];


function toBeaufort(kmh) {
  var count = 0;
  for (var i = 0; i < BEAUFORT_LIMITS.length; i++) {
    if (kmh >= BEAUFORT_LIMITS[i]) {
      count++;
    }
  }
  return count;
}

function compass(degrees) {
  return T.compass[Math.round(degrees / 45) % 8];
}

function iconForCode(code, isDay) {
  if (code === 0 || code === 1) {
    return isDay ? 'sun' : 'night';
  }
  if (code === 2) {
    return 'partlyCloudy';
  }
  if (code === 3) {
    return 'cloudy';
  }
  if (code === 45 || code === 48) {
    return 'fog';
  }
  if (code === 56 || code === 57 || code === 66 || code === 67) {
    return 'freezingRain';
  }
  if (code >= 51 && code <= 55) {
    return 'drizzle';
  }
  if (code >= 61 && code <= 65) {
    return 'rain';
  }
  if (code === 71 || code === 73 || code === 75 || code === 77 || code === 85 || code === 86) {
    return 'snow';
  }
  if (code >= 80 && code <= 82) {
    return 'showers';
  }
  if (code === 95) {
    return 'thunder';
  }
  if (code === 96 || code === 99) {
    return 'hail';
  }
  return 'cloudy';
}

function refineIcon(icon, maxTemp, gustKmh, isDay) {
  if (gustKmh >= 89 && (icon === 'sun' || icon === 'night' || icon === 'partlyCloudy' || icon === 'cloudy' || icon === 'rain' || icon === 'showers')) {
    return 'storm';
  }
  if (maxTemp >= 30 && icon === 'sun') {
    return 'heat';
  }
  if (gustKmh >= 50 && (icon === 'sun' || icon === 'partlyCloudy' || icon === 'cloudy')) {
    return 'wind';
  }
  if (maxTemp <= -3 && (icon === 'sun' || icon === 'night')) {
    return 'frost';
  }
  return icon;
}

function round1(value) {
  return Math.round(value * 10) / 10;
}

function requireNumber(value, name, min, max) {
  var number = Number(value);
  if (typeof value === 'boolean' || value === null || value === '' || isNaN(number) || number < min || number > max) {
    throw new Error('Invalid setting: ' + name);
  }
  return number;
}

function weekdayOf(dateText) {
  var parts = dateText.split('-');
  return new Date(Date.UTC(Number(parts[0]), Number(parts[1]) - 1, Number(parts[2]))).getUTCDay();
}

function hourOf(timeText) {
  return Number(timeText.substring(11, 13));
}

function clockOf(timeText) {
  return timeText.substring(11, 16);
}

function buildHourly(forecast) {
  var current = forecast.current.time;
  var times = forecast.hourly.time;
  var first = 0;
  for (var i = 0; i < times.length; i++) {
    if (times[i] >= current.substring(0, 13) + ':00') {
      first = i;
      break;
    }
  }
  var temps = [];
  var rain = [];
  for (var j = first; j < first + 12 && j < times.length; j++) {
    temps.push(Math.round(forecast.hourly.temperature_2m[j]));
    rain.push(round1(forecast.hourly.precipitation[j] || 0));
  }
  return { startHour: hourOf(times[first]), temps: temps, rain: rain };
}


function fetchCalendars(ctx) {
  var all = [];
  var configured = 0;
  CALENDARS.forEach(function (calendar) {
    var url = String(ctx.secrets[calendar.secret] || '').replace(/^webcal:\/\//i, 'https://');
    if (!url) {
      return;
    }
    if (url.indexOf('https://') !== 0) {
      throw new Error('Calendar URL must use https: ' + calendar.secret);
    }
    configured++;
    parseCalendar(ctx.http.getText(url), calendar).forEach(function (event) {
      all.push(event);
    });
  });
  if (configured === 0) {
    throw new Error('No calendar configured');
  }
  return all;
}


var TRAVEL_HOST = 'https://api.tomtom.com/routing/1/calculateRoute/';

function buildForecastUrl(latitude, longitude) {
  return FORECAST_HOST +
    '?latitude=' + latitude +
    '&longitude=' + longitude +
    '&current=temperature_2m,weather_code,wind_speed_10m,wind_direction_10m,wind_gusts_10m,is_day' +
    '&hourly=temperature_2m,precipitation' +
    '&daily=temperature_2m_max,temperature_2m_min,precipitation_sum,precipitation_probability_max,sunrise,sunset' +
    '&timezone=Europe%2FAmsterdam&forecast_days=1&wind_speed_unit=kmh';
}

function buildWeather(ctx) {
  var latitude = requireNumber(ctx.settings.latitude, 'latitude', -90, 90);
  var longitude = requireNumber(ctx.settings.longitude, 'longitude', -180, 180);
  var forecast = ctx.http.getJson(buildForecastUrl(latitude, longitude));
  var current = forecast.current;
  var daily = forecast.daily;
  var gust = Math.round(current.wind_gusts_10m);
  var icon = refineIcon(iconForCode(current.weather_code, current.is_day === 1), daily.temperature_2m_max[0], gust, current.is_day === 1);
  return {
    icon: icon,
    temp: Math.round(current.temperature_2m),
    condition: T.conditions[icon],
    max: Math.round(daily.temperature_2m_max[0]),
    min: Math.round(daily.temperature_2m_min[0]),
    windBft: toBeaufort(current.wind_speed_10m),
    windDir: compass(current.wind_direction_10m),
    rainMm: String(round1(daily.precipitation_sum[0] || 0)).replace('.', T.decimalSeparator),
    rainChance: Math.round(daily.precipitation_probability_max[0] || 0),
    sunrise: clockOf(daily.sunrise[0]),
    sunset: clockOf(daily.sunset[0]),
    hourly: buildHourly(forecast)
  };
}

function wallClock(wallMs) {
  var date = new Date(wallMs);
  return pad(date.getUTCHours()) + ':' + pad(date.getUTCMinutes());
}

function buildAgenda(occurrences, now, todayStart) {
  var allDay = [];
  var timed = [];
  occurrences.forEach(function (occurrence) {
    if (occurrence.allDay) {
      allDay.push(occurrence.title);
    } else if (occurrence.start >= todayStart && occurrence.start < todayStart + DAY) {
      timed.push(occurrence);
    }
  });
  timed.sort(function (a, b) { return a.start - b.start; });
  var upcoming = timed.filter(function (occurrence) { return occurrence.end > now; });
  var visible = upcoming.slice(0, allDay.length ? 6 : 7);
  return {
    total: timed.length,
    firstStart: timed.length ? wallClock(timed[0].start) : '',
    allDay: allDay.slice(0, 1),
    startedCount: visible.filter(function (occurrence) { return occurrence.start <= now; }).length,
    items: visible.map(function (occurrence) {
      return { start: wallClock(occurrence.start), end: wallClock(occurrence.end), title: occurrence.title, where: occurrence.where.split(',')[0], kind: occurrence.kind };
    })
  };
}

function findNext(occurrences, now, todayStart) {
  var upcoming = occurrences.filter(function (occurrence) {
    return !occurrence.allDay && occurrence.start > now && occurrence.start < todayStart + DAY;
  });
  upcoming.sort(function (a, b) { return a.start - b.start; });
  return upcoming.length ? upcoming[0] : null;
}

function parseLocation(value, name) {
  var parts = String(value || '').split(',');
  if (parts.length !== 2) {
    throw new Error('Invalid setting: ' + name);
  }
  var latitude = requireNumber(parts[0].trim(), name, -90, 90);
  var longitude = requireNumber(parts[1].trim(), name, -180, 180);
  return latitude + ',' + longitude;
}

function isoWithOffset(wallMs) {
  var date = new Date(wallMs);
  var offset = offsetAt(wallMs - HOUR) / HOUR;
  return date.getUTCFullYear() + '-' + pad(date.getUTCMonth() + 1) + '-' + pad(date.getUTCDate()) + 'T' +
    pad(date.getUTCHours()) + ':' + pad(date.getUTCMinutes()) + ':00+' + pad(offset) + ':00';
}

function routeUrl(ctx, origin, destination, arriveAt) {
  var key = String(ctx.secrets.tomtomKey || '');
  if (!key) {
    throw new Error('Missing secret: tomtomKey');
  }
  return TRAVEL_HOST + origin + ':' + destination + '/json?key=' + encodeURIComponent(key) +
    '&traffic=true&travelMode=car&routeType=fastest&maxAlternatives=1' +
    (arriveAt ? '&arriveAt=' + encodeURIComponent(arriveAt) : '');
}

function buildTravel(ctx, next) {
  var buffer = Math.max(0, Number(ctx.settings.arriveBeforeMinutes) || 0);
  var origin = parseLocation(ctx.settings.homeLocation, 'homeLocation');
  var destination = parseLocation(ctx.settings.workLocation, 'workLocation');
  var arriveWall = next.start - buffer * 60000;
  var response = ctx.http.getJson(routeUrl(ctx, origin, destination, isoWithOffset(arriveWall)));
  var best = response.routes[0].summary;
  var alternative = response.routes.length > 1 ? response.routes[1].summary : null;
  return {
    label: String(ctx.settings.workLabel || T.toWork),
    beforeTitle: next.title,
    beforeStart: wallClock(next.start),
    minutes: Math.round(best.travelTimeInSeconds / 60),
    delayMinutes: Math.round((best.trafficDelayInSeconds || 0) / 60),
    depart: String(best.departureTime).substring(11, 16),
    arrive: String(best.arrivalTime).substring(11, 16),
    alternativeMinutes: alternative ? Math.round(alternative.travelTimeInSeconds / 60) : null,
    bufferMinutes: buffer
  };
}

function attempt(action) {
  try {
    return action();
  } catch (error) {
    return null;
  }
}

function data(ctx) {
  useLanguage(ctx.settings);
  var now = toWall(Date.now());
  var todayStart = now - (now % DAY);
  var date = new Date(todayStart);
  var weather = attempt(function () { return buildWeather(ctx); });
  var occurrences = attempt(function () { return collectOccurrences(fetchCalendars(ctx), todayStart, todayStart + DAY); });
  var agenda = occurrences ? buildAgenda(occurrences, now, todayStart) : null;
  var next = occurrences ? findNext(occurrences, now, todayStart) : null;
  var travel = null;
  if (next && ctx.settings.homeLocation && ctx.settings.workLocation) {
    travel = attempt(function () { return buildTravel(ctx, next); });
  }
  if (!weather && !agenda) {
    throw new Error('No data available');
  }
  var thursday = new Date(todayStart + (3 - ((date.getUTCDay() + 6) % 7)) * DAY);
  var isoWeek = Math.floor((thursday.getTime() - Date.UTC(thursday.getUTCFullYear(), 0, 1)) / DAY / 7) + 1;

  return {
    dayLabel: T.dayLabel(T.dayLong[date.getUTCDay()], date.getUTCDate(), T.months[date.getUTCMonth()]),
    week: isoWeek,
    time: wallClock(now),
    weather: weather,
    agenda: agenda,
    travel: travel
  };
}
