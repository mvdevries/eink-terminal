var FORECAST_HOST = 'https://api.open-meteo.com/v1/forecast';
var BEAUFORT_LIMITS = [1, 6, 12, 20, 29, 39, 50, 62, 75, 89, 103, 118];
var TEXTS = {
  en: {
    compass: ['N', 'NE', 'E', 'SE', 'S', 'SW', 'W', 'NW'],
    days: ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'],
    decimalSeparator: '.',
    conditions: {
      sun: 'Sunny',
      night: 'Clear',
      partlyCloudy: 'Partly cloudy',
      cloudy: 'Cloudy',
      fog: 'Fog',
      drizzle: 'Drizzle',
      rain: 'Rain',
      showers: 'Showers',
      thunder: 'Thunderstorm',
      snow: 'Snow',
      sleet: 'Sleet',
      hail: 'Hail',
      freezingRain: 'Freezing rain',
      frost: 'Frost',
      wind: 'Windy',
      storm: 'Storm',
      heat: 'Sunny and hot'
    },
    uvExtreme: 'extreme',
    uvVeryHigh: 'very high',
    uvHigh: 'high',
    uvIndex: 'UV index',
    sunrise: 'Sunrise',
    sunset: function (time) { return 'sets ' + time; },
    snow: 'Snow',
    rain: 'Rain',
    snowRow: 'snow',
    rainRow: 'rain'
  },
  nl: {
    compass: ['N', 'NO', 'O', 'ZO', 'Z', 'ZW', 'W', 'NW'],
    days: ['zo', 'ma', 'di', 'wo', 'do', 'vr', 'za'],
    decimalSeparator: ',',
    conditions: {
      sun: 'Zonnig',
      night: 'Helder',
      partlyCloudy: 'Half bewolkt',
      cloudy: 'Bewolkt',
      fog: 'Mist',
      drizzle: 'Motregen',
      rain: 'Regen',
      showers: 'Buien',
      thunder: 'Onweer',
      snow: 'Sneeuw',
      sleet: 'Natte sneeuw',
      hail: 'Hagel',
      freezingRain: 'IJzel',
      frost: 'Vorst',
      wind: 'Winderig',
      storm: 'Storm',
      heat: 'Zonnig en heet'
    },
    uvExtreme: 'extreem',
    uvVeryHigh: 'zeer hoog',
    uvHigh: 'hoog',
    uvIndex: 'UV-index',
    sunrise: 'Zon op',
    sunset: function (time) { return 'onder ' + time; },
    snow: 'Sneeuw',
    rain: 'Regen',
    snowRow: 'sneeuw',
    rainRow: 'regen'
  }
};
var T = TEXTS.en;

function useLanguage(settings) {
  T = settings && settings.locale === 'nl' ? TEXTS.nl : TEXTS.en;
}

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
    return T.uvExtreme;
  }
  if (uv >= 8) {
    return T.uvVeryHigh;
  }
  return T.uvHigh;
}

function buildExtra(daily, maxTemp) {
  var uv = Math.round(daily.uv_index_max[0]);
  if (uv >= 6 && maxTemp >= 25) {
    return { label: T.uvIndex, value: String(uv), unit: uvLabel(uv) };
  }
  return { label: T.sunrise, value: clockOf(daily.sunrise[0]), unit: T.sunset(clockOf(daily.sunset[0])) };
}

function buildPrecip(daily, nowTemp) {
  var probability = Math.round(daily.precipitation_probability_max[0] || 0);
  var snow = daily.snowfall_sum[0] || 0;
  if (snow > 0 && nowTemp <= 1) {
    return { label: T.snow, value: String(Math.round(snow)), unit: 'cm · ' + probability + '%', snow: true };
  }
  return { label: T.rain, value: String(round1(daily.precipitation_sum[0] || 0)).replace('.', T.decimalSeparator), unit: 'mm · ' + probability + '%', snow: false };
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
      name: T.days[weekday],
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
  useLanguage(ctx.settings);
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
      condition: T.conditions[icon],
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
    rowLabel: precip.snow ? T.snowRow : T.rainRow,
    rowUnit: precip.snow ? 'cm' : 'mm',
    days: buildDays(daily)
  };
}
