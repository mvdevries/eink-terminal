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

var COORDINATES = /^\s*(-?\d+(?:\.\d+)?)\s*,\s*(-?\d+(?:\.\d+)?)\s*$/;
var ROUTE_HOST = 'https://api.tomtom.com';
var MIN_MESSAGE_DELAY_SECONDS = 60;
var CATEGORY_LABELS = {
  JAM: 'file',
  ROAD_WORK: 'wegwerkzaamheden',
  ROAD_CLOSURE: 'afsluiting',
  OTHER: 'verkeershinder'
};

function apiKey(ctx) {
  return encodeURIComponent(String(ctx.secrets.apiKey || ''));
}

function geocodeUrl(ctx, query) {
  return ROUTE_HOST + '/search/2/geocode/' + encodeURIComponent(query) + '.json'
    + '?limit=1&countrySet=NL&language=nl-NL&key=' + apiKey(ctx);
}

function resolvePlace(ctx, place) {
  var match = COORDINATES.exec(String(place || ''));
  if (match) {
    return match[1] + ',' + match[2];
  }
  var response = ctx.http.getJson(geocodeUrl(ctx, place));
  var first = response.results && response.results[0];
  if (!first || !first.position) {
    throw new Error('address not found: ' + place);
  }
  return first.position.lat + ',' + first.position.lon;
}

function routeUrl(ctx, from, to) {
  return ROUTE_HOST + '/routing/1/calculateRoute/' + from + ':' + to + '/json'
    + '?traffic=true&travelMode=car&routeType=fastest&maxAlternatives=' + ALTERNATIVE_COUNT
    + '&computeTravelTimeFor=all&sectionType=traffic&sectionType=importantRoadStretch'
    + '&language=nl-NL&key=' + apiKey(ctx);
}

function roadNumbersOf(section) {
  return (section.roadNumbers || []).map(function (number) {
    return typeof number === 'string' ? number : number.text;
  }).filter(Boolean);
}

function mainRoadOf(numbers) {
  return numbers.filter(function (number) { return /^[AN]\d/.test(number); })[0] || numbers[0] || null;
}

function stretchesOf(route) {
  return (route.sections || []).filter(function (section) {
    return section.sectionType === 'IMPORTANT_ROAD_STRETCH';
  });
}

function roadAt(stretches, pointIndex) {
  var covering = stretches.filter(function (section) {
    return section.startPointIndex <= pointIndex && pointIndex <= section.endPointIndex;
  })[0];
  return covering ? mainRoadOf(roadNumbersOf(covering)) : null;
}

function routeName(stretches) {
  var names = [];
  stretches.forEach(function (section) {
    var road = mainRoadOf(roadNumbersOf(section));
    if (road && names.indexOf(road) < 0 && names.length < 2) {
      names.push(road);
    }
  });
  return names.length > 0 ? names.join(' / ') : 'snelste route';
}

function warningsOf(route, stretches) {
  return (route.sections || []).filter(function (section) {
    return section.sectionType === 'TRAFFIC' && (section.delayInSeconds || 0) >= MIN_MESSAGE_DELAY_SECONDS;
  }).map(function (section) {
    var label = CATEGORY_LABELS[section.simpleCategory] || CATEGORY_LABELS.OTHER;
    var road = roadAt(stretches, section.startPointIndex);
    return {
      road: road || 'onderweg',
      text: label + ' · +' + minutes(section.delayInSeconds) + ' min'
    };
  });
}

function fetchRoutes(ctx, from, to) {
  var response = ctx.http.getJson(routeUrl(ctx, from, to));
  if (!response.routes || response.routes.length === 0) {
    throw new Error('route request failed');
  }
  return response.routes.map(function (route) {
    var summary = route.summary;
    var stretches = stretchesOf(route);
    var traffic = summary.travelTimeInSeconds;
    var normal = summary.noTrafficTravelTimeInSeconds || (traffic - (summary.trafficDelayInSeconds || 0));
    return {
      road: routeName(stretches),
      distanceKm: Math.round(summary.lengthInMeters / 1000),
      normalMinutes: minutes(normal),
      trafficMinutes: minutes(traffic),
      seconds: traffic,
      warnings: warningsOf(route, stretches)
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
      var key = warning.road + warning.text;
      if (!seen[key] && messages.length < MESSAGE_COUNT) {
        seen[key] = true;
        messages.push(warning);
      }
    });
  });
  return messages;
}

function data(ctx) {
  var settings = ctx.settings;
  var offsetHours = toInt(settings.utcOffsetHours, 0);
  var now = new Date();
  var origin = resolvePlace(ctx, settings.origin);
  var destination = resolvePlace(ctx, settings.destination);
  var outbound = fetchRoutes(ctx, origin, destination);
  var inbound = fetchRoutes(ctx, destination, origin);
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
