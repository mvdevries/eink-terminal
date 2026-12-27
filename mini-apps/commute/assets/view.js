(function () {
  var SVG = 'http://www.w3.org/2000/svg';
  var CAR = 'M4 15v-3l2.5-6h11l2.5 6v3zM4 12h16M6.5 18.5a1.5 1.5 0 1 0 3 0 1.5 1.5 0 1 0-3 0M14.5 18.5a1.5 1.5 0 1 0 3 0 1.5 1.5 0 1 0-3 0';
  var ARROW_SHAFT = 'M1 7 H14';
  var ARROW_HEAD = 'M12 1 L21 7 L12 13 Z';
  var MAP_TOP = 110;
  var MAIN_Y = 40;
  var ALTERNATIVE_Y = [116, 192];
  var START_X = 40;
  var END_X = 750;
  var BLOCK_HEIGHT = 26;
  var BRANCH_RUN = 40;
  var JAM_THRESHOLD_MINUTES = 5;

  var TEXTS = {
    en: {
      title: 'Travel time',
      depart: 'Depart',
      arrive: 'Arrive',
      arrival: function (time) { return 'arrive ' + time; },
      messages: 'Messages on your routes',
      noMessages: 'No traffic jams or road works on your routes',
      back: 'Back home',
      messageCount: function (count) { return count + (count === 1 ? ' message' : ' messages'); },
      noData: 'no data',
      notSetUp: 'Enter your addresses and TomTom key',
      unavailable: 'Travel time not available'
    },
    nl: {
      title: 'Reistijd',
      depart: 'Vertrek',
      arrive: 'Aankomst',
      arrival: function (time) { return 'aankomst ' + time; },
      messages: 'Meldingen op je routes',
      noMessages: 'Geen files of werkzaamheden op je routes',
      back: 'Terug naar huis',
      messageCount: function (count) { return count + (count === 1 ? ' melding' : ' meldingen'); },
      noData: 'geen gegevens',
      notSetUp: 'Vul je adressen en TomTom-sleutel in',
      unavailable: 'Reistijd niet beschikbaar'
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

  function arrow() {
    var node = svg('svg', { width: 22, height: 14, viewBox: '0 0 22 14', 'aria-hidden': 'true' });
    node.appendChild(svg('path', { d: ARROW_SHAFT, stroke: '#000', 'stroke-width': 3, 'stroke-linecap': 'square' }));
    node.appendChild(svg('path', { d: ARROW_HEAD, fill: '#000' }));
    return node;
  }

  function headerTitle(heading) {
    var title = el('div', 'header-title');
    var icon = svg('svg', { width: 26, height: 26, viewBox: '0 0 24 24', fill: 'none', stroke: '#000', 'stroke-width': 2.2, 'stroke-linecap': 'round', 'stroke-linejoin': 'round', 'aria-hidden': 'true' });
    icon.appendChild(svg('path', { d: CAR }));
    title.appendChild(icon);
    title.appendChild(el('h1', null, heading));
    return title;
  }

  function headerWithoutData() {
    var bar = el('div', 'header');
    bar.appendChild(headerTitle(TEXT.title));
    bar.appendChild(el('span', 'badge', TEXT.noData));
    return bar;
  }

  function header(data) {
    var bar = el('div', 'header');
    var title = headerTitle(TEXT.title);
    var sub = el('span', 'header-sub');
    sub.appendChild(el('span', null, data.originLabel));
    sub.appendChild(arrow());
    sub.appendChild(el('span', null, data.destinationLabel));
    title.appendChild(sub);
    var meta = el('div', 'header-meta');
    meta.appendChild(el('span', 'meta', data.updatedLabel));
    if (data.badge) {
      meta.appendChild(el('span', 'badge', data.badge));
    }
    bar.appendChild(title);
    bar.appendChild(meta);
    return bar;
  }

  function timeBlock(label, value) {
    var block = el('div');
    block.appendChild(el('div', 'times-label', label));
    block.appendChild(el('div', 'times-value', value));
    return block;
  }

  function summary(data) {
    var row = el('div', 'summary');
    var total = el('div', 'total');
    total.appendChild(el('span', 'total-value', String(data.total)));
    total.appendChild(el('span', 'total-unit', 'min'));
    var text = el('div', 'summary-text');
    text.appendChild(el('span', data.delay >= JAM_THRESHOLD_MINUTES ? 'delay heavy' : 'delay', data.delayLabel));
    text.appendChild(el('span', 'via', data.via));
    var times = el('div', 'times');
    times.appendChild(timeBlock(TEXT.depart, data.depart));
    times.appendChild(timeBlock(TEXT.arrive, data.arrive));
    row.appendChild(total);
    row.appendChild(text);
    row.appendChild(times);
    return row;
  }

  function stop(x, y, radius, fill) {
    return svg('circle', { cx: x, cy: y, r: radius, fill: fill, stroke: '#000', 'stroke-width': 3 });
  }

  function label(x, y, text) {
    var node = svg('text', { x: x, y: y, 'text-anchor': 'middle', 'font-size': 14, 'font-weight': 800, 'font-family': 'Inter, Helvetica, Arial, sans-serif' });
    node.textContent = text;
    return node;
  }

  function xAt(fraction) {
    return Math.round(START_X + Math.max(0, Math.min(1, fraction)) * (END_X - START_X));
  }

  function branchX(alternative, index) {
    var fallback = START_X + 80 + index * 40;
    var x = typeof alternative.branchFraction === 'number' ? xAt(alternative.branchFraction) : fallback;
    return Math.max(START_X + 12, Math.min(END_X - 160, x));
  }

  function branch(x, y) {
    var path = 'M' + x + ' ' + MAIN_Y + ' C' + x + ' ' + (y - 17) + ' ' + (x + 8) + ' ' + y + ' ' + (x + BRANCH_RUN) + ' ' + y + ' L' + END_X + ' ' + y;
    return svg('path', { d: path, fill: 'none', stroke: '#000', 'stroke-width': 4 });
  }

  function text(x, y, value, size, weight, anchor) {
    var node = svg('text', { x: x, y: y, 'text-anchor': anchor || 'middle', 'font-size': size, 'font-weight': weight, 'font-family': 'Inter, Helvetica, Arial, sans-serif' });
    node.textContent = value;
    return node;
  }

  function roadBlock(chart, segment) {
    var x0 = xAt(segment.startFraction);
    var x1 = xAt(segment.endFraction);
    var width = Math.max(2, x1 - x0);
    chart.appendChild(svg('rect', {
      x: x0, y: MAIN_Y - BLOCK_HEIGHT / 2, width: width, height: BLOCK_HEIGHT,
      fill: segment.jam ? 'url(#hatch)' : '#fff', stroke: '#000', 'stroke-width': 3
    }));
    var center = x0 + width / 2;
    if (width >= 34) {
      if (segment.jam) {
        chart.appendChild(svg('rect', { x: center - 20, y: MAIN_Y - 9, width: 40, height: 18, fill: '#fff', stroke: '#000', 'stroke-width': 1.5 }));
      }
      chart.appendChild(text(center, MAIN_Y + 5, segment.road, 13, 800));
    }
    var minutesText = segment.minutes + ' min' + (segment.delayMinutes > 0 ? ' (+' + segment.delayMinutes + ')' : '');
    chart.appendChild(text(center, MAIN_Y - BLOCK_HEIGHT / 2 - 6, width >= 34 ? minutesText : segment.road + ' ' + segment.minutes + '′', 11, 700));
  }

  function mainRoute(chart, data) {
    var segments = data.segments || [];
    if (segments.length === 0) {
      chart.appendChild(svg('line', { x1: START_X, y1: MAIN_Y, x2: END_X, y2: MAIN_Y, stroke: '#000', 'stroke-width': 6 }));
      return;
    }
    chart.appendChild(svg('line', { x1: START_X, y1: MAIN_Y, x2: END_X, y2: MAIN_Y, stroke: '#000', 'stroke-width': 4 }));
    segments.filter(function (segment) { return segment.road; }).forEach(function (segment) {
      roadBlock(chart, segment);
    });
  }

  function map(data) {
    var chart = svg('svg', { width: 796, height: 232, viewBox: '0 0 796 232', 'aria-hidden': 'true' });
    chart.setAttribute('class', 'map');
    var defs = svg('defs', {});
    var pattern = svg('pattern', { id: 'hatch', width: 6, height: 6, patternUnits: 'userSpaceOnUse', patternTransform: 'rotate(45)' });
    pattern.appendChild(svg('rect', { width: 6, height: 6, fill: '#fff' }));
    pattern.appendChild(svg('rect', { width: 3, height: 6, fill: '#000' }));
    defs.appendChild(pattern);
    chart.appendChild(defs);
    data.alternatives.forEach(function (alternative, index) {
      chart.appendChild(branch(branchX(alternative, index), ALTERNATIVE_Y[index]));
      chart.appendChild(stop(END_X, ALTERNATIVE_Y[index], 9, '#000'));
      chart.appendChild(text(END_X + 12, ALTERNATIVE_Y[index] - 16, TEXT.arrival(alternative.arrival), 12, 700, 'end'));
    });
    mainRoute(chart, data);
    if (!data.segments && data.delay >= JAM_THRESHOLD_MINUTES) {
      chart.appendChild(svg('rect', { x: 300, y: MAIN_Y - 9, width: 240, height: 18, fill: 'url(#hatch)', stroke: '#000', 'stroke-width': 2 }));
    }
    chart.appendChild(stop(START_X, MAIN_Y, 10, '#000'));
    chart.appendChild(stop(END_X, MAIN_Y, 10, '#000'));
    chart.appendChild(label(START_X, 16, data.originLabel));
    chart.appendChild(label(END_X, 16, data.destinationLabel));
    return chart;
  }

  function chip(text, x, y) {
    var node = el('span', 'chip', text);
    node.style.left = x + 'px';
    node.style.top = (MAP_TOP + y - 9) + 'px';
    return node;
  }

  function alternativeRow(alternative, index) {
    var row = el('div', 'alternative');
    row.style.top = (MAP_TOP + ALTERNATIVE_Y[index] + 6) + 'px';
    row.appendChild(el('span', 'alternative-delta', alternative.difference));
    row.appendChild(el('span', 'alternative-minutes', alternative.minutes + ' min'));
    return row;
  }

  function messageRow(message) {
    var row = el('div', 'message');
    row.appendChild(el('span', 'message-road', message.road));
    row.appendChild(el('span', 'message-text', message.text));
    return row;
  }

  function messages(data) {
    var block = el('div', 'messages');
    var head = el('div', 'messages-head');
    head.appendChild(el('span', 'messages-title', TEXT.messages));
    var count = data.messages.length;
    head.appendChild(el('span', 'messages-count', count === 0 ? '' : TEXT.messageCount(count)));
    block.appendChild(head);
    if (count === 0) {
      block.appendChild(el('div', 'message none', TEXT.noMessages));
    }
    data.messages.forEach(function (message) { block.appendChild(messageRow(message)); });
    return block;
  }

  function back(data) {
    var block = el('div', 'back');
    block.appendChild(el('div', 'back-title', TEXT.back));
    var line = el('div', 'back-line');
    line.appendChild(el('span', 'back-value', String(data.back.minutes)));
    line.appendChild(el('span', 'back-unit', 'min'));
    line.appendChild(el('span', data.back.delay > 0 ? 'back-delay heavy' : 'back-delay', data.back.delayLabel));
    block.appendChild(line);
    block.appendChild(el('div', 'back-via', data.back.via));
    return block;
  }

  function render(data, root) {
    root.appendChild(header(data));
    root.appendChild(summary(data));
    root.appendChild(map(data));
    if (!data.segments) {
      root.appendChild(chip(data.road, 525, MAIN_Y));
    }
    data.alternatives.forEach(function (alternative, index) {
      root.appendChild(chip(alternative.road, branchX(alternative, index) + BRANCH_RUN + 60, ALTERNATIVE_Y[index]));
      root.appendChild(alternativeRow(alternative, index));
    });
    root.appendChild(el('div', 'rule'));
    root.appendChild(messages(data));
    root.appendChild(el('div', 'column-rule'));
    root.appendChild(back(data));
  }

  function hasNumbers(item, names) {
    return !!item && names.every(function (name) { return typeof item[name] === 'number'; });
  }

  function hasTexts(item, names) {
    return !!item && names.every(function (name) { return typeof item[name] === 'string'; });
  }

  function isListOf(items, isUsableItem) {
    return Array.isArray(items) && items.every(isUsableItem);
  }

  function isUsableAlternative(alternative) {
    return hasNumbers(alternative, ['minutes']) && hasTexts(alternative, ['road', 'difference', 'arrival']);
  }

  function isUsableMessage(message) {
    return hasTexts(message, ['road', 'text']);
  }

  function isUsableSegment(segment) {
    return hasNumbers(segment, ['minutes', 'startFraction', 'endFraction', 'delayMinutes'])
      && (segment.road === null || typeof segment.road === 'string');
  }

  function isUsableBack(back) {
    return hasNumbers(back, ['minutes', 'delay']) && hasTexts(back, ['delayLabel', 'via']);
  }

  function isUsable(data) {
    return hasNumbers(data, ['total', 'delay'])
      && hasTexts(data, ['updatedLabel', 'delayLabel', 'via', 'depart', 'arrive'])
      && isListOf(data.alternatives, isUsableAlternative)
      && isListOf(data.messages, isUsableMessage)
      && isListOf(data.segments, isUsableSegment)
      && isUsableBack(data.back);
  }

  function renderWithoutData(data, root) {
    root.appendChild(headerWithoutData());
    root.appendChild(el('div', 'offline', data && data.notSetUp === true ? TEXT.notSetUp : TEXT.unavailable));
  }

  function start(data, root) {
    if (isUsable(data)) {
      render(data, root);
    } else {
      renderWithoutData(data, root);
    }
  }

  start(window.data, document.getElementById('root'));
})();
