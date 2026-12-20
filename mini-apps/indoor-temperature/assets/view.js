(function () {
  var SVG = 'http://www.w3.org/2000/svg';
  var THERMOMETER = 'M10 13.5V5a2 2 0 0 1 4 0v8.5a4 4 0 1 1-4 0zM12 16.5v-7';
  var DROP = 'M6 0C6 0 0 6.5 0 9.5A6 4.5 0 0 0 12 9.5C12 6.5 6 0 6 0z';
  var TEXTS = {
    en: {
      decimalSeparator: '.',
      title: 'Indoor temperature',
      perHour: 'per hour',
      humidity: '% RH',
      target: 'target ',
      last24Hours: 'last 24 hours',
      hours: ['18:00', '00:00', '06:00', '12:00', 'now'],
      targetTemperature: 'target temperature',
      now: 'now',
      outside: 'Outside',
      averageInside: 'Avg. inside',
      noRooms: 'No rooms configured'
    },
    nl: {
      decimalSeparator: ',',
      title: 'Binnentemperatuur',
      perHour: 'per uur',
      humidity: '% RV',
      target: 'doel ',
      last24Hours: 'laatste 24 uur',
      hours: ['18u', '00u', '06u', '12u', 'nu'],
      targetTemperature: 'doeltemperatuur',
      now: 'nu',
      outside: 'Buiten',
      averageInside: 'Gem. binnen',
      noRooms: 'Geen kamers ingesteld'
    }
  };
  var TEXT = window.settings && window.settings.locale === 'nl' ? TEXTS.nl : TEXTS.en;

  function el(tag, className, text) {
    var node = document.createElement(tag);
    if (className) {
      node.className = className;
    }
    if (text !== undefined && text !== null) {
      node.textContent = text;
    }
    return node;
  }

  function svg(tag, attributes) {
    var node = document.createElementNS(SVG, tag);
    Object.keys(attributes).forEach(function (name) {
      node.setAttribute(name, String(attributes[name]));
    });
    return node;
  }

  function decimal(value) {
    return value.toFixed(1).replace('.', TEXT.decimalSeparator);
  }

  function degrees(value) {
    return value === null || value === undefined ? '--' : decimal(value) + '°';
  }

  function clamp(value) {
    return Math.max(0, Math.min(100, value));
  }

  function icon(path, fill) {
    var node = svg('svg', { width: 26, height: 26, viewBox: '0 0 24 24', fill: fill, stroke: '#000', 'stroke-width': 2.2, 'stroke-linecap': 'round', 'stroke-linejoin': 'round', 'aria-hidden': 'true' });
    node.appendChild(svg('path', { d: path }));
    return node;
  }

  function header(data) {
    var bar = el('div', 'header');
    var title = el('div', 'header-title');
    title.appendChild(icon(THERMOMETER, 'none'));
    title.appendChild(el('h1', null, TEXT.title));
    var meta = el('div', 'header-meta');
    meta.appendChild(el('span', 'meta', data.updatedLabel || ''));
    if (data.badge) {
      meta.appendChild(el('span', 'badge', data.badge));
    }
    bar.appendChild(title);
    bar.appendChild(meta);
    return bar;
  }

  function pill(room) {
    var node = el('span', 'pill ' + room.mode, room.state);
    if (!room.state) {
      node.style.display = 'none';
    }
    return node;
  }

  function reading(room) {
    var node = el('div', room.offline ? 'reading dim' : 'reading');
    var parts = room.offline ? ['--', '-'] : room.temperature.toFixed(1).split('.');
    node.appendChild(el('span', 'whole', parts[0]));
    node.appendChild(el('span', 'fraction', TEXT.decimalSeparator + parts[1] + '°'));
    var trend = el('div', 'trend');
    trend.appendChild(el('div', 'trend-value', room.trend));
    trend.appendChild(el('div', 'trend-unit', TEXT.perHour));
    node.appendChild(trend);
    return node;
  }

  function facts(room) {
    var row = el('div', 'facts');
    var humidity = el('span', 'humidity');
    var drop = svg('svg', { width: 13, height: 16, viewBox: '0 0 12 14', 'aria-hidden': 'true' });
    drop.appendChild(svg('path', { d: DROP, fill: '#000' }));
    humidity.appendChild(drop);
    var value = room.humidity === null || room.offline ? '-- ' + TEXT.humidity : Math.round(room.humidity) + TEXT.humidity;
    humidity.appendChild(document.createTextNode(value));
    row.appendChild(humidity);
    if (room.target !== null) {
      row.appendChild(el('span', 'target-text', TEXT.target + degrees(room.target)));
    }
    return row;
  }

  function gauge(room, scale) {
    var span = scale.hi - scale.lo;
    var percent = function (value) { return clamp((value - scale.lo) / span * 100); };
    var node = el('div', 'gauge');
    node.appendChild(el('div', 'gauge-track'));
    var fill = el('div', 'gauge-fill');
    fill.style.width = room.offline ? '0' : percent(room.temperature) + '%';
    node.appendChild(fill);
    if (room.target !== null) {
      var marker = el('div', 'gauge-target');
      marker.style.left = 'calc(' + percent(room.target) + '% - 3px)';
      node.appendChild(marker);
    }
    return node;
  }

  function scaleLabels(scale) {
    var row = el('div', 'scale');
    row.appendChild(el('span', null, scale.lo + '°'));
    row.appendChild(el('span', null, (scale.lo + scale.hi) / 2 + '°'));
    row.appendChild(el('span', null, scale.hi + '°'));
    return row;
  }

  function sparkline(room, spark) {
    var y = function (value) { return 8 + (spark.hi - value) / (spark.hi - spark.lo) * 134; };
    var x = function (index) { return index * 230 / 24 + 2; };
    var chart = svg('svg', { width: 236, height: 150, viewBox: '0 0 236 150', 'aria-hidden': 'true' });
    chart.setAttribute('class', 'sparkline');
    if (room.target !== null) {
      var ty = y(room.target).toFixed(1);
      chart.appendChild(svg('line', { x1: 0, y1: ty, x2: 236, y2: ty, stroke: '#000', 'stroke-width': 1.5, 'stroke-dasharray': '5 4' }));
    }
    chart.appendChild(svg('line', { x1: 0, y1: 148, x2: 236, y2: 148, stroke: '#000', 'stroke-width': 1.5 }));
    [59, 118, 177].forEach(function (tick) {
      chart.appendChild(svg('line', { x1: tick, y1: 142, x2: tick, y2: 148, stroke: '#000', 'stroke-width': 1.5 }));
    });
    if (room.history.length > 0) {
      var points = room.history.map(function (value, index) { return x(index).toFixed(1) + ',' + y(value).toFixed(1); });
      chart.appendChild(svg('polyline', { points: points.join(' '), fill: 'none', stroke: '#000', 'stroke-width': 3, 'stroke-linejoin': 'round' }));
      var last = room.history.length - 1;
      chart.appendChild(svg('circle', { cx: x(last).toFixed(1), cy: y(room.history[last]).toFixed(1), r: 5, fill: room.offline ? '#fff' : '#000', stroke: '#000', 'stroke-width': 2 }));
    }
    return chart;
  }

  function historyRow(room) {
    var row = el('div', 'history-row');
    row.appendChild(el('span', null, TEXT.last24Hours));
    var range = room.history.length > 0
      ? 'min ' + degrees(Math.min.apply(null, room.history)) + ' · max ' + degrees(Math.max.apply(null, room.history))
      : '';
    row.appendChild(el('span', 'range', range));
    return row;
  }

  function hourLabels() {
    var row = el('div', 'scale');
    TEXT.hours.forEach(function (label) { row.appendChild(el('span', null, label)); });
    return row;
  }

  function room(item, index, count, data) {
    var column = el('div', index < count - 1 ? 'room divided' : 'room');
    var head = el('div', 'room-head');
    head.appendChild(el('h2', null, item.label));
    head.appendChild(pill(item));
    column.appendChild(head);
    column.appendChild(reading(item));
    column.appendChild(facts(item));
    column.appendChild(gauge(item, data.scale));
    column.appendChild(scaleLabels(data.scale));
    column.appendChild(historyRow(item));
    column.appendChild(sparkline(item, data.spark));
    column.appendChild(hourLabels());
    return column;
  }

  function stat(label, value) {
    var node = el('span', 'stat');
    node.appendChild(el('span', 'stat-label', label));
    node.appendChild(el('span', 'stat-value', value));
    return node;
  }

  function legend() {
    var node = el('span', 'legend');
    var target = el('span', 'legend-item');
    target.appendChild(el('span', 'legend-dash'));
    target.appendChild(document.createTextNode(TEXT.targetTemperature));
    var now = el('span', 'legend-item');
    now.appendChild(el('span', 'legend-bar'));
    now.appendChild(document.createTextNode(TEXT.now));
    node.appendChild(target);
    node.appendChild(now);
    return node;
  }

  function footer(data) {
    var bar = el('div', 'footer');
    bar.appendChild(stat(TEXT.outside, degrees(data.outside)));
    bar.appendChild(stat(TEXT.averageInside, degrees(data.average)));
    bar.appendChild(legend());
    return bar;
  }

  function render(data, root) {
    root.appendChild(header(data));
    if (!data.rooms || data.rooms.length === 0) {
      root.appendChild(el('div', 'empty', TEXT.noRooms));
      return;
    }
    var grid = el('div', 'rooms');
    grid.style.gridTemplateColumns = 'repeat(' + data.rooms.length + ', minmax(0, 1fr))';
    data.rooms.forEach(function (item, index) {
      grid.appendChild(room(item, index, data.rooms.length, data));
    });
    root.appendChild(grid);
    root.appendChild(footer(data));
  }

  render(window.data || {}, document.getElementById('root'));
})();
