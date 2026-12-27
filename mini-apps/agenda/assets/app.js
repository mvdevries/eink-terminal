(function () {
  var h = window.dom.h;
  var GUTTER = 58;
  var COLUMN_WIDTH = 104;
  var TOP = 92;
  var HOUR_HEIGHT = 44;

  var SWATCH_STYLE = {
    x: 'border:2px solid #000;background:#000',
    p: 'border:2px solid #000;background:repeating-linear-gradient(45deg,#aaa 0 1.5px,#fff 1.5px 9px)',
    v: 'border:1.5px solid #000;background:repeating-linear-gradient(135deg,#aaa 0 1.5px,#fff 1.5px 9px)'
  };

  var KIND_STYLE = {
    x: 'background:#000;color:#fff;border:2px solid #000;',
    p: 'background:repeating-linear-gradient(45deg,#aaa 0 1.5px,#fff 1.5px 9px);color:#000;border:2px solid #000;',
    v: 'background:repeating-linear-gradient(135deg,#aaa 0 1.5px,#fff 1.5px 9px);color:#000;border:1.5px solid #000;'
  };

  var TEXTS = {
    en: {
      allDay: 'all day',
      nightNote: 'after 00:00 = night after that day',
      edgesNote: '↑ started earlier · ↓ continues',
      now: 'now',
      noData: 'no data',
      notSetUp: 'Enter at least one calendar link',
      unavailable: 'Agenda not available'
    },
    nl: {
      allDay: 'hele dag',
      nightNote: 'na 00:00 = nacht na die dag',
      edgesNote: '↑ eerder begonnen · ↓ loopt door',
      now: 'nu',
      noData: 'geen gegevens',
      notSetUp: 'Vul minstens één agendalink in',
      unavailable: 'Agenda niet beschikbaar'
    }
  };
  var TEXT = window.settings && window.settings.locale === 'nl' ? TEXTS.nl : TEXTS.en;

  function abs(css) {
    return 'position:absolute;' + css;
  }

  function pad(number) {
    return (number < 10 ? '0' : '') + number;
  }

  function clock(time) {
    var hours = Math.floor(time);
    var minutes = Math.round((time - hours) * 60);
    if (minutes === 60) {
      hours += 1;
      minutes = 0;
    }
    return pad(hours % 24) + ':' + pad(minutes);
  }

  function columnHeads(columns) {
    return columns.map(function (column, i) {
      var style = column.today
        ? 'background:#000;color:#fff;'
        : (i === 0 || column.weekend) ? 'color:#555;border-bottom:1px solid #000;' : 'border-bottom:1px solid #000;';
      return h('div', {
        style: abs('top:40px;height:28px;box-sizing:border-box;display:flex;align-items:center;justify-content:center;gap:5px;font-size:13px;left:' + (GUTTER + i * COLUMN_WIDTH) + 'px;width:' + COLUMN_WIDTH + 'px;' + style)
      }, [
        h('span', { text: column.name, style: 'font-weight:800' }),
        h('span', { text: column.num, style: 'font-weight:500' })
      ]);
    });
  }

  function allDayRow(allDay) {
    var nodes = [
      h('div', { text: TEXT.allDay, style: abs('left:0;top:68px;width:58px;height:22px;box-sizing:border-box;padding-right:6px;display:flex;align-items:center;justify-content:flex-end;white-space:nowrap;font-size:11px;font-weight:700;color:#555') }),
      h('div', { style: abs('left:58px;top:90px;width:728px;height:1px;background:#000') })
    ];
    allDay.forEach(function (item) {
      nodes.push(h('div', {
        style: abs('top:71px;height:17px;box-sizing:border-box;border-radius:3px;padding:1px 3px;font-size:11px;font-weight:700;line-height:13px;white-space:nowrap;overflow:hidden;left:' + (GUTTER + item.col * COLUMN_WIDTH + 3) + 'px;width:' + ((item.span || 1) * COLUMN_WIDTH - 6) + 'px;' + KIND_STYLE[item.kind])
      }, [h('span', { text: item.title, style: 'display:block;overflow:hidden;text-overflow:ellipsis' })]));
    });
    return nodes;
  }

  function grid(start, windowHours) {
    var nodes = [];
    for (var i = 0; i <= windowHours; i++) {
      var hour = start + i;
      var y = TOP + i * HOUR_HEIGHT;
      var midnight = hour % 24 === 0 && i > 0 && i < windowHours;
      var border = midnight ? 'border-top:2px solid #000;' : (i === windowHours ? 'border-top:1px solid #000;' : 'border-top:1px dotted #aaa;');
      nodes.push(h('div', { style: abs('left:58px;width:728px;height:0;top:' + y + 'px;' + border) }));
      if (i < windowHours) {
        nodes.push(h('div', {
          text: pad(hour % 24) + ':00',
          style: abs('left:0;width:52px;height:14px;line-height:14px;text-align:right;font-size:11px;font-weight:700;color:#555;top:' + (y - 7) + 'px;' + (midnight ? 'color:#000;' : ''))
        }));
      }
    }
    for (var c = 1; c <= 6; c++) {
      nodes.push(h('div', { style: abs('top:68px;width:1px;height:376px;background:#aaa;left:' + (GUTTER + c * COLUMN_WIDTH) + 'px') }));
    }
    return nodes;
  }

  function eventBox(event, start, end) {
    var clippedStart = Math.max(event.st, start);
    var clippedEnd = Math.min(event.en, end);
    var count = event.of || 1;
    var slot = event.slot || 0;
    var width = Math.floor((COLUMN_WIDTH - 6) / count) - (count > 1 ? 1 : 0);
    var left = GUTTER + event.col * COLUMN_WIDTH + 3 + slot * (width + 2);
    var top = TOP + (clippedStart - start) * HOUR_HEIGHT + 1;
    var height = (clippedEnd - clippedStart) * HOUR_HEIGHT - 2;
    var time = clock(event.st) + '–' + clock(event.en);
    if (event.st < start) {
      time = '↑ ' + time;
    }
    if (event.en > end) {
      time += ' ↓';
    }
    return h('div', {
      style: abs('box-sizing:border-box;border-radius:4px;padding:3px 5px;overflow:hidden;line-height:1.2;' + KIND_STYLE[event.kind] + 'left:' + left + 'px;top:' + top + 'px;width:' + width + 'px;height:' + height + 'px;')
    }, [
      h('div', { text: event.title, style: 'font-size:12px;font-weight:700;white-space:nowrap;overflow:hidden;text-overflow:ellipsis' }),
      height >= 32 ? h('div', {}, [h('span', { text: time, style: 'font-size:11px;font-weight:600;margin-top:1px' })]) : null
    ]);
  }

  function nowMarker(data) {
    var offset = data.nowHour - data.startHour;
    if (offset < 0 || offset >= data.windowHours) {
      return [];
    }
    var y = TOP + offset * HOUR_HEIGHT;
    return [
      h('div', { style: abs('left:58px;width:728px;height:0;border-top:2px dashed #555;top:' + Math.round(y) + 'px') }),
      h('div', { style: abs('left:' + (GUTTER + COLUMN_WIDTH) + 'px;width:104px;height:5px;background:#000;top:' + Math.round(y - 2) + 'px') }),
      h('div', { text: data.nowLabel, style: abs('left:2px;width:52px;height:17px;background:#000;color:#fff;font-size:11px;font-weight:800;line-height:17px;text-align:center;border-radius:3px;top:' + Math.round(y - 8) + 'px') })
    ];
  }

  function legendItem(swatchStyle, label) {
    return h('span', { style: 'display:flex;align-items:center;gap:6px' }, [
      h('span', { style: 'width:14px;height:10px;box-sizing:border-box;border-radius:2px;' + swatchStyle }),
      label
    ]);
  }

  function legend(data) {
    return (data.calendars || []).map(function (calendar) {
      return legendItem(SWATCH_STYLE[calendar.kind], calendar.name);
    });
  }

  function footer(data) {
    return h('div', {
      style: abs('left:0;top:450px;width:796px;height:26px;box-sizing:border-box;border-top:2px solid #000;padding:0 12px;display:flex;align-items:center;gap:18px;font-size:12px;font-weight:600')
    }, legend(data).concat([
      h('span', {
        text: data.nextDayNote ? TEXT.nightNote : TEXT.edgesNote,
        style: 'margin-left:auto;color:#555'
      })
    ]));
  }

  function render(data) {
    var end = data.startHour + data.windowHours;
    window.renderHeader(window.dom.byId('header'), {
      icon: 'agenda',
      heading: 'Agenda',
      sub: data.sub,
      meta: data.meta,
      badge: TEXT.now + ' ' + data.nowLabel
    });
    var content = window.dom.byId('content');
    window.dom.clear(content);
    var nodes = [].concat(
      columnHeads(data.columns),
      allDayRow(data.allDay),
      grid(data.startHour, data.windowHours),
      data.events.map(function (event) { return eventBox(event, data.startHour, end); }),
      nowMarker(data),
      [footer(data)]
    );
    nodes.forEach(function (node) {
      content.appendChild(node);
    });
  }

  function hasNumbers(item, names) {
    return !!item && names.every(function (name) { return typeof item[name] === 'number'; });
  }

  function hasTexts(item, names) {
    return !!item && names.every(function (name) { return typeof item[name] === 'string'; });
  }

  function hasKnownKind(item) {
    return hasTexts(item, ['kind']) && Object.keys(KIND_STYLE).indexOf(item.kind) >= 0;
  }

  function isListOf(items, isUsableItem) {
    return Array.isArray(items) && items.every(isUsableItem);
  }

  function isUsableColumn(column) {
    return hasTexts(column, ['name']) && hasNumbers(column, ['num']);
  }

  function isUsableAllDayItem(item) {
    return hasNumbers(item, ['col']) && hasTexts(item, ['title']) && hasKnownKind(item);
  }

  function isUsableEvent(event) {
    return hasNumbers(event, ['col', 'st', 'en']) && hasTexts(event, ['title']) && hasKnownKind(event);
  }

  function isUsableCalendar(calendar) {
    return hasTexts(calendar, ['name']) && hasKnownKind(calendar);
  }

  function isUsable(data) {
    return hasNumbers(data, ['startHour', 'windowHours', 'nowHour'])
      && hasTexts(data, ['sub', 'meta', 'nowLabel'])
      && isListOf(data.columns, isUsableColumn)
      && isListOf(data.allDay, isUsableAllDayItem)
      && isListOf(data.events, isUsableEvent)
      && isListOf(data.calendars, isUsableCalendar);
  }

  function renderWithoutData(data) {
    window.renderHeader(window.dom.byId('header'), { icon: 'agenda', heading: 'Agenda', sub: '', meta: '', badge: TEXT.noData });
    var content = window.dom.byId('content');
    window.dom.clear(content);
    content.appendChild(h('div', { class: 'offline', text: data && data.notSetUp === true ? TEXT.notSetUp : TEXT.unavailable }));
  }

  var data = window.data;
  if (isUsable(data)) {
    render(data);
  } else {
    renderWithoutData(data);
  }
})();
