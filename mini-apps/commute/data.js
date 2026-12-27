var HOUR = 3600000;
var MINUTE = 60000;
var TEXTS = {
  en: {
    weekdays: ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'],
    months: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'],
    categories: { JAM: 'traffic jam', ROAD_WORK: 'road works', ROAD_CLOSURE: 'road closure', OTHER: 'traffic disruption' },
    fastestRoute: 'fastest route',
    onTheWay: 'on the way',
    jamDelay: function (delay) { return '+' + delay + ' min jam'; },
    noDelay: 'no delay',
    sameTime: 'same time',
    jam: 'jam',
    now: 'now',
    normal: 'normal',
    leaveNow: 'leave now',
    home: 'Home',
    work: 'Work'
  },
  nl: {
    weekdays: ['zo', 'ma', 'di', 'wo', 'do', 'vr', 'za'],
    months: ['jan', 'feb', 'mrt', 'apr', 'mei', 'jun', 'jul', 'aug', 'sep', 'okt', 'nov', 'dec'],
    categories: { JAM: 'file', ROAD_WORK: 'wegwerkzaamheden', ROAD_CLOSURE: 'afsluiting', OTHER: 'verkeershinder' },
    fastestRoute: 'snelste route',
    onTheWay: 'onderweg',
    jamDelay: function (delay) { return '+' + delay + ' min file'; },
    noDelay: 'geen vertraging',
    sameTime: 'zelfde tijd',
    jam: 'file',
    now: 'nu',
    normal: 'normaal',
    leaveNow: 'nu vertrekken',
    home: 'Thuis',
    work: 'Werk'
  }
};
var T = TEXTS.en;

function useLanguage(settings) {
  T = settings && settings.locale === 'nl' ? TEXTS.nl : TEXTS.en;
}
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
  return T.weekdays[shifted.getUTCDay()] + ' ' + shifted.getUTCDate() + ' ' + T.months[shifted.getUTCMonth()] + ' · ' + clock(date, offsetHours);
}

function minutes(seconds) {
  return Math.round(seconds / 60);
}

var COORDINATES = /^\s*(-?\d+(?:\.\d+)?)\s*,\s*(-?\d+(?:\.\d+)?)\s*$/;
var ROUTE_HOST = 'https://api.tomtom.com';
var MIN_MESSAGE_DELAY_SECONDS = 60;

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

function routeUrl(ctx, from, to, detailed) {
  return ROUTE_HOST + '/routing/1/calculateRoute/' + from + ':' + to + '/json'
    + '?traffic=true&travelMode=car&routeType=fastest&maxAlternatives=' + ALTERNATIVE_COUNT
    + '&computeTravelTimeFor=all&sectionType=traffic&sectionType=importantRoadStretch'
    + (detailed ? '&instructionsType=coded&extendedRouteRepresentation=travelTime' : '')
    + '&language=nl-NL&key=' + apiKey(ctx);
}

function strictMainRoad(numbers) {
  return numbers.filter(function (number) { return /^[AN]\d/.test(number); })[0] || null;
}

function instructionsOf(route) {
  return route.guidance && route.guidance.instructions ? route.guidance.instructions : [];
}

function pointCount(route) {
  return route.legs && route.legs[0] && route.legs[0].points ? route.legs[0].points.length : 0;
}

function timeAnchors(route) {
  var anchors = [{ index: 0, seconds: 0 }];
  (route.progress || []).forEach(function (entry) {
    anchors.push({ index: entry.pointIndex, seconds: entry.travelTimeInSeconds || 0 });
  });
  instructionsOf(route).forEach(function (instruction) {
    anchors.push({ index: instruction.pointIndex, seconds: instruction.travelTimeInSeconds || 0 });
  });
  anchors.push({ index: Math.max(0, pointCount(route) - 1), seconds: route.summary.travelTimeInSeconds });
  return anchors.sort(function (a, b) { return a.index - b.index; });
}

function secondsAt(anchors, index) {
  var before = anchors[0];
  for (var i = 1; i < anchors.length; i++) {
    var after = anchors[i];
    if (after.index >= index) {
      var span = after.index - before.index;
      return span <= 0 ? after.seconds : before.seconds + (after.seconds - before.seconds) * (index - before.index) / span;
    }
    before = after;
  }
  return before.seconds;
}

function roadsByPoint(route) {
  var roads = [];
  var stretches = stretchesOf(route);
  var instructions = instructionsOf(route);
  var current = null;
  var next = 0;
  for (var index = 0; index < pointCount(route); index++) {
    while (next < instructions.length && instructions[next].pointIndex <= index) {
      var numbers = instructions[next].roadNumbers || [];
      var road = strictMainRoad(numbers);
      current = road || (numbers.length > 0 ? current : null);
      next++;
    }
    var stretchRoad = roadAt(stretches, index);
    roads.push(stretchRoad && /^[AN]\d/.test(stretchRoad) ? stretchRoad : current);
  }
  return roads;
}

function configuredRoads(ctx) {
  return String(ctx.settings.roads || '').split(/[\s,;>→]+/).map(function (road) {
    return road.trim().toUpperCase();
  }).filter(Boolean);
}

function roadOrder(roads) {
  var order = [];
  roads.forEach(function (road) {
    if (road && order.indexOf(road) < 0) {
      order.push(road);
    }
  });
  return order;
}

function roadSpans(roads, wanted) {
  return wanted.map(function (road) {
    var first = roads.indexOf(road);
    return { road: road, first: first, last: first < 0 ? -1 : roads.lastIndexOf(road) };
  }).filter(function (span) { return span.first >= 0; })
    .sort(function (a, b) { return a.first - b.first; });
}

function segmentsOf(route, wanted) {
  var roads = roadsByPoint(route);
  var anchors = timeAnchors(route);
  var total = route.summary.travelTimeInSeconds;
  var spans = roadSpans(roads, wanted.length > 0 ? wanted : roadOrder(roads));
  var segments = [];
  var cursor = 0;
  spans.forEach(function (span, position) {
    var start = secondsAt(anchors, span.first);
    var nextSpan = spans[position + 1];
    var end = nextSpan ? secondsAt(anchors, nextSpan.first) : secondsAt(anchors, span.last);
    if (start > cursor) {
      segments.push({ road: null, from: cursor, to: start });
    }
    segments.push({ road: span.road, from: start, to: end });
    cursor = end;
  });
  if (cursor < total) {
    segments.push({ road: null, from: cursor, to: total });
  }
  return { segments: segments, anchors: anchors, total: total };
}

function delaysOf(route, anchors) {
  return (route.sections || []).filter(function (section) {
    return section.sectionType === 'TRAFFIC' && (section.delayInSeconds || 0) > 0;
  }).map(function (section) {
    return { at: secondsAt(anchors, section.startPointIndex), seconds: section.delayInSeconds };
  });
}

function describeSegments(route, wanted) {
  var built = segmentsOf(route, wanted);
  var delays = delaysOf(route, built.anchors);
  return built.segments.map(function (segment) {
    var delay = 0;
    delays.forEach(function (entry) {
      if (entry.at >= segment.from && entry.at < segment.to) {
        delay += entry.seconds;
      }
    });
    var delayMinutes = minutes(delay);
    return {
      road: segment.road,
      minutes: minutes(segment.to - segment.from),
      startFraction: built.total > 0 ? segment.from / built.total : 0,
      endFraction: built.total > 0 ? segment.to / built.total : 0,
      delayMinutes: delayMinutes,
      jam: delayMinutes >= JAM_THRESHOLD_MINUTES
    };
  });
}

function samePoint(first, second) {
  return !!first && !!second
    && Math.abs(first.latitude - second.latitude) < 0.00001
    && Math.abs(first.longitude - second.longitude) < 0.00001;
}

function branchOf(main, alternative) {
  var mainPoints = main.legs[0].points;
  var points = alternative.legs[0].points;
  var shared = 0;
  while (shared < points.length && shared < mainPoints.length && samePoint(points[shared], mainPoints[shared])) {
    shared++;
  }
  var anchors = timeAnchors(main);
  var at = secondsAt(anchors, Math.max(0, shared - 1));
  var mainRoads = roadOrder(roadsByPoint(main));
  var ownRoads = roadsByPoint(alternative).slice(shared);
  var divergent = roadOrder(ownRoads).filter(function (road) { return mainRoads.indexOf(road) < 0; })[0];
  return {
    fraction: main.summary.travelTimeInSeconds > 0 ? at / main.summary.travelTimeInSeconds : 0,
    road: divergent || null
  };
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
  return names.length > 0 ? names.join(' / ') : T.fastestRoute;
}

function warningsOf(route, stretches) {
  return (route.sections || []).filter(function (section) {
    return section.sectionType === 'TRAFFIC' && (section.delayInSeconds || 0) >= MIN_MESSAGE_DELAY_SECONDS;
  }).map(function (section) {
    var label = T.categories[section.simpleCategory] || T.categories.OTHER;
    var road = roadAt(stretches, section.startPointIndex);
    return {
      road: road || T.onTheWay,
      text: label + ' · +' + minutes(section.delayInSeconds) + ' min'
    };
  });
}

function isFiniteNumber(value) {
  return typeof value === 'number' && isFinite(value);
}

function hasTimeAndDistance(route) {
  return !!route && !!route.summary
    && isFiniteNumber(route.summary.travelTimeInSeconds)
    && isFiniteNumber(route.summary.lengthInMeters);
}

function fetchRoutes(ctx, from, to, detailed) {
  var response = ctx.http.getJson(routeUrl(ctx, from, to, detailed));
  var usableRoutes = (response.routes || []).filter(hasTimeAndDistance);
  if (usableRoutes.length === 0) {
    throw new Error('route request failed');
  }
  return usableRoutes.map(function (route) {
    var summary = route.summary;
    var stretches = stretchesOf(route);
    var traffic = summary.travelTimeInSeconds;
    var normal = summary.noTrafficTravelTimeInSeconds || (traffic - (summary.trafficDelayInSeconds || 0));
    return {
      raw: route,
      road: routeName(stretches),
      distanceKm: Math.round(summary.lengthInMeters / 1000),
      normalMinutes: minutes(normal),
      trafficMinutes: minutes(traffic),
      seconds: traffic,
      warnings: warningsOf(route, stretches)
    };
  }).sort(function (a, b) { return a.seconds - b.seconds; });
}

function viaRoads(segments, fallback) {
  var roads = segments.filter(function (segment) { return segment.road; }).map(function (segment) { return segment.road; });
  return roads.length > 0 ? roads.join(' / ') : fallback;
}

function delayOf(route) {
  return Math.max(0, route.trafficMinutes - route.normalMinutes);
}

function delayLabel(delay) {
  return delay >= JAM_THRESHOLD_MINUTES ? T.jamDelay(delay) : delay > 0 ? '+' + delay + ' min' : T.noDelay;
}

function alternativeOf(route, best, now, offsetHours) {
  var difference = route.trafficMinutes - best.trafficMinutes;
  var branch = best.raw.legs && route.raw.legs ? branchOf(best.raw, route.raw) : { fraction: 0, road: null };
  return {
    road: branch.road || route.road,
    branchFraction: branch.fraction,
    minutes: route.trafficMinutes,
    difference: difference > 0 ? '+' + difference + ' min' : T.sameTime,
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

function isBlank(value) {
  return value === undefined || value === null || String(value).trim() === '';
}

function isSetUp(ctx) {
  return !isBlank(ctx.settings.origin) && !isBlank(ctx.settings.destination) && !isBlank(ctx.secrets.apiKey);
}

function data(ctx) {
  if (!isSetUp(ctx)) {
    return { notSetUp: true };
  }
  var settings = ctx.settings;
  useLanguage(settings);
  var offsetHours = toInt(settings.utcOffsetHours, 0);
  var now = new Date();
  var origin = resolvePlace(ctx, settings.origin);
  var destination = resolvePlace(ctx, settings.destination);
  var outbound = fetchRoutes(ctx, origin, destination, true);
  var inbound = fetchRoutes(ctx, destination, origin, false);
  if (outbound.length === 0 || inbound.length === 0) {
    throw new Error('no route found');
  }
  var best = outbound[0];
  var segments = describeSegments(best.raw, configuredRoads(ctx));
  var back = inbound[0];
  var delay = delayOf(best);
  var backDelay = delayOf(back);
  return {
    updatedLabel: stamp(now, offsetHours),
    originLabel: settings.originLabel || T.home,
    destinationLabel: settings.destinationLabel || T.work,
    status: delay >= JAM_THRESHOLD_MINUTES ? 'jam' : 'calm',
    badge: delay >= JAM_THRESHOLD_MINUTES ? T.jam : '',
    total: best.trafficMinutes,
    delay: delay,
    delayLabel: delayLabel(delay),
    via: 'via ' + viaRoads(segments, best.road) + ' · ' + best.distanceKm + ' km',
    depart: T.now,
    arrive: clock(new Date(now.getTime() + best.seconds * 1000), offsetHours),
    road: best.road,
    segments: segments,
    alternatives: outbound.slice(1, 1 + ALTERNATIVE_COUNT).map(function (route) {
      return alternativeOf(route, best, now, offsetHours);
    }),
    messages: collectMessages(outbound),
    back: {
      minutes: back.trafficMinutes,
      delay: backDelay,
      delayLabel: backDelay > 0 ? '+' + backDelay + ' min' : T.normal,
      via: 'via ' + back.road + ' · ' + T.leaveNow
    }
  };
}
