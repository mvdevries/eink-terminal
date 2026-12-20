var HOUR = 3600000;
var TEXTS = {
  en: {
    decimalSeparator: '.',
    offlineSince: function (time) { return 'offline since ' + time; },
    heatingOff: 'heating off',
    heating: 'heating',
    onTarget: 'on target',
    updated: function (time) { return 'updated ' + time; },
    sensorsOffline: function (count) { return count + (count === 1 ? ' sensor offline' : ' sensors offline'); }
  },
  nl: {
    decimalSeparator: ',',
    offlineSince: function (time) { return 'offline sinds ' + time; },
    heatingOff: 'verwarming uit',
    heating: 'verwarmt',
    onTarget: 'op doel',
    updated: function (time) { return 'bijgewerkt ' + time; },
    sensorsOffline: function (count) { return count + (count === 1 ? ' sensor offline' : ' sensoren offline'); }
  }
};
var T = TEXTS.en;

function useLanguage(settings) {
  T = settings && settings.locale === 'nl' ? TEXTS.nl : TEXTS.en;
}

function toNumber(value) {
  var n = parseFloat(value);
  return isNaN(n) ? null : n;
}

var ROOM_LIMIT = 3;

function parseRooms(raw) {
  var rooms = typeof raw === 'string' ? JSON.parse(raw) : raw;
  var names = rooms ? Object.keys(rooms) : [];
  if (names.length === 0) {
    throw new Error('rooms setting is empty');
  }
  return names.slice(0, ROOM_LIMIT).map(function (name) {
    return { label: name, device: String(rooms[name]).trim() };
  });
}

function pad(n) {
  return n < 10 ? '0' + n : '' + n;
}

function clock(date, offsetHours) {
  var shifted = new Date(date.getTime() + offsetHours * HOUR);
  return pad(shifted.getUTCHours()) + ':' + pad(shifted.getUTCMinutes());
}

function decimal(value) {
  return value.toFixed(1).replace('.', T.decimalSeparator);
}

function hostOf(value) {
  return String(value || '').trim().replace(/^https?:\/\//i, '').replace(/\/+$/, '');
}

function createClient(ctx) {
  var base = 'http://' + hostOf(ctx.settings.homeyHost);
  var options = { headers: { Authorization: 'Bearer ' + ctx.secrets.token } };
  return function get(path) {
    return ctx.http.getJson(base + path, options);
  };
}

function capability(device, name) {
  var capabilities = device && device.capabilitiesObj;
  return capabilities && capabilities[name] ? capabilities[name] : null;
}

function capabilityNumber(device, name) {
  var found = capability(device, name);
  return found ? toNumber(found.value) : null;
}

function insightsPath(deviceId) {
  var uri = 'homey:device:' + deviceId;
  return '/api/manager/insights/log/' + encodeURIComponent(uri) + '/'
    + encodeURIComponent(uri + ':measure_temperature') + '/entry?resolution=last24Hours';
}

function readHistory(get, deviceId) {
  try {
    var log = get(insightsPath(deviceId));
    return log && log.values ? log.values : [];
  } catch (error) {
    return [];
  }
}

function hourlySeries(values, start) {
  var parsed = [];
  for (var i = 0; i < values.length; i++) {
    var value = toNumber(values[i].v);
    if (value !== null) {
      parsed.push({ at: new Date(values[i].t).getTime(), value: value });
    }
  }
  var series = [];
  for (var k = 0; k <= 24; k++) {
    var moment = start + k * HOUR;
    var current = null;
    for (var j = 0; j < parsed.length; j++) {
      if (parsed[j].at <= moment) {
        current = parsed[j].value;
      }
    }
    if (current === null && parsed.length > 0 && k === 0) {
      current = parsed[0].value;
    }
    if (current !== null) {
      series.push(current);
    }
  }
  return series;
}

function trendLabel(series, current) {
  if (series.length < 2) {
    return '–';
  }
  var delta = current - series[Math.max(0, series.length - 2)];
  var arrow = delta > 0.05 ? '↑' : delta < -0.05 ? '↓' : '→';
  return arrow + ' ' + decimal(Math.abs(delta)) + '°';
}

function offlineSince(device, offsetHours) {
  var measured = capability(device, 'measure_temperature');
  return measured && measured.lastUpdated
    ? T.offlineSince(clock(new Date(measured.lastUpdated), offsetHours))
    : 'offline';
}

function readRoom(get, devices, room, start, offsetHours) {
  var device = devices[room.device];
  var temperature = capabilityNumber(device, 'measure_temperature');
  var offline = !device || device.available === false || temperature === null;
  var series = offline ? [] : hourlySeries(readHistory(get, room.device), start);
  var modeCapability = capability(device, 'thermostat_mode');
  var thermostatOff = !!(modeCapability && modeCapability.value === 'off');
  var target = thermostatOff ? null : capabilityNumber(device, 'target_temperature');
  var heating = !!(modeCapability && modeCapability.value === 'heat');
  var state = '';
  var mode = 'ok';
  if (offline) {
    state = offlineSince(device, offsetHours);
    mode = 'off';
  } else if (thermostatOff) {
    state = T.heatingOff;
  } else if (heating) {
    state = T.heating;
    mode = 'on';
  } else if (target !== null && Math.abs(temperature - target) <= 0.5) {
    state = T.onTarget;
  }
  return {
    label: room.label,
    offline: offline,
    temperature: offline ? null : temperature,
    humidity: capabilityNumber(device, 'measure_humidity'),
    target: target,
    trend: offline ? '–' : trendLabel(series, temperature),
    state: state,
    mode: mode,
    history: series
  };
}

var OUTSIDE_HOST = 'https://api.open-meteo.com/v1/forecast';

function readOutsideFromHomey(devices, deviceId) {
  return capabilityNumber(devices[deviceId], 'measure_temperature');
}

function readOutsideFromOpenMeteo(ctx) {
  var latitude = toNumber(ctx.settings.latitude);
  var longitude = toNumber(ctx.settings.longitude);
  if (latitude === null || longitude === null) {
    return null;
  }
  try {
    var forecast = ctx.http.getJson(OUTSIDE_HOST + '?latitude=' + latitude + '&longitude=' + longitude + '&current=temperature_2m');
    return forecast && forecast.current ? toNumber(forecast.current.temperature_2m) : null;
  } catch (error) {
    return null;
  }
}

function readOutside(ctx, devices) {
  var deviceId = String(ctx.settings.outside || '').trim();
  return deviceId ? readOutsideFromHomey(devices, deviceId) : readOutsideFromOpenMeteo(ctx);
}

function sparkRange(rooms, fallbackLow, fallbackHigh) {
  var values = [];
  rooms.forEach(function (room) {
    room.history.forEach(function (v) { values.push(v); });
    if (room.target !== null) {
      values.push(room.target);
    }
  });
  if (values.length === 0) {
    return { lo: fallbackLow, hi: fallbackHigh };
  }
  var lo = Math.floor(Math.min.apply(null, values)) - 1;
  var hi = Math.ceil(Math.max.apply(null, values)) + 1;
  return { lo: lo, hi: hi };
}

function data(ctx) {
  var settings = ctx.settings;
  useLanguage(settings);
  var offsetHours = toNumber(settings.utcOffsetHours) || 0;
  var get = createClient(ctx);
  var now = new Date();
  var start = now.getTime() - 24 * HOUR;
  var devices = get('/api/manager/devices/device') || {};
  var rooms = parseRooms(settings.rooms).map(function (room) {
    return readRoom(get, devices, room, start, offsetHours);
  });
  var live = rooms.filter(function (room) { return !room.offline; });
  var sum = 0;
  live.forEach(function (room) { sum += room.temperature; });
  var outside = readOutside(ctx, devices);
  var offlineCount = rooms.length - live.length;
  var low = toNumber(settings.scaleLow);
  var high = toNumber(settings.scaleHigh);
  return {
    updatedLabel: T.updated(clock(now, offsetHours)),
    badge: offlineCount > 0 ? T.sensorsOffline(offlineCount) : '',
    outside: outside,
    average: live.length > 0 ? sum / live.length : null,
    scale: { lo: low === null ? 14 : low, hi: high === null ? 22 : high },
    spark: sparkRange(rooms, 14, 22),
    rooms: rooms
  };
}
