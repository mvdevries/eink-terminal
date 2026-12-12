var FORECAST_HOST = 'https://api.open-meteo.com/v1/forecast';
var BEAUFORT_LIMITS = [1, 6, 12, 20, 29, 39, 50, 62, 75, 89, 103, 118];
var COMPASS = ['N', 'NO', 'O', 'ZO', 'Z', 'ZW', 'W', 'NW'];
var DAY_NAMES = ['zo', 'ma', 'di', 'wo', 'do', 'vr', 'za'];

var CONDITIONS = {
  zon: 'Zonnig',
  nacht: 'Helder',
  halfbewolkt: 'Half bewolkt',
  bewolkt: 'Bewolkt',
  mist: 'Mist',
  motregen: 'Motregen',
  regen: 'Regen',
  buien: 'Buien',
  onweer: 'Onweer',
  sneeuw: 'Sneeuw',
  'natte-sneeuw': 'Natte sneeuw',
  hagel: 'Hagel',
  ijzel: 'IJzel',
  vorst: 'Vorst',
  wind: 'Winderig',
  storm: 'Storm',
  hitte: 'Zonnig en heet'
};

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
  return COMPASS[Math.round(degrees / 45) % 8];
}

function iconForCode(code, isDay) {
  if (code === 0 || code === 1) {
    return isDay ? 'zon' : 'nacht';
  }
  if (code === 2) {
    return 'halfbewolkt';
  }
  if (code === 3) {
    return 'bewolkt';
  }
  if (code === 45 || code === 48) {
    return 'mist';
  }
  if (code === 56 || code === 57 || code === 66 || code === 67) {
    return 'ijzel';
  }
  if (code >= 51 && code <= 55) {
    return 'motregen';
  }
  if (code >= 61 && code <= 65) {
    return 'regen';
  }
  if (code === 71 || code === 73 || code === 75 || code === 77 || code === 85 || code === 86) {
    return 'sneeuw';
  }
  if (code >= 80 && code <= 82) {
    return 'buien';
  }
  if (code === 95) {
    return 'onweer';
  }
  if (code === 96 || code === 99) {
    return 'hagel';
  }
  return 'bewolkt';
}

function refineIcon(icon, maxTemp, gustKmh, isDay) {
  if (gustKmh >= 89 && (icon === 'zon' || icon === 'nacht' || icon === 'halfbewolkt' || icon === 'bewolkt' || icon === 'regen' || icon === 'buien')) {
    return 'storm';
  }
  if (maxTemp >= 30 && icon === 'zon') {
    return 'hitte';
  }
  if (gustKmh >= 50 && (icon === 'zon' || icon === 'halfbewolkt' || icon === 'bewolkt')) {
    return 'wind';
  }
  if (maxTemp <= -3 && (icon === 'zon' || icon === 'nacht')) {
    return 'vorst';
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

function buildUrl(latitude, longitude) {
  return FORECAST_HOST +
    '?latitude=' + latitude +
    '&longitude=' + longitude +
    '&current=temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m,wind_direction_10m,wind_gusts_10m,is_day' +
    '&hourly=temperature_2m,precipitation' +
    '&daily=weather_code,temperature_2m_max,temperature_2m_min,wind_speed_10m_max,wind_gusts_10m_max,wind_direction_10m_dominant,precipitation_sum,precipitation_probability_max,snowfall_sum,sunrise,sunset,uv_index_max' +
    '&timezone=Europe%2FAmsterdam&forecast_days=7&wind_speed_unit=kmh';
}

function uvLabel(uv) {
  if (uv >= 11) {
    return 'extreem';
  }
  if (uv >= 8) {
    return 'zeer hoog';
  }
  return 'hoog';
}

function buildExtra(daily, maxTemp) {
  var uv = Math.round(daily.uv_index_max[0]);
  if (uv >= 6 && maxTemp >= 25) {
    return { label: 'UV-index', value: String(uv), unit: uvLabel(uv) };
  }
  return { label: 'Zon op', value: clockOf(daily.sunrise[0]), unit: 'onder ' + clockOf(daily.sunset[0]) };
}

function buildPrecip(daily, nowTemp) {
  var probability = Math.round(daily.precipitation_probability_max[0] || 0);
  var snow = daily.snowfall_sum[0] || 0;
  if (snow > 0 && nowTemp <= 1) {
    return { label: 'Sneeuw', value: String(Math.round(snow)), unit: 'cm · ' + probability + '%', snow: true };
  }
  return { label: 'Regen', value: String(round1(daily.precipitation_sum[0] || 0)).replace('.', ','), unit: 'mm · ' + probability + '%', snow: false };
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

function buildDays(daily) {
  var days = [];
  for (var i = 0; i < daily.time.length; i++) {
    var weekday = weekdayOf(daily.time[i]);
    var max = Math.round(daily.temperature_2m_max[i]);
    var gust = Math.round(daily.wind_gusts_10m_max[i]);
    var snow = daily.snowfall_sum[i] || 0;
    days.push({
      name: DAY_NAMES[weekday],
      num: Number(daily.time[i].substring(8, 10)),
      weekend: weekday === 0 || weekday === 6,
      icon: refineIcon(iconForCode(daily.weather_code[i], true), max, gust, true),
      max: max,
      min: Math.round(daily.temperature_2m_min[i]),
      windBft: toBeaufort(daily.wind_speed_10m_max[i]),
      gustBft: toBeaufort(gust),
      dir: compass(daily.wind_direction_10m_dominant[i]),
      rain: snow > 0 && daily.temperature_2m_max[i] <= 1 ? Math.round(snow) : round1(daily.precipitation_sum[i] || 0)
    });
  }
  return days;
}

function data(ctx) {
  var latitude = requireNumber(ctx.settings.latitude, 'latitude', -90, 90);
  var longitude = requireNumber(ctx.settings.longitude, 'longitude', -180, 180);
  var forecast = ctx.http.getJson(buildUrl(latitude, longitude));
  var current = forecast.current;
  var daily = forecast.daily;
  var isDay = current.is_day === 1;
  var nowTemp = Math.round(current.temperature_2m);
  var gust = Math.round(current.wind_gusts_10m);
  var icon = refineIcon(iconForCode(current.weather_code, isDay), daily.temperature_2m_max[0], gust, isDay);
  var precip = buildPrecip(daily, nowTemp);
  var windKmh = Math.round(current.wind_speed_10m);

  return {
    location: String(ctx.settings.locationName || ''),
    updated: clockOf(current.time),
    now: {
      icon: icon,
      temp: nowTemp,
      condition: CONDITIONS[icon],
      feel: Math.round(current.apparent_temperature),
      humidity: Math.round(current.relative_humidity_2m),
      windKmh: windKmh,
      windBft: toBeaufort(windKmh),
      windDir: compass(current.wind_direction_10m),
      windRot: Math.round((current.wind_direction_10m + 180) % 360),
      gustKmh: gust,
      gustBft: toBeaufort(gust),
      precip: { label: precip.label, value: precip.value, unit: precip.unit },
      extra: buildExtra(daily, daily.temperature_2m_max[0])
    },
    hourly: buildHourly(forecast),
    rowLabel: precip.snow ? 'sneeuw' : 'regen',
    rowUnit: precip.snow ? 'cm' : 'mm',
    days: buildDays(daily)
  };
}
