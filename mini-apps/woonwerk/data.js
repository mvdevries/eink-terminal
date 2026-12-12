var HOUR = 3600000;
var MINUTE = 60000;
var WEEKDAYS = ['zo', 'ma', 'di', 'wo', 'do', 'vr', 'za'];
var MONTHS = ['jan', 'feb', 'mrt', 'apr', 'mei', 'jun', 'jul', 'aug', 'sep', 'okt', 'nov', 'dec'];
var JAM_THRESHOLD_MINUTES = 5;
var ALTERNATIVE_COUNT = 2;
var MESSAGE_COUNT = 2;

function pad(n) {
  return n < 10 ? '0' + n : '' + n;
}

function toInt(value, fallback) {
  var n = parseInt(value, 10);
  return isNaN(n) ? fallback : n;
}

function clock(date, offsetHours) {
  var shifted = new Date(date.getTime() + offsetHours * HOUR);
  return pad(shifted.getUTCHours()) + ':' + pad(shifted.getUTCMinutes());
}

function stamp(date, offsetHours) {
  var shifted = new Date(date.getTime() + offsetHours * HOUR);
  return WEEKDAYS[shifted.getUTCDay()] + ' ' + shifted.getUTCDate() + ' ' + MONTHS[shifted.getUTCMonth()] + ' · ' + clock(date, offsetHours);
}

function minutes(seconds) {
  return Math.round(seconds / 60);
}

function directionsUrl(ctx, from, to) {
  return 'https://maps.googleapis.com/maps/api/directions/json'
    + '?origin=' + encodeURIComponent(from)
    + '&destination=' + encodeURIComponent(to)
    + '&departure_time=now&traffic_model=best_guess&alternatives=true&language=nl&region=nl'
    + '&key=' + encodeURIComponent(ctx.secrets.apiKey);
}

function fetchRoutes(ctx, from, to) {
  var response = ctx.http.getJson(directionsUrl(ctx, from, to));
  if (response.status !== 'OK') {
    throw new Error('directions request failed: ' + response.status);
  }
  return response.routes.map(function (route) {
    var leg = route.legs[0];
    var normal = leg.duration.value;
    var traffic = leg.duration_in_traffic ? leg.duration_in_traffic.value : normal;
    return {
      road: route.summary,
      distanceKm: Math.round(leg.distance.value / 1000),
      normalMinutes: minutes(normal),
      trafficMinutes: minutes(traffic),
      seconds: traffic,
      warnings: route.warnings || []
    };
  }).sort(function (a, b) { return a.seconds - b.seconds; });
}

function delayOf(route) {
  return Math.max(0, route.trafficMinutes - route.normalMinutes);
}

function delayLabel(delay) {
  return delay >= JAM_THRESHOLD_MINUTES ? '+' + delay + ' min file' : delay > 0 ? '+' + delay + ' min' : 'geen vertraging';
}

function alternativeOf(route, best, now, offsetHours) {
  var difference = route.trafficMinutes - best.trafficMinutes;
  return {
    road: route.road,
    minutes: route.trafficMinutes,
    difference: difference > 0 ? '+' + difference + ' min' : 'zelfde tijd',
    arrival: clock(new Date(now.getTime() + route.seconds * 1000), offsetHours)
  };
}

function collectMessages(routes) {
  var seen = {};
  var messages = [];
  routes.forEach(function (route) {
    route.warnings.forEach(function (warning) {
      if (!seen[warning] && messages.length < MESSAGE_COUNT) {
        seen[warning] = true;
        messages.push({ road: route.road, text: warning });
      }
    });
  });
  return messages;
}

function data(ctx) {
  var settings = ctx.settings;
  var offsetHours = toInt(settings.utcOffsetHours, 0);
  var now = new Date();
  var outbound = fetchRoutes(ctx, settings.origin, settings.destination);
  var inbound = fetchRoutes(ctx, settings.destination, settings.origin);
  if (outbound.length === 0 || inbound.length === 0) {
    throw new Error('no route found');
  }
  var best = outbound[0];
  var back = inbound[0];
  var delay = delayOf(best);
  var backDelay = delayOf(back);
  return {
    updatedLabel: stamp(now, offsetHours),
    originLabel: settings.originLabel || 'Thuis',
    destinationLabel: settings.destinationLabel || 'Werk',
    status: delay >= JAM_THRESHOLD_MINUTES ? 'file' : 'rustig',
    badge: delay >= JAM_THRESHOLD_MINUTES ? 'file' : '',
    total: best.trafficMinutes,
    delay: delay,
    delayLabel: delayLabel(delay),
    via: 'via ' + best.road + ' · ' + best.distanceKm + ' km',
    depart: 'nu',
    arrive: clock(new Date(now.getTime() + best.seconds * 1000), offsetHours),
    road: best.road,
    alternatives: outbound.slice(1, 1 + ALTERNATIVE_COUNT).map(function (route) {
      return alternativeOf(route, best, now, offsetHours);
    }),
    messages: collectMessages(outbound),
    back: {
      minutes: back.trafficMinutes,
      delay: backDelay,
      delayLabel: backDelay > 0 ? '+' + backDelay + ' min' : 'normaal',
      via: 'via ' + back.road + ' · nu vertrekken'
    }
  };
}
