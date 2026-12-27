(function () {
  var h = window.dom.h;
  var s = window.dom.s;
  var fmt = window.dom.formatNumber;
  var TEXTS = {
    en: {
      heading: 'Weather',
      feelsLike: function (feel, humidity) { return 'feels ' + feel + '° · humidity ' + humidity + '%'; },
      wind: 'Wind',
      gusts: 'Gusts',
      speed: ' km/h',
      next12Hours: 'Next 12 hours',
      hourSuffix: 'h',
      temperature: 'temp',
      updated: function (time) { return 'updated ' + time; },
      noData: 'no data',
      unavailable: 'Weather data not available'
    },
    nl: {
      heading: 'Weer',
      feelsLike: function (feel, humidity) { return 'gevoel ' + feel + '° · vocht ' + humidity + '%'; },
      wind: 'Wind',
      gusts: 'Windstoten',
      speed: ' km/u',
      next12Hours: 'Komende 12 uur',
      hourSuffix: 'u',
      temperature: 'temp',
      updated: function (time) { return 'bijgewerkt ' + time; },
      noData: 'geen gegevens',
      unavailable: 'Weergegevens niet beschikbaar'
    }
  };
  var TEXT = window.settings && window.settings.locale === 'nl' ? TEXTS.nl : TEXTS.en;
  var COLUMN_START = 68;
  var COLUMN_WIDTH = 104;
  var HOUR_STEP = 18;
  var HOUR_BAR_WIDTH = 14;
  var HOURLY_TEMPERATURE_MARGIN = 1;
  var NOW_TEMPERATURE_SIZE = 92;
  var NOW_TEMPERATURE_COMPACT_SIZE = 72;
  var TILE_ICON_SIZE = 20;
  var TILE_VALUE_SIZE = 32;
  var TILE_DETAIL_SIZE = 15;
  var HOURLY_VALUE_SIZE = 16;
  var HOURLY_LABEL_MARGIN = 18;
  var HOURLY_CHART_WIDTH = 226;
  var WEEK_MAX_SIZE = 18;
  var WEEK_VALUE_SIZE = 14;
  var DITHER = 'data-eink-dither';

  function crisp(value) {
    return Math.round(value) + 0.5;
  }

  function dithered(attributes) {
    attributes[DITHER] = '';
    return attributes;
  }

  function abs(css) {
    return 'position:absolute;' + css;
  }

  function nowTemperatureSize(temperature) {
    return String(temperature).length > 2 ? NOW_TEMPERATURE_COMPACT_SIZE : NOW_TEMPERATURE_SIZE;
  }

  function nowBlock(now) {
    return h('div', { style: abs('left:12px;top:48px;width:250px;height:160px') }, [
      h('div', { style: 'display:flex;align-items:center;gap:6px' }, [
        window.weatherIcon(now.icon, 76),
        h('div', { text: now.temp + '°', style: 'font-weight:300;letter-spacing:-4px;line-height:' + NOW_TEMPERATURE_SIZE + 'px;font-size:' + nowTemperatureSize(now.temp) + 'px' })
      ]),
      h('div', { text: now.condition, style: 'font-size:18px;font-weight:800;margin-top:10px;white-space:nowrap' }),
      h('div', { text: TEXT.feelsLike(now.feel, now.humidity), style: 'font-size:13px;font-weight:600;color:#555;margin-top:3px' })
    ]);
  }

  function tileIcon(children, extraStyle) {
    return s('svg', {
      width: TILE_ICON_SIZE,
      height: TILE_ICON_SIZE,
      viewBox: '0 0 24 24',
      fill: 'none',
      stroke: '#000',
      'stroke-width': 2.3,
      'stroke-linecap': 'round',
      'stroke-linejoin': 'round',
      'aria-hidden': 'true',
      style: 'flex-shrink:0;' + (extraStyle || '')
    }, children);
  }

  function tile(icon, label, value, valueSuffix, unit, boxStyle) {
    return h('div', { style: 'padding:6px 0 0 10px;white-space:nowrap;' + boxStyle }, [
      h('div', { style: 'display:flex;align-items:center;gap:6px;height:' + TILE_ICON_SIZE + 'px' }, [
        icon,
        h('span', { text: label, style: 'font-size:12px;font-weight:700;color:#555' })
      ]),
      h('div', { style: 'margin-top:2px;font-weight:800;line-height:1;font-size:' + TILE_VALUE_SIZE + 'px' }, [
        value,
        valueSuffix ? h('span', { text: ' ' + valueSuffix, style: 'font-size:' + TILE_DETAIL_SIZE + 'px' }) : null
      ]),
      h('div', { text: unit, style: 'font-weight:700;line-height:17px;font-size:' + TILE_DETAIL_SIZE + 'px' })
    ]);
  }

  function tilesBlock(now) {
    var grid = h('div', {
      style: abs('left:266px;top:46px;width:270px;height:164px;display:grid;grid-template-columns:repeat(2,minmax(0,1fr));border-left:2px solid #000')
    });
    grid.appendChild(tile(
      tileIcon([s('path', { d: 'M12 3v18M5 10l7-7 7 7' })], 'transform:rotate(' + now.windRot + 'deg)'),
      TEXT.wind, String(now.windBft), 'Bft ' + now.windDir, now.windKmh + TEXT.speed,
      'border-bottom:1px solid #aaa;border-right:1px solid #aaa'
    ));
    grid.appendChild(tile(
      tileIcon([s('path', { d: 'M3 8h10a3 3 0 1 0-3-3M3 12h15a3 3 0 1 1-3 3M3 16h7a2.5 2.5 0 1 1-2.5 2.5' })]),
      TEXT.gusts, String(now.gustBft), 'Bft', now.gustKmh + TEXT.speed,
      'border-bottom:1px solid #aaa'
    ));
    grid.appendChild(tile(
      tileIcon([s('path', { d: 'M12 3s-6 7-6 11a6 6 0 0 0 12 0c0-4-6-11-6-11z' })]),
      now.precip.label, now.precip.value, '', now.precip.unit,
      'border-right:1px solid #aaa'
    ));
    grid.appendChild(tile(
      tileIcon([s('path', { d: 'M7 17a5 5 0 0 1 10 0M12 4v3M4.5 9.5l2 2M19.5 9.5l-2 2M2 17h20M8 21h8' })]),
      now.extra.label, now.extra.value, '', now.extra.unit,
      ''
    ));
    return grid;
  }

  function hourlyBlock(hourly) {
    var temps = hourly.temps;
    var rain = hourly.rain;
    var hmax = Math.max.apply(null, temps);
    var hmin = Math.min.apply(null, temps);
    var scaleTop = hmax + HOURLY_TEMPERATURE_MARGIN;
    var scaleBottom = hmin - HOURLY_TEMPERATURE_MARGIN;
    var hy = function (t) {
      return 22 + (scaleTop - t) / (scaleTop - scaleBottom) * 70;
    };
    var rmax = Math.max(1, Math.max.apply(null, rain));
    var clampX = function (x) {
      return Math.min(HOURLY_CHART_WIDTH - HOURLY_LABEL_MARGIN, Math.max(HOURLY_LABEL_MARGIN, x));
    };
    var hourX = function (i) {
      return i * HOUR_STEP + HOUR_BAR_WIDTH / 2;
    };
    var svg = s('svg', { width: HOURLY_CHART_WIDTH, height: 142, viewBox: '0 0 ' + HOURLY_CHART_WIDTH + ' 142', style: 'display:block;margin-top:4px', 'aria-hidden': 'true' });
    svg.appendChild(s('line', { x1: 0, y1: 118, x2: HOURLY_CHART_WIDTH, y2: 118, stroke: '#000', 'stroke-width': 2 }));
    for (var k = 0; k < 11; k++) {
      var gx = (k + 1) * HOUR_STEP - 1.5;
      svg.appendChild(s('line', { x1: gx, y1: 14, x2: gx, y2: 117, stroke: '#aaa', 'stroke-width': 1, 'stroke-dasharray': '2 3' }));
    }
    rain.forEach(function (value, i) {
      var barHeight = Math.round(value / rmax * 34);
      if (barHeight > 0) {
        svg.appendChild(s('rect', { x: i * HOUR_STEP, y: 117 - barHeight, width: HOUR_BAR_WIDTH, height: barHeight, fill: '#aaa' }));
      }
    });
    svg.appendChild(s('polyline', dithered({
      points: temps.map(function (t, i) { return crisp(hourX(i)) + ',' + crisp(hy(t)); }).join(' '),
      fill: 'none',
      stroke: '#000',
      'stroke-width': 3,
      'stroke-linejoin': 'round'
    })));
    var iMax = temps.indexOf(hmax);
    var iMin = temps.lastIndexOf(hmin);
    [
      { x: clampX(hourX(iMax)), y: hy(hmax) - 8, t: hmax + '°' },
      { x: clampX(hourX(iMin)), y: Math.min(112, hy(hmin) + 20), t: hmin + '°' }
    ].forEach(function (mark) {
      svg.appendChild(s('text', { x: Math.round(mark.x), y: Math.round(mark.y), 'text-anchor': 'middle', 'font-size': HOURLY_VALUE_SIZE, 'font-weight': 800, 'font-family': 'Inter, sans-serif', text: mark.t }));
    });
    [1, 4, 7, 10].forEach(function (i) {
      var x = crisp(hourX(i));
      svg.appendChild(s('line', { x1: x, y1: 119, x2: x, y2: 127, stroke: '#000', 'stroke-width': 3 }));
      svg.appendChild(s('text', { x: Math.round(hourX(i)), y: 138, 'text-anchor': 'middle', 'font-size': 11, 'font-weight': 700, fill: '#555', 'font-family': 'Inter, sans-serif', text: ((hourly.startHour + i) % 24) + TEXT.hourSuffix }));
    });
    return h('div', {
      style: abs('left:546px;top:46px;width:238px;height:164px;border-left:2px solid #000;box-sizing:border-box;padding-left:10px')
    }, [
      h('div', { text: TEXT.next12Hours, style: 'font-size:11px;font-weight:700;color:#555;margin-top:4px' }),
      svg
    ]);
  }

  function legendLine(svgChildren, label, height) {
    return h('div', { style: 'display:flex;align-items:center;gap:4px;font-size:10px;font-weight:700;color:#555;line-height:13px;margin-top:2px' }, [
      s('svg', { width: 16, height: height, viewBox: '0 0 16 ' + height, 'aria-hidden': 'true' }, svgChildren),
      label
    ]);
  }

  function legends(data) {
    return [
      h('div', { style: abs('left:12px;top:296px;width:54px') }, [
        h('div', { text: TEXT.temperature, style: 'font-size:11px;font-weight:800;line-height:14px' }),
        legendLine([s('line', { x1: 0, y1: 2.5, x2: 16, y2: 2.5, stroke: '#000', 'stroke-width': 3 })], 'max', 6),
        legendLine([s('line', { x1: 0, y1: 3, x2: 16, y2: 3, stroke: '#555', 'stroke-width': 2, 'stroke-dasharray': '4 2' })], 'min', 6)
      ]),
      h('div', { style: abs('left:12px;top:404px;width:54px') }, [
        h('div', { style: 'font-size:11px;font-weight:800;line-height:14px' }, [
          'wind ',
          h('span', { text: 'Bft', style: 'color:#555;font-weight:700' })
        ]),
        legendLine([s('line', { x1: 0, y1: 2.5, x2: 16, y2: 2.5, stroke: '#000', 'stroke-width': 3 })], 'wind', 6)
      ]),
      h('div', { style: abs('left:12px;top:451px;width:56px;white-space:nowrap;font-size:11px;font-weight:800;line-height:14px') }, [
        data.rowLabel + ' ',
        h('span', { text: data.rowUnit, style: 'color:#555;font-weight:700' })
      ])
    ];
  }

  function weekBlock(days) {
    var frag = document.createDocumentFragment();
    var hi = Math.max.apply(null, days.map(function (d) { return d.max; }));
    var lo = Math.min.apply(null, days.map(function (d) { return d.min; }));
    var ty = function (t) {
      return 304 + (hi - t) / Math.max(1, hi - lo) * 54;
    };
    var windMax = Math.max(4, Math.max.apply(null, days.map(function (d) { return d.windBft; })));
    var wy = function (v) {
      return 436 - v / windMax * 32;
    };
    var rmax = Math.max(1, Math.max.apply(null, days.map(function (d) { return d.rain; })));

    frag.appendChild(h('div', { style: abs('left:0;top:214px;width:796px;height:2px;background:#000') }));
    for (var c = 1; c <= 6; c++) {
      frag.appendChild(h('div', { style: abs('top:216px;width:1px;height:260px;background:#aaa;left:' + (COLUMN_START + c * COLUMN_WIDTH) + 'px') }));
    }

    var points = days.map(function (d, i) {
      var x = COLUMN_START + i * COLUMN_WIDTH + COLUMN_WIDTH / 2;
      return { x: x, ymax: Math.round(ty(d.max)), ymin: Math.round(ty(d.min)), yw: Math.round(wy(d.windBft)) };
    });
    var thickLine = function (key) {
      return points.map(function (p) { return (p.x + 0.5) + ',' + (p[key] + 0.5); }).join(' ');
    };
    var line = function (key) {
      return points.map(function (p) { return p.x + ',' + p[key]; }).join(' ');
    };
    var chart = s('svg', { width: 796, height: 476, viewBox: '0 0 796 476', style: 'position:absolute;left:0;top:0', 'aria-hidden': 'true' });
    chart.appendChild(s('polyline', dithered({ points: thickLine('ymax'), fill: 'none', stroke: '#000', 'stroke-width': 3, 'stroke-linejoin': 'round' })));
    chart.appendChild(s('polyline', dithered({ points: line('ymin'), fill: 'none', stroke: '#555', 'stroke-width': 2, 'stroke-dasharray': '5 3', 'stroke-linejoin': 'round' })));
    chart.appendChild(s('polyline', dithered({ points: thickLine('yw'), fill: 'none', stroke: '#000', 'stroke-width': 3, 'stroke-linejoin': 'round' })));
    points.forEach(function (p) {
      chart.appendChild(s('circle', { cx: p.x + 0.5, cy: p.ymax + 0.5, r: 4.5, fill: '#000' }));
      chart.appendChild(s('circle', { cx: p.x, cy: p.ymin, r: 3.5, fill: '#fff', stroke: '#555', 'stroke-width': 2 }));
      chart.appendChild(s('circle', { cx: p.x + 0.5, cy: p.yw + 0.5, r: 4.5, fill: '#000' }));
    });
    frag.appendChild(chart);

    days.forEach(function (d, i) {
      var left = COLUMN_START + i * COLUMN_WIDTH;
      var p = points[i];
      var headStyle = i === 0
        ? 'background:#000;color:#fff;'
        : d.weekend ? 'color:#555;border-bottom:1px solid #000;' : 'border-bottom:1px solid #000;';
      frag.appendChild(h('div', {
        style: abs('top:216px;height:28px;width:104px;box-sizing:border-box;display:flex;align-items:center;justify-content:center;gap:5px;font-size:13px;left:' + left + 'px;' + headStyle)
      }, [
        h('span', { text: d.name, style: 'font-weight:800' }),
        h('span', { text: d.num, style: 'font-weight:500' })
      ]));
      frag.appendChild(h('div', { style: abs('top:245px;width:104px;display:flex;justify-content:center;left:' + left + 'px') }, [window.weatherIcon(d.icon, 34)]));
      frag.appendChild(h('div', { text: d.max + '°', style: abs('width:60px;text-align:center;font-weight:800;font-size:' + WEEK_MAX_SIZE + 'px;left:' + (p.x - 30) + 'px;top:' + (p.ymax - 25) + 'px') }));
      frag.appendChild(h('div', { text: d.min + '°', style: abs('width:60px;text-align:center;font-weight:600;font-size:' + WEEK_VALUE_SIZE + 'px;left:' + (p.x - 30) + 'px;top:' + (p.ymin + 6) + 'px') }));
      frag.appendChild(h('div', { style: abs('width:80px;text-align:center;font-weight:800;font-size:' + WEEK_VALUE_SIZE + 'px;left:' + (p.x - 40) + 'px;top:' + (p.yw - 24) + 'px') }, [
        d.windBft + ' ',
        h('span', { text: d.dir, style: 'font-weight:600' })
      ]));
      var fill = Math.round(Math.min(d.rain, 10) / 10 * 49);
      frag.appendChild(h('div', {
        style: abs('top:442px;width:104px;display:flex;flex-direction:column;align-items:center;gap:2px;font-weight:800;line-height:16px;font-size:' + WEEK_VALUE_SIZE + 'px;left:' + left + 'px')
      }, [
        h('span', { text: d.rain === 0 ? '–' : fmt(d.rain) }),
        h('span', { style: 'position:relative;flex:none;width:52px;height:12px;box-sizing:border-box;border:2px solid #000;border-radius:2px;background:#fff;overflow:hidden' }, [
          h('span', { style: 'position:absolute;left:0;top:0;bottom:0;background:#000;width:' + fill + 'px' }),
          h('span', { style: 'position:absolute;left:24px;top:0;bottom:0;width:1px;background:#555' })
        ])
      ]));
    });
    return frag;
  }

  function render(data) {
    window.renderHeader(window.dom.byId('header'), {
      icon: 'weather',
      heading: TEXT.heading,
      sub: data.location,
      meta: TEXT.updated(data.updated),
      badge: ''
    });
    var content = window.dom.byId('content');
    window.dom.clear(content);
    content.appendChild(nowBlock(data.now));
    content.appendChild(tilesBlock(data.now));
    content.appendChild(hourlyBlock(data.hourly));
    content.appendChild(weekBlock(data.days));
    legends(data).forEach(function (node) {
      content.appendChild(node);
    });
  }

  function renderOffline() {
    window.renderHeader(window.dom.byId('header'), { icon: 'weather', heading: TEXT.heading, sub: '', meta: '', badge: TEXT.noData });
    var content = window.dom.byId('content');
    window.dom.clear(content);
    content.appendChild(h('div', { class: 'offline', text: TEXT.unavailable }));
  }

  var data = window.data;
  if (data && data.now && data.hourly && data.days && data.days.length) {
    render(data);
  } else {
    renderOffline();
  }
})();
