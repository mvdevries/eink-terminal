(function () {
  var h = window.dom.h;
  var s = window.dom.s;
  var D2R = Math.PI / 180;
  var HOUR = 3600000;
  var DAY = 86400000;
  var CX = 262;
  var CY = 268;
  var SKY_RADIUS = 188;
  var EARTH_RADIUS = 52;
  var SUMMER_SOLSTICE = 172;
  var EQUINOX = 79;
  var WINTER_SOLSTICE = 355;
  var TEXTS = {
    en: {
      heading: 'Sun path',
      hourSuffix: 'h',
      from: function (place) { return 'from ' + place; },
      days: ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'],
      months: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'],
      dateLabel: function (day, date, month) { return day + ' ' + date + ' ' + month; },
      directions: ['N', 'NE', 'E', 'SE', 'S', 'SW', 'W', 'NW'],
      decimalSeparator: '.',
      today: 'today',
      summerSolstice: 'Jun 21',
      equinox: 'Mar 20',
      winterSolstice: 'Dec 21',
      altitudeNow: 'SUN ALTITUDE NOW',
      aboveHorizon: 'above the horizon',
      belowHorizon: 'below the horizon',
      rise: 'Rise',
      set: 'Set',
      dayLength: 'Day length',
      highest: 'HIGHEST POINT OF THE DAY',
      night: 'NIGHT',
      seasons: ['WINTER', 'WINTER', 'SPRING', 'SPRING', 'SPRING', 'SUMMER', 'SUMMER', 'SUMMER', 'AUTUMN', 'AUTUMN', 'AUTUMN', 'WINTER']
    },
    nl: {
      heading: 'Zonbaan',
      hourSuffix: 'u',
      from: function (place) { return 'vanuit ' + place; },
      days: ['zo', 'ma', 'di', 'wo', 'do', 'vr', 'za'],
      months: ['jan', 'feb', 'mrt', 'apr', 'mei', 'jun', 'jul', 'aug', 'sep', 'okt', 'nov', 'dec'],
      dateLabel: function (day, date, month) { return day + ' ' + date + ' ' + month; },
      directions: ['N', 'NO', 'O', 'ZO', 'Z', 'ZW', 'W', 'NW'],
      decimalSeparator: ',',
      today: 'vandaag',
      summerSolstice: '21 jun',
      equinox: '20 mrt',
      winterSolstice: '21 dec',
      altitudeNow: 'ZONHOOGTE NU',
      aboveHorizon: 'boven de horizon',
      belowHorizon: 'onder de horizon',
      rise: 'Op',
      set: 'Onder',
      dayLength: 'Daglengte',
      highest: 'HOOGSTE STAND OP DE DAG',
      night: 'NACHT',
      seasons: ['WINTER', 'WINTER', 'LENTE', 'LENTE', 'LENTE', 'ZOMER', 'ZOMER', 'ZOMER', 'HERFST', 'HERFST', 'HERFST', 'WINTER']
    }
  };
  var TEXT = TEXTS.en;
  var DIRECTIONS = TEXT.directions;

  function useLanguage(locale) {
    TEXT = locale === 'nl' ? TEXTS.nl : TEXTS.en;
    DIRECTIONS = TEXT.directions;
  }
  var LAND = {
    eurasia: [[-9,37],[-9,43],[-1.5,43.5],[-1.5,46],[-4.5,48.5],[-1.5,49.5],[1.5,50.5],[4,51.5],[5,53],[8.5,54],[8.5,57],[10.5,57.5],[10.5,54.5],[14,54],[19,54.5],[21,55.5],[21.5,57],[24,57.5],[24,59.5],[28,59.5],[30,60],[34,64],[40,66],[44,68],[54,68.5],[60,69],[68,69],[73,72],[80,73],[88,75],[100,77],[112,74],[130,71],[140,72],[160,70],[170,70],[180,68],[180,65],[178,64.5],[170,60],[163,60],[160,55],[156,51],[156,57],[160,61],[155,59.5],[143,59],[137,54],[141,52],[140,48],[135,43],[130,42.5],[129,36],[126.5,34.5],[126,37.5],[122,40],[118,39],[120,36],[122,37],[119,34],[122,30],[121.5,25.5],[117,23],[111,21.5],[108,21.5],[106,18],[109,12],[105,9],[103,10.5],[100.5,13.5],[100,8],[103.5,1.5],[101,3],[98.5,8],[98,16],[94,17],[94,21],[91,22.5],[87,21],[80,15.5],[80,10],[77.5,8],[73,17],[72.8,21],[68,23.5],[66,25.5],[57,25.5],[56,27],[51,28],[48.5,30],[50,26.5],[51.5,24.5],[56,26],[56.5,24],[59.5,22.5],[55,17],[52,16],[43.5,12.7],[42.5,16],[39,21.5],[35,28],[34.5,29.5],[34.5,31],[35.5,34],[36,36.5],[32,36.5],[28,36.7],[26.5,38.5],[26.2,40.5],[23.5,40],[22.5,36.5],[21,38.5],[19.5,41],[18,42.5],[15.5,44],[13.7,45.6],[12.3,44.8],[13.6,43.5],[16,41.9],[18.5,40.2],[16.5,39],[15.7,38],[16,39.5],[15.5,40],[12.5,41.5],[10.5,43],[8.8,44.4],[7.5,43.8],[4,43.5],[3,42.5],[0,39],[-0.5,38.2],[-2,36.8],[-5.5,36],[-6.5,36.8]],
    scandinavie: [[5,58.5],[6,62],[12,66],[16,69],[23,70.5],[30,70],[29,68],[30,63],[30,61],[27,60.5],[23,60],[21.5,61],[24,65.5],[21,63],[17.5,60.5],[19,59],[16.5,57],[13,55.5],[11,58],[8,58]],
    afrika: [[-5.5,36],[-2,35.2],[3,36.8],[10,37.2],[11,35],[10,33.5],[15,32.5],[20,32],[20,30.5],[25,32],[29,31],[32,31.2],[32.5,30],[34,27],[37,21.5],[38.5,18],[41,14.5],[43.2,12.5],[44,11],[51,11.8],[51,10.5],[48,5],[42,-1],[40,-4],[39,-8],[40.5,-11],[40.5,-15],[37,-18],[35,-24],[33,-25.5],[32.5,-28.5],[30,-31.5],[26,-34],[20,-34.8],[18.5,-34],[17.5,-30],[15,-27],[14.5,-22],[11.8,-17],[13.5,-12],[12,-6],[9,-1],[9.5,3.5],[8.5,4.5],[5,5.5],[1,6],[-4,5.2],[-7.5,4.4],[-12,7.5],[-15,11],[-17,14.5],[-16.5,19],[-13,24],[-10,29],[-9.5,32],[-6.5,34.5]],
    madagaskar: [[49.5,-12],[50.5,-15.5],[47,-25],[44,-24.5],[43.5,-21],[44.5,-16],[48,-13.5]],
    amerika: [[-168,66],[-165,60],[-158,57],[-150,60],[-140,60],[-130,55],[-125,49],[-124,40],[-117,32.5],[-110,23],[-105,20],[-97,16],[-92,14.5],[-87,13],[-83,8.5],[-79.5,9],[-77.5,8.5],[-76,2],[-80,-2],[-81,-5],[-77,-12],[-71,-18],[-70.5,-27],[-72.5,-40],[-75,-47],[-72,-53],[-68,-55],[-65,-54],[-66,-48],[-64,-41],[-58,-38.5],[-53,-34],[-48.5,-28],[-41,-22.5],[-39,-14],[-35,-7],[-35,-5.5],[-44,-2.5],[-50,0],[-51,4.5],[-58,7],[-62,10.5],[-67,10.5],[-72,12],[-75,10.5],[-77.5,8.5],[-80,9],[-83.5,11],[-83.5,15],[-88,16],[-87,21],[-90.5,21],[-97.5,22],[-97.5,26],[-94,29.5],[-89,29],[-84,30],[-82.5,27],[-80,25.5],[-81,31],[-76,35],[-74,40],[-70,41.5],[-70,44],[-66,44.5],[-60,46],[-65,49],[-60,50.5],[-56,52],[-60,55],[-64,60],[-70,58.5],[-78,62],[-78,58],[-79,52],[-82,52.5],[-85,55],[-93,57.5],[-94.5,59],[-90,64],[-86,66],[-82,69],[-90,69],[-95,71.5],[-110,68],[-125,70],[-141,69.5],[-156,71.3],[-162,70]],
    groenland: [[-73,78],[-60,82],[-30,83.5],[-20,80],[-18,76],[-22,70],[-32,68],[-42,60],[-48,61],[-53,66],[-55,70],[-62,76]],
    ijsland: [[-24,65.5],[-22,66.4],[-15,66.3],[-14,64.8],[-19,63.4],[-22.5,64]],
    uk: [[-5.5,50],[1.5,51],[1.7,52.8],[-0.5,54.5],[-2,56],[-2,57.5],[-4,58.6],[-6,58],[-6,56],[-5,55],[-3,54.5],[-4.5,53.5],[-4.5,52],[-5.2,51.7],[-3,51.4]],
    ierland: [[-10,52],[-6,52],[-6,54.2],[-8,55.2],[-10,54]],
    japan: [[130,31],[132,34],[135,33.5],[140,35],[141,38],[142,40],[141.5,41.5],[140,40],[139.5,38],[136.5,37],[133,35.5],[130.5,33.5]],
    hokkaido: [[140,42],[141.5,45.5],[145,43.5],[143,42]],
    sumatra: [[95,5.5],[98,4],[104,-1],[106,-3],[105.5,-6],[101,-3],[97,2]],
    java: [[105.5,-6],[114.5,-7.5],[114,-8.5],[106,-7.5]],
    borneo: [[109,1.5],[111,2],[117,7],[119,5],[118,1],[116,-4],[110,-3]],
    guinea: [[131,-1],[138,-1.5],[147,-6],[150,-10.5],[143,-9],[138,-8],[134,-4]],
    filipijnen: [[120,18],[122,18],[124,13],[126,7],[122,7],[120,14]],
    australie: [[114,-22],[122,-18],[126,-14],[130,-12],[136,-12],[136,-15],[140,-17.5],[142,-11],[146,-19],[153,-26],[153,-32],[150,-37],[146,-39],[140,-38],[138,-35.5],[135,-34.5],[131,-31.5],[124,-33.5],[115,-34],[115,-30],[113,-26]],
    nzNoord: [[173,-35],[178,-37.5],[175,-41.5],[173,-39]],
    nzZuid: [[172.5,-40.5],[174,-41.5],[171,-44.5],[167,-46],[168,-44]],
    antarctica: [[-180,-72],[-120,-74],[-60,-68],[-20,-70],[20,-69],[70,-67],[110,-66],[150,-68],[180,-72],[180,-90],[-180,-90]]
  };
  var WATER = {
    zwarte: [[28,41.5],[28.5,44],[30,46],[33.5,46],[35,45],[38,47],[40,43.5],[41.5,41.5],[36,41.5],[32,41.8]],
    kaspisch: [[47,45],[50,46.5],[53,45],[51,41],[53.5,40],[54,37],[50,37],[49,38.5],[49,40.5],[47.5,43]]
  };

  function pad(n) {
    return (n < 10 ? '0' : '') + n;
  }

  function round1(n) {
    return (Math.round(n * 10) / 10).toString();
  }

  function decimalLabel(x) {
    return (Math.round(x * 10) / 10).toString().replace('.', TEXT.decimalSeparator).replace('-', '−');
  }

  function clockLabel(hours) {
    var minutes = Math.round(hours * 60);
    return pad(Math.floor(minutes / 60) % 24) + ':' + pad(minutes % 60);
  }

  function lastSunday(year, month) {
    var last = new Date(Date.UTC(year, month + 1, 0));
    return last.getUTCDate() - last.getUTCDay();
  }

  function createClock(data) {
    return function offsetHoursAt(utcMs) {
      var year = new Date(utcMs).getUTCFullYear();
      var start = Date.UTC(year, 2, lastSunday(year, 2), 1);
      var end = Date.UTC(year, 9, lastSunday(year, 9), 1);
      var summer = data.summerTime && utcMs >= start && utcMs < end;
      return data.utcOffsetHours + (summer ? 1 : 0);
    };
  }

  function localMoment(data, offsetHoursAt) {
    var tz = offsetHoursAt(data.nowMs);
    var wall = new Date(data.nowMs + tz * HOUR);
    var year = wall.getUTCFullYear();
    var dayOfYear = Math.floor((Date.UTC(year, wall.getUTCMonth(), wall.getUTCDate()) - Date.UTC(year, 0, 1)) / DAY) + 1;
    return {
      year: year,
      month: wall.getUTCMonth(),
      dayOfYear: dayOfYear,
      hours: wall.getUTCHours() + wall.getUTCMinutes() / 60,
      label: TEXT.dateLabel(TEXT.days[wall.getUTCDay()], wall.getUTCDate(), TEXT.months[wall.getUTCMonth()]),
      clock: pad(wall.getUTCHours()) + ':' + pad(wall.getUTCMinutes())
    };
  }

  function createSun(latitude, longitude) {
    return function sunPosition(dayOfYear, utcHours) {
      var g = 360 / 365.24 * (dayOfYear + 10) * D2R;
      var decl = Math.asin(Math.sin(-23.44 * D2R) * Math.cos(g + 1.914 * D2R * Math.sin(360 / 365.24 * (dayOfYear - 2) * D2R)));
      var b = 360 / 365 * (dayOfYear - 81) * D2R;
      var eot = 9.87 * Math.sin(2 * b) - 7.53 * Math.cos(b) - 1.5 * Math.sin(b);
      var hourAngle = (15 * (utcHours - 12) + longitude + eot / 4) * D2R;
      var phi = latitude * D2R;
      var alt = Math.asin(Math.sin(phi) * Math.sin(decl) + Math.cos(phi) * Math.cos(decl) * Math.cos(hourAngle));
      var az = Math.atan2(Math.sin(hourAngle), Math.cos(hourAngle) * Math.sin(phi) - Math.tan(decl) * Math.cos(phi)) + Math.PI;
      return { alt: alt / D2R, az: (az / D2R) % 360, decl: decl / D2R, eot: eot, utcH: utcHours };
    };
  }

  function createCamera(viewAzimuth, viewElevation) {
    var a = viewAzimuth * D2R;
    var e = viewElevation * D2R;
    var forward = [Math.sin(a), Math.cos(a)];
    var right = [Math.cos(a), -Math.sin(a)];
    var cosE = Math.cos(e);
    var sinE = Math.sin(e);
    return {
      forward: forward,
      right: right,
      cosE: cosE,
      sinE: sinE,
      project: function (v, scale) {
        var k = SKY_RADIUS * (scale || 1);
        var x = v[0] * right[0] + v[1] * right[1];
        var depth = v[0] * forward[0] + v[1] * forward[1];
        return [CX + k * x, CY - k * (v[2] * cosE + depth * sinE)];
      },
      faces: function (v) {
        return -(v[0] * forward[0] + v[1] * forward[1]) * cosE + v[2] * sinE > 0;
      }
    };
  }

  function horizontal(alt, az) {
    var a = alt * D2R;
    var z = az * D2R;
    return [Math.cos(a) * Math.sin(z), Math.cos(a) * Math.cos(z), Math.sin(a)];
  }

  function circlePath(x, y, r) {
    return 'M' + round1(x - r) + ' ' + round1(y) + 'a' + r + ' ' + r + ' 0 1 0 ' + 2 * r + ' 0a' + r + ' ' + r + ' 0 1 0 ' + -2 * r + ' 0z';
  }

  function linePath(a, b) {
    return 'M' + round1(a[0]) + ' ' + round1(a[1]) + 'L' + round1(b[0]) + ' ' + round1(b[1]);
  }

  function createLayers() {
    var layers = { back: [], mid: [], front: [], labels: [] };
    layers.add = function (list, d, fill, stroke, width, dash) {
      if (d) {
        list.push({ d: d, fill: fill || 'none', stroke: stroke || 'none', width: width || 0, dash: dash || 'none' });
      }
    };
    layers.label = function (x, y, anchor, size, weight, fill, halo, text) {
      layers.labels.push({ x: Math.round(x), y: Math.round(y), anchor: anchor, size: size, weight: weight, fill: fill, halo: halo, text: text });
    };
    return layers;
  }

  function splitByVisibility(points, camera) {
    var out = { fu: '', bu: '', fd: '', bd: '' };
    var previous = null;
    var previousClass = null;
    points.forEach(function (point) {
      var cls = (camera.faces(point.v) ? 'f' : 'b') + (point.up ? 'u' : 'd');
      var q = camera.project(point.v);
      var segment = round1(q[0]) + ' ' + round1(q[1]);
      if (cls !== previousClass) {
        out[cls] += previous ? 'M' + previous + 'L' + segment : 'M' + segment;
      } else {
        out[cls] += 'L' + segment;
      }
      previous = segment;
      previousClass = cls;
    });
    return out;
  }

  function around(fn, steps) {
    var points = [];
    for (var i = 0; i <= steps; i++) {
      points.push(fn(i / steps * 360));
    }
    return points;
  }

  function drawWire(layers, camera, vectors) {
    var parts = splitByVisibility(vectors.map(function (v) { return { v: v, up: v[2] >= -0.001 }; }), camera);
    layers.add(layers.back, parts.bu, 'none', '#aaa', 1, '1 4');
    layers.add(layers.front, parts.fu, 'none', '#aaa', 1, '1 4');
  }

  function drawSkyGrid(layers, camera, viewAzimuth) {
    layers.add(layers.back, circlePath(CX, CY, SKY_RADIUS), 'none', '#000', 2.5);
    drawWire(layers, camera, around(function (t) { return [0, Math.cos(t * D2R), Math.sin(t * D2R)]; }, 120).filter(function (v) { return v[2] >= 0; }));
    drawWire(layers, camera, around(function (t) { return [Math.cos(t * D2R), 0, Math.sin(t * D2R)]; }, 120).filter(function (v) { return v[2] >= 0; }));
    [30, 60].forEach(function (alt) {
      drawWire(layers, camera, around(function (t) { return horizontal(alt, t); }, 120));
    });
    var diagonal = viewAzimuth + 90;
    [diagonal, diagonal + 180].forEach(function (az) {
      var points = [];
      for (var i = 0; i <= 30; i++) {
        points.push(horizontal(i * 3, az));
      }
      drawWire(layers, camera, points);
    });
  }

  function drawHorizon(layers, camera) {
    var horizon = splitByVisibility(around(function (t) { return horizontal(0, t); }, 180).map(function (v) { return { v: v, up: true }; }), camera);
    layers.add(layers.back, horizon.bu, 'none', '#555', 2, 'none');
    layers.add(layers.front, horizon.fu, 'none', '#000', 3, 'none');
    for (var az = 0; az < 360; az += 5) {
      var big = az % 15 === 0;
      var v = horizontal(0, az);
      layers.add(camera.faces(v) ? layers.front : layers.back, linePath(camera.project(v, 1), camera.project(v, big ? 0.94 : 0.97)), 'none', '#000', big ? 1.6 : 1);
    }
    [[DIRECTIONS[0], 0], [DIRECTIONS[2], 90], [DIRECTIONS[4], 180], [DIRECTIONS[6], 270]].forEach(function (entry) {
      var q = camera.project(horizontal(0, entry[1]), 1.09);
      layers.label(q[0], q[1] + 5, 'middle', 15, 800, '#000', 3.5, entry[0]);
    });
    [[DIRECTIONS[1], 45], [DIRECTIONS[3], 135], [DIRECTIONS[5], 225], [DIRECTIONS[7], 315]].forEach(function (entry) {
      var q = camera.project(horizontal(0, entry[1]), 1.07);
      layers.label(q[0], q[1] + 4, 'middle', 11, 700, '#555', 3.5, entry[0]);
    });
    var zenith = camera.project([0, 0, 1]);
    layers.add(layers.front, 'M' + round1(zenith[0] - 5) + ' ' + round1(zenith[1]) + 'L' + round1(zenith[0] + 5) + ' ' + round1(zenith[1]) + 'M' + round1(zenith[0]) + ' ' + round1(zenith[1] - 5) + 'L' + round1(zenith[0]) + ' ' + round1(zenith[1] + 5), 'none', '#000', 1.5);
  }

  function arcPoints(sky, dayOfYear) {
    var tz = sky.offsetForDay(dayOfYear);
    var points = [];
    for (var i = 0; i <= 144; i++) {
      var position = sky.sun(dayOfYear, i / 6 - tz);
      points.push({ v: horizontal(position.alt, position.az), up: position.alt >= 0 });
    }
    return points;
  }

  function highestAltitude(sky, dayOfYear) {
    var tz = sky.offsetForDay(dayOfYear);
    var best = -90;
    for (var t = 6; t < 20; t += 0.05) {
      best = Math.max(best, sky.sun(dayOfYear, t - tz).alt);
    }
    return best;
  }

  function drawReferenceArcs(layers, camera, sky) {
    [[SUMMER_SOLSTICE, 2, '8 5'], [EQUINOX, 1.6, 'none'], [WINTER_SOLSTICE, 2, '2 5']].forEach(function (ref) {
      var parts = splitByVisibility(arcPoints(sky, ref[0]), camera);
      layers.add(layers.back, parts.bu, 'none', '#555', ref[1], ref[2] === 'none' ? '4 4' : ref[2]);
      layers.add(layers.front, parts.fu, 'none', '#555', ref[1], ref[2]);
    });
  }

  function drawTodayArc(layers, camera, sky, moment) {
    var parts = splitByVisibility(arcPoints(sky, moment.dayOfYear), camera);
    layers.add(layers.back, parts.bd, 'none', '#aaa', 1.5, '2 5');
    layers.add(layers.front, parts.fd, 'none', '#555', 1.5, '2 5');
    layers.add(layers.back, parts.bu, 'none', '#000', 3, '7 4');
    layers.add(layers.front, parts.fu, 'none', '#000', 5, 'none');
    drawHourMarks(layers, camera, sky, moment);
  }

  function arcCentre(camera, sky, dayOfYear, tz) {
    var points = [];
    for (var t = 0; t < 24; t += 0.25) {
      var position = sky.sun(dayOfYear, t - tz);
      if (position.alt >= 0) {
        points.push(camera.project(horizontal(position.alt, position.az)));
      }
    }
    if (points.length === 0) {
      return [CX, CY];
    }
    return [
      points.reduce(function (a, q) { return a + q[0]; }, 0) / points.length,
      points.reduce(function (a, q) { return a + q[1]; }, 0) / points.length
    ];
  }

  function drawHourMarks(layers, camera, sky, moment) {
    var tz = sky.offsetForDay(moment.dayOfYear);
    var dayLength = sky.daylight(moment.dayOfYear);
    var step = dayLength !== null && dayLength.length > 14 ? 2 : 1;
    var centre = arcCentre(camera, sky, moment.dayOfYear, tz);
    for (var hour = 0; hour < 24; hour++) {
      var position = sky.sun(moment.dayOfYear, hour - tz);
      var v = horizontal(position.alt, position.az);
      var q = camera.project(v);
      var front = camera.faces(v);
      var list = front ? layers.front : layers.back;
      if (position.alt < 0) {
        layers.add(list, circlePath(q[0], q[1], 2.6), '#fff', '#555', 1.4);
        continue;
      }
      layers.add(list, circlePath(q[0], q[1], 4.2), front ? '#000' : '#fff', front ? '#fff' : '#000', front ? 1.5 : 1.8);
      if (hour % step === 0) {
        var dx = q[0] - centre[0];
        var dy = q[1] - centre[1];
        var length = Math.hypot(dx, dy) || 1;
        layers.label(q[0] + dx / length * 15, q[1] + dy / length * 15 + 4, 'middle', 12, 800, front ? '#000' : '#555', 3, hour + TEXT.hourSuffix);
      }
    }
  }

  function vec(lat, lon) {
    return [Math.cos(lat * D2R) * Math.cos(lon * D2R), Math.cos(lat * D2R) * Math.sin(lon * D2R), Math.sin(lat * D2R)];
  }

  function dot(a, b) {
    return a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
  }

  function cross(a, b) {
    return [a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0]];
  }

  function combine(a1, a, b1, b, c1, c) {
    return [0, 1, 2].map(function (k) { return a1 * a[k] + b1 * b[k] + c1 * c[k]; });
  }

  function createGlobe(data, camera) {
    var lam = data.longitude * D2R;
    var phi = data.latitude * D2R;
    var east = [-Math.sin(lam), Math.cos(lam), 0];
    var north = [-Math.sin(phi) * Math.cos(lam), -Math.sin(phi) * Math.sin(lam), Math.cos(phi)];
    var up = [Math.cos(phi) * Math.cos(lam), Math.cos(phi) * Math.sin(lam), Math.sin(phi)];
    var toViewer = combine(camera.sinE, up, -camera.cosE * camera.forward[0], east, -camera.cosE * camera.forward[1], north);
    var axisX = combine(camera.right[0], east, camera.right[1], north, 0, up);
    var axisY = cross(toViewer, axisX);
    return {
      toViewer: toViewer,
      axisX: axisX,
      axisY: axisY,
      project: function (p) {
        return [CX + EARTH_RADIUS * dot(p, axisX), CY - EARTH_RADIUS * dot(p, axisY)];
      }
    };
  }

  function densify(points) {
    var out = [];
    for (var i = 0; i < points.length; i++) {
      var a = points[i];
      var b = points[(i + 1) % points.length];
      var n = Math.max(1, Math.ceil(Math.max(Math.abs(b[0] - a[0]), Math.abs(b[1] - a[1])) / 2));
      for (var k = 0; k < n; k++) {
        out.push([a[0] + (b[0] - a[0]) * k / n, a[1] + (b[1] - a[1]) * k / n]);
      }
    }
    return out;
  }

  function shapePath(globe, points) {
    var anyVisible = false;
    var projected = densify(points).map(function (lonLat) {
      var p = vec(lonLat[1], lonLat[0]);
      var x = dot(p, globe.axisX);
      var y = dot(p, globe.axisY);
      if (dot(p, globe.toViewer) > 0) {
        anyVisible = true;
      } else {
        var length = Math.hypot(x, y) || 1;
        x /= length;
        y /= length;
      }
      return [CX + EARTH_RADIUS * x, CY - EARTH_RADIUS * y];
    });
    return anyVisible ? 'M' + projected.map(function (q) { return round1(q[0]) + ' ' + round1(q[1]); }).join('L') + 'z' : null;
  }

  function drawGraticule(layers, globe, points) {
    var d = '';
    var pen = false;
    points.forEach(function (latLon) {
      var p = vec(latLon[0], latLon[1]);
      if (dot(p, globe.toViewer) > 0.02) {
        var q = globe.project(p);
        d += (pen ? 'L' : 'M') + round1(q[0]) + ' ' + round1(q[1]);
        pen = true;
      } else {
        pen = false;
      }
    });
    layers.add(layers.mid, d, 'none', '#000', 0.6, '1 3');
  }

  function drawEarthSurface(layers, globe) {
    layers.add(layers.mid, circlePath(CX, CY, EARTH_RADIUS), 'url(#ocean)', 'none', 0);
    Object.keys(LAND).forEach(function (key) { layers.add(layers.mid, shapePath(globe, LAND[key]), '#555', 'none', 0); });
    Object.keys(WATER).forEach(function (key) { layers.add(layers.mid, shapePath(globe, WATER[key]), '#fff', '#555', 1); });
    for (var lon = -180; lon < 180; lon += 30) {
      drawGraticule(layers, globe, Array.from({ length: 61 }, function (_, i) { return [-90 + i * 3, lon]; }));
    }
    for (var lat = -60; lat <= 60; lat += 30) {
      drawGraticule(layers, globe, Array.from({ length: 121 }, function (_, i) { return [lat, -180 + i * 3]; }));
    }
  }

  function drawNightSide(layers, globe, sunNow) {
    var sunVector = vec(sunNow.decl, -15 * (sunNow.utcH - 12) - sunNow.eot / 4);
    var facing = dot(globe.toViewer, sunVector);
    var u = cross(sunVector, [0, 0, 1]);
    var uLength = Math.hypot(u[0], u[1], u[2]);
    u = u.map(function (c) { return c / uLength; });
    var v = cross(sunVector, u);
    var steps = 360;
    var terminator = Array.from({ length: steps }, function (_, i) {
      var t = i / steps * 2 * Math.PI;
      return [0, 1, 2].map(function (k) { return Math.cos(t) * u[k] + Math.sin(t) * v[k]; });
    });
    var visible = terminator.map(function (p) { return dot(p, globe.toViewer) > 0; });
    var start = visible.findIndex(function (x, i) { return x && !visible[(i + steps - 1) % steps]; });
    if (start < 0) {
      if (facing < 0) {
        layers.add(layers.mid, circlePath(CX, CY, EARTH_RADIUS), 'url(#night)', 'none', 0);
      }
      return;
    }
    var run = [];
    for (var i = 0; visible[(start + i) % steps] && i < steps; i++) {
      run.push(terminator[(start + i) % steps]);
    }
    var points = run.map(globe.project);
    var limb = function (th) { return [CX + EARTH_RADIUS * Math.cos(th), CY - EARTH_RADIUS * Math.sin(th)]; };
    var limb3 = function (th) { return [0, 1, 2].map(function (k) { return Math.cos(th) * globe.axisX[k] + Math.sin(th) * globe.axisY[k]; }); };
    var first = points[0];
    var last = points[points.length - 1];
    var a1 = Math.atan2(-(first[1] - CY), first[0] - CX);
    var a2 = Math.atan2(-(last[1] - CY), last[0] - CX);
    var delta = a1 - a2;
    while (delta <= -Math.PI) {
      delta += 2 * Math.PI;
    }
    while (delta > Math.PI) {
      delta -= 2 * Math.PI;
    }
    var options = [delta, delta > 0 ? delta - 2 * Math.PI : delta + 2 * Math.PI];
    var side = options.filter(function (d) { return dot(limb3(a2 + d / 2), sunVector) < 0; })[0];
    if (side === undefined) {
      side = options[0];
    }
    var limbPoints = [];
    for (var j = 1; j < 80; j++) {
      limbPoints.push(limb(a2 + side * j / 80));
    }
    var toPath = function (list) { return list.map(function (q) { return round1(q[0]) + ' ' + round1(q[1]); }).join('L'); };
    layers.add(layers.mid, 'M' + toPath(points.concat(limbPoints)) + 'z', 'url(#night)', 'none', 0);
    layers.add(layers.mid, 'M' + toPath(points), 'none', '#000', 1.8);
  }

  function drawPlace(layers, globe, data) {
    var q = globe.project(vec(data.latitude, data.longitude));
    layers.add(layers.mid, circlePath(q[0], q[1], 6), '#fff', '#000', 2);
    layers.add(layers.mid, circlePath(q[0], q[1], 3), '#000');
    layers.label(q[0] + 10, q[1] - 6, 'start', 12, 800, '#000', 3.5, data.place);
  }

  function drawEarth(layers, data, camera, sunNow) {
    var globe = createGlobe(data, camera);
    drawEarthSurface(layers, globe);
    drawNightSide(layers, globe, sunNow);
    layers.add(layers.mid, circlePath(CX, CY, EARTH_RADIUS), 'none', '#000', 2.5);
    drawPlace(layers, globe, data);
  }

  function drawSun(layers, camera, sunNow, clock) {
    var v = horizontal(sunNow.alt, sunNow.az);
    var q = camera.project(v);
    var up = sunNow.alt >= 0;
    var radius = up ? 13 : 11;
    layers.add(camera.faces(v) ? layers.front : layers.back, circlePath(q[0], q[1], radius), up ? 'url(#sunball)' : '#fff', '#000', 2.5, up ? 'none' : '3 3');
    if (up) {
      for (var k = 0; k < 12; k++) {
        var a = k * Math.PI / 6;
        layers.add(layers.front, linePath(
          [q[0] + Math.cos(a) * (radius + 4), q[1] + Math.sin(a) * (radius + 4)],
          [q[0] + Math.cos(a) * (radius + 10), q[1] + Math.sin(a) * (radius + 10)]
        ), 'none', '#000', 2.2);
      }
    }
    var right = q[0] > CX;
    layers.label(q[0] + (right ? -(radius + 16) : radius + 16), q[1] + 5, right ? 'end' : 'start', 14, 800, up ? '#000' : '#555', 4, clock);
  }

  function drawLegend(layers, sky) {
    var items = [
      [TEXT.today, 5, 'none', '#000'],
      [TEXT.summerSolstice + ' · ' + Math.round(highestAltitude(sky, SUMMER_SOLSTICE)) + '°', 2, '8 5', '#555'],
      [TEXT.equinox + ' · ' + Math.round(highestAltitude(sky, EQUINOX)) + '°', 1.6, 'none', '#555'],
      [TEXT.winterSolstice + ' · ' + Math.round(highestAltitude(sky, WINTER_SOLSTICE)) + '°', 2, '2 5', '#555']
    ];
    items.forEach(function (item, i) {
      var y = 56 + i * 17;
      layers.add(layers.front, 'M8 ' + y + 'L38 ' + y, 'none', item[3], item[1], item[2]);
      layers.label(44, y + 4, 'start', 12, 800, '#000', 3, item[0]);
    });
  }

  function gradient(id, cx, cy, r, stops) {
    return s('radialGradient', { id: id, cx: cx, cy: cy, r: r }, stops.map(function (stop) {
      return s('stop', { offset: stop[0], 'stop-color': stop[1] });
    }));
  }

  function definitions() {
    return s('defs', {}, [
      gradient('ocean', 0.38, 0.34, 0.75, [[0, '#fff'], [0.55, '#fff'], [1, '#aaa']]),
      gradient('sunball', 0.36, 0.32, 0.8, [[0, '#fff'], [0.5, '#fff'], [1, '#aaa']]),
      s('pattern', { id: 'night', width: 5, height: 5, patternUnits: 'userSpaceOnUse', patternTransform: 'rotate(45)' }, [
        s('rect', { width: 1.6, height: 5, fill: '#000' })
      ])
    ]);
  }

  function sceneSvg(layers) {
    var shapes = layers.back.concat(layers.mid, layers.front).map(function (p) {
      return s('path', { d: p.d, fill: p.fill, stroke: p.stroke, 'stroke-width': p.width, 'stroke-dasharray': p.dash, 'stroke-linejoin': 'round', 'stroke-linecap': 'round' });
    });
    var labels = layers.labels.map(function (t) {
      return s('text', { x: t.x, y: t.y, 'text-anchor': t.anchor, 'font-family': 'Inter', 'font-size': t.size, 'font-weight': t.weight, fill: t.fill, stroke: '#fff', 'stroke-width': t.halo, 'paint-order': 'stroke', text: t.text });
    });
    return s('svg', { class: 'scene', width: 796, height: 476, viewBox: '0 0 796 476', 'aria-hidden': 'true' }, [definitions()].concat(shapes, labels));
  }

  function compassSvg(azimuth) {
    var paths = [];
    for (var k = 0; k < 8; k++) {
      var a = k * Math.PI / 4;
      var inner = k % 2 ? 30 : 27;
      paths.push({ d: linePath([42 + Math.sin(a) * inner, 42 - Math.cos(a) * inner], [42 + Math.sin(a) * 34, 42 - Math.cos(a) * 34]), fill: 'none', width: k % 2 ? 1 : 2 });
    }
    var ar = azimuth * D2R;
    var at = function (r, o) { return [42 + Math.sin(ar) * r + Math.cos(ar) * o, 42 - Math.cos(ar) * r + Math.sin(ar) * o]; };
    var tip = at(24, 0);
    var b1 = at(10, -8);
    var b2 = at(10, 8);
    paths.push({ d: linePath(at(-18, 0), tip), fill: 'none', width: 3 });
    paths.push({ d: 'M' + round1(tip[0]) + ' ' + round1(tip[1]) + 'L' + round1(b1[0]) + ' ' + round1(b1[1]) + 'L' + round1(b2[0]) + ' ' + round1(b2[1]) + 'z', fill: '#000', width: 1 });
    return s('svg', { width: 70, height: 70, viewBox: '0 0 84 84', 'aria-hidden': 'true' }, [
      s('circle', { cx: 42, cy: 42, r: 36, fill: '#fff', stroke: '#000', 'stroke-width': 2.5 })
    ].concat(paths.map(function (p) {
      return s('path', { d: p.d, fill: p.fill, stroke: '#000', 'stroke-width': p.width, 'stroke-linejoin': 'round', 'stroke-linecap': 'round' });
    }), [
      s('text', { x: 42, y: 15, 'text-anchor': 'middle', 'font-family': 'Inter', 'font-size': 11, 'font-weight': 800, fill: '#000', text: 'N' })
    ]));
  }

  function nowBlock(sunNow) {
    return h('div', { class: 'now' }, [
      h('div', {}, [
        h('div', { class: 'caption', text: TEXT.altitudeNow }),
        h('div', { class: 'altitude', text: decimalLabel(sunNow.alt) + '°' }),
        h('div', { class: 'altitude-note', text: sunNow.alt >= 0 ? TEXT.aboveHorizon : TEXT.belowHorizon })
      ]),
      h('div', { class: 'compass' }, [
        compassSvg(sunNow.az),
        h('div', { class: 'compass-label', text: DIRECTIONS[Math.round(sunNow.az / 45) % 8] + ' ' + Math.round(sunNow.az) + '°' })
      ])
    ]);
  }

  function timesBlock(daylight) {
    var rise = daylight ? clockLabel(daylight.rise) : '--:--';
    var set = daylight ? clockLabel(daylight.set) : '--:--';
    var length = daylight ? Math.floor(daylight.minutes / 60) + ':' + pad(daylight.minutes % 60) : '--:--';
    return h('div', { class: 'times' }, [
      h('span', { text: TEXT.rise }), h('span', { class: 'value', text: rise }),
      h('span', { text: TEXT.set }), h('span', { class: 'value', text: set }),
      h('span', { class: 'muted', text: TEXT.dayLength }), h('span', { class: 'value muted', text: length })
    ]);
  }

  function barRow(label, value, fill, today) {
    var width = Math.max(0, Math.min(100, value / 65 * 100));
    return h('div', { class: today ? 'bar-row today' : 'bar-row' }, [
      h('span', { class: 'bar-label', text: label }),
      h('div', { class: 'bar-track' }, [h('div', { class: 'bar-fill', style: 'width:' + width + '%;background:' + fill })]),
      h('span', { class: 'bar-value', text: Math.round(value) + '°' })
    ]);
  }

  function highestBlock(sky, moment) {
    return h('div', { class: 'highest' }, [
      h('div', { class: 'caption', text: TEXT.highest }),
      h('div', { class: 'bars' }, [
        barRow(TEXT.summerSolstice, highestAltitude(sky, SUMMER_SOLSTICE), '#000', false),
        barRow(TEXT.equinox, highestAltitude(sky, EQUINOX), '#555', false),
        barRow(TEXT.winterSolstice, highestAltitude(sky, WINTER_SOLSTICE), '#aaa', false),
        barRow(TEXT.today, highestAltitude(sky, moment.dayOfYear), '#000', true)
      ])
    ]);
  }

  function createSky(data, offsetHoursAt, year) {
    var sun = createSun(data.latitude, data.longitude);
    var sky = {
      sun: sun,
      offsetForDay: function (dayOfYear) {
        return offsetHoursAt(Date.UTC(year, 0, dayOfYear, 12));
      }
    };
    sky.daylight = function (dayOfYear) {
      var tz = sky.offsetForDay(dayOfYear);
      var horizonAlt = -0.833;
      var rise = null;
      var set = null;
      var previous = sun(dayOfYear, -tz).alt;
      for (var t = 0.02; t <= 24; t += 0.02) {
        var alt = sun(dayOfYear, t - tz).alt;
        if (previous < horizonAlt && alt >= horizonAlt && rise === null) {
          rise = t;
        }
        if (previous >= horizonAlt && alt < horizonAlt && rise !== null && set === null) {
          set = t;
        }
        previous = alt;
      }
      if (rise === null || set === null) {
        return null;
      }
      var minutes = Math.round((set - rise) * 60);
      return { rise: rise, set: set, minutes: minutes, length: minutes / 60 };
    };
    return sky;
  }

  function seasonBadge(sunNow, month) {
    if (sunNow.alt < -0.833) {
      return TEXT.night;
    }
    return TEXT.seasons[month];
  }

  function render(data) {
    useLanguage(data.locale);
    var offsetHoursAt = createClock(data);
    var moment = localMoment(data, offsetHoursAt);
    var sky = createSky(data, offsetHoursAt, moment.year);
    var camera = createCamera(data.viewAzimuth, data.viewElevation);
    var tz = sky.offsetForDay(moment.dayOfYear);
    var sunNow = sky.sun(moment.dayOfYear, moment.hours - tz);
    var layers = createLayers();

    drawSkyGrid(layers, camera, data.viewAzimuth);
    drawHorizon(layers, camera);
    drawReferenceArcs(layers, camera, sky);
    drawTodayArc(layers, camera, sky, moment);
    drawEarth(layers, data, camera, sunNow);
    drawSun(layers, camera, sunNow, moment.clock);
    drawLegend(layers, sky);

    window.renderHeader(window.dom.byId('header'), {
      icon: 'sun',
      heading: TEXT.heading,
      sub: TEXT.from(data.place),
      meta: moment.label + ' · ' + moment.clock,
      badge: seasonBadge(sunNow, moment.month)
    });
    var content = window.dom.byId('content');
    window.dom.clear(content);
    content.appendChild(sceneSvg(layers));
    content.appendChild(h('div', { class: 'panel' }, [
      nowBlock(sunNow),
      timesBlock(sky.daylight(moment.dayOfYear)),
      highestBlock(sky, moment)
    ]));
  }

  if (window.data && typeof window.data.nowMs === 'number') {
    render(window.data);
  }
})();
