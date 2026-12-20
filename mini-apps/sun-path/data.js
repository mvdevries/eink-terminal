function toNumber(value, fallback) {
  var n = parseFloat(value);
  return isNaN(n) ? fallback : n;
}

function data(ctx) {
  var settings = ctx.settings || {};
  var minute = 60000;
  return {
    nowMs: Math.floor(Date.now() / minute) * minute,
    place: String(settings.placeName || '').trim() || 'Amsterdam Centraal',
    latitude: toNumber(settings.latitude, 52.3789),
    longitude: toNumber(settings.longitude, 4.9003),
    viewAzimuth: toNumber(settings.viewAzimuth, 315),
    viewElevation: toNumber(settings.viewElevation, 38),
    utcOffsetHours: toNumber(settings.utcOffsetHours, 1),
    summerTime: settings.summerTime !== false,
    locale: settings.locale === 'nl' ? 'nl' : 'en'
  };
}
