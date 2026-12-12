(function () {
  var h = window.dom.h;
  var s = window.dom.s;
  var fmt = window.dom.formatNumber;

  var KIND_MARK = {
    x: 'background:#000;border:2px solid #000;',
    p: 'border:2px solid #000;background:repeating-linear-gradient(45deg,#aaa 0 1.5px,#fff 1.5px 6px);',
    v: 'border:1.5px solid #000;background:repeating-linear-gradient(135deg,#aaa 0 1.5px,#fff 1.5px 6px);'
  };

  function abs(css) {
    return 'position:absolute;' + css;
  }

  function hourlyChart(hourly) {
    var temps = hourly.temps;
    var rain = hourly.rain;
    var step = 24.4;
    var hmax = Math.max.apply(null, temps);
    var hmin = Math.min.apply(null, temps);
    var hy = function (t) {
      return 24 + (hmax - t) / Math.max(1, hmax - hmin) * 44;
    };
    var rmax = Math.max(1, Math.max.apply(null, rain));
    var cx = function (i) {
      return Math.min(274, Math.max(8, 8 + i * step));
    };
    var svg = s('svg', { width: 282, height: 126, viewBox: '0 0 282 126', style: 'display:block;margin-top:4px', 'aria-hidden': 'true' });
    svg.appendChild(s('line', { x1: 0, y1: 98, x2: 282, y2: 98, stroke: '#000', 'stroke-width': 1.5 }));
    for (var k = 0; k < 11; k++) {
      var gx = ((k + 1) * step - 4.2).toFixed(2);
      svg.appendChild(s('line', { x1: gx, y1: 14, x2: gx, y2: 98, stroke: '#aaa', 'stroke-width': 1, 'stroke-dasharray': '2 3' }));
    }
    rain.forEach(function (value, i) {
      var barHeight = Math.round(value / rmax * 34);
      if (barHeight > 0) {
        svg.appendChild(s('rect', { x: (i * step).toFixed(1), y: 98 - barHeight, width: 16, height: barHeight, fill: '#aaa' }));
      }
    });
    svg.appendChild(s('polyline', {
      points: temps.map(function (t, i) { return (8 + i * step).toFixed(1) + ',' + hy(t).toFixed(1); }).join(' '),
      fill: 'none',
      stroke: '#000',
      'stroke-width': 3,
      'stroke-linejoin': 'round'
    }));
    var iMax = temps.indexOf(hmax);
    var iMin = temps.lastIndexOf(hmin);
    [
      { x: cx(iMax), y: hy(hmax) - 8, t: hmax + '°' },
      { x: cx(iMin), y: Math.min(94, hy(hmin) + 18), t: hmin + '°' }
    ].forEach(function (mark) {
      svg.appendChild(s('text', { x: mark.x, y: mark.y, 'text-anchor': 'middle', 'font-size': 13, 'font-weight': 800, 'font-family': 'Inter, sans-serif', text: mark.t }));
    });
    [1, 4, 7, 10].forEach(function (i) {
      var x = (8 + i * step).toFixed(1);
      svg.appendChild(s('line', { x1: x, y1: 98, x2: x, y2: 107, stroke: '#000', 'stroke-width': 3 }));
      svg.appendChild(s('text', { x: x, y: 119, 'text-anchor': 'middle', 'font-size': 11, 'font-weight': 700, fill: '#555', 'font-family': 'Inter, sans-serif', text: ((hourly.startHour + i) % 24) + 'u' }));
    });
    return svg;
  }

  function leftColumn(data) {
    var weather = data.weather;
    var children = [
      h('div', { text: data.time, style: 'font-size:104px;font-weight:300;line-height:1;letter-spacing:-5px;margin-left:-4px' })
    ];
    if (!weather) {
      children.push(h('div', { text: 'Weer niet beschikbaar', style: 'font-size:13px;font-weight:700;color:#555;margin-top:14px' }));
      return children;
    }
    children.push(
      h('div', { text: 'zon op ' + weather.sunrise + ' · onder ' + weather.sunset, style: 'font-size:13px;font-weight:700;color:#555;margin-top:6px' }),
      h('div', { style: 'border-top:2px solid #000;margin-top:14px;padding-top:12px;display:flex;align-items:center;gap:10px' }, [
        window.weatherIcon(weather.icon, 64),
        h('div', { text: weather.temp + '°', style: 'font-size:56px;font-weight:300;line-height:1;letter-spacing:-2px' }),
        h('div', { style: 'display:flex;flex-direction:column;gap:2px;margin-left:4px' }, [
          h('span', { text: weather.condition, style: 'font-size:15px;font-weight:800' }),
          h('span', { text: 'max ' + weather.max + '° · min ' + weather.min + '°', style: 'font-size:12px;font-weight:700;color:#555' })
        ])
      ]),
      h('div', { style: 'display:flex;gap:16px;margin-top:8px;font-size:13px;font-weight:700' }, [
        h('span', { text: 'wind ' + weather.windBft + ' Bft ' + weather.windDir }),
        h('span', { text: 'regen ' + fmt(weather.rainMm) + ' mm' }),
        h('span', { text: 'kans ' + weather.rainChance + '%', style: 'color:#555' })
      ]),
      h('div', { style: 'border-top:1.5px solid #000;margin-top:14px;padding-top:6px' }, [
        h('div', { text: 'Komende 12 uur', style: 'font-size:11px;font-weight:700;color:#555' }),
        hourlyChart(weather.hourly)
      ])
    );
    return children;
  }

  function eventRow(item) {
    return h('div', { style: 'display:flex;align-items:center;gap:8px;height:33px;border-bottom:1px dotted #aaa' }, [
      h('span', { style: 'width:82px;font-size:15px;font-weight:800;white-space:nowrap' }, [
        item.start,
        h('span', { text: '–' + item.end, style: 'font-size:11px;font-weight:700;color:#555' })
      ]),
      h('span', { style: 'width:14px;height:22px;border-radius:2px;box-sizing:border-box;' + KIND_MARK[item.kind] }),
      h('span', { text: item.title, style: 'flex:1;font-size:15px;font-weight:700;white-space:nowrap;overflow:hidden;text-overflow:ellipsis' }),
      h('span', { text: item.where, style: 'font-size:11px;font-weight:700;color:#555;white-space:nowrap' })
    ]);
  }

  function nowRow(time) {
    return h('div', { style: 'display:flex;align-items:center;gap:8px;height:18px;margin:4px 0' }, [
      h('span', { text: 'nu ' + time, style: 'background:#000;color:#fff;font-size:11px;font-weight:800;padding:0 6px;border-radius:3px;line-height:16px' }),
      h('span', { style: 'flex:1;border-top:2px solid #000' })
    ]);
  }

  function allDayRow(title) {
    return h('div', { style: 'display:flex;align-items:center;gap:8px;height:26px;border-bottom:1px dotted #aaa' }, [
      h('span', { text: 'hele dag', style: 'width:82px;font-size:11px;font-weight:700;color:#555' }),
      h('span', { style: 'width:14px;height:18px;box-sizing:border-box;border:1.5px solid #000;border-radius:2px;background:repeating-linear-gradient(135deg,#aaa 0 1.5px,#fff 1.5px 6px)' }),
      h('span', { text: title, style: 'font-size:14px;font-weight:700' })
    ]);
  }

  function agendaColumn(data) {
    var agenda = data.agenda;
    var box = h('div', { style: abs('left:320px;top:48px;width:464px;height:270px') });
    if (!agenda) {
      box.appendChild(h('div', { text: 'Afspraken niet beschikbaar', style: 'font-size:15px;font-weight:800' }));
      return box;
    }
    var summary = agenda.total === 0 ? 'geen afspraken vandaag' : agenda.total + ' vandaag · eerste om ' + agenda.firstStart;
    box.appendChild(h('div', { style: 'display:flex;justify-content:space-between;align-items:baseline;padding-bottom:6px;border-bottom:1.5px solid #000' }, [
      h('span', { text: 'Afspraken', style: 'font-size:15px;font-weight:800' }),
      h('span', { text: summary, style: 'font-size:11px;font-weight:700;color:#555' })
    ]));
    agenda.allDay.forEach(function (title) {
      box.appendChild(allDayRow(title));
    });
    agenda.items.forEach(function (item, index) {
      if (index === agenda.startedCount) {
        box.appendChild(nowRow(data.time));
      }
      box.appendChild(eventRow(item));
    });
    if (agenda.startedCount >= agenda.items.length) {
      box.appendChild(nowRow(data.time));
    }
    return box;
  }

  function routeBar(travel) {
    var total = Math.max(1, travel.minutes);
    var delayShare = Math.min(60, Math.max(10, Math.round(travel.delayMinutes / total * 100)));
    var dot = 'position:absolute;top:3px;width:16px;height:16px;border-radius:50%;';
    var ring = 'position:absolute;top:3px;width:16px;height:16px;box-sizing:border-box;border-radius:50%;border:3px solid #000;background:#fff;';
    var children = [
      h('div', { style: 'position:absolute;left:8px;right:8px;top:8px;height:6px;background:#000' })
    ];
    if (travel.delayMinutes >= 3) {
      children.push(h('div', { style: 'position:absolute;left:34%;width:' + delayShare + '%;top:4px;height:14px;box-sizing:border-box;border:2px solid #000;background:repeating-linear-gradient(45deg,#000 0 3px,#fff 3px 6px)' }));
    }
    children.push(
      h('div', { style: dot + 'left:0;background:#000' }),
      h('div', { style: dot + 'right:0;background:#000' }),
      h('div', { style: ring + 'left:22%' }),
      h('div', { style: ring + 'left:70%' })
    );
    return h('div', { style: 'position:relative;height:22px;margin-top:6px' }, children);
  }

  function travelBox(travel) {
    var middle = [];
    if (travel.alternativeMinutes !== null) {
      middle.push('alternatief ' + travel.alternativeMinutes + ' min');
    }
    if (travel.bufferMinutes > 0) {
      middle.push(travel.bufferMinutes + ' min speling');
    }
    return h('div', {
      style: abs('left:320px;top:330px;width:464px;height:138px;box-sizing:border-box;border:2px solid #000;border-radius:6px;padding:8px 12px')
    }, [
      h('div', { style: 'display:flex;justify-content:space-between;align-items:baseline' }, [
        h('span', { style: 'display:flex;align-items:center;gap:6px;font-size:13px;font-weight:800' }, [
          s('svg', {
            width: 22,
            height: 22,
            viewBox: '0 0 24 24',
            fill: 'none',
            stroke: '#000',
            'stroke-width': 2.2,
            'stroke-linecap': 'round',
            'stroke-linejoin': 'round',
            'aria-hidden': 'true'
          }, [s('path', { d: 'M4 15v-3l2.5-6h11l2.5 6v3zM4 12h16M6.5 18.5a1.5 1.5 0 1 0 3 0 1.5 1.5 0 1 0-3 0M14.5 18.5a1.5 1.5 0 1 0 3 0 1.5 1.5 0 1 0-3 0' })]),
          travel.label
        ]),
        h('span', { text: 'voor ' + travel.beforeTitle + ' ' + travel.beforeStart, style: 'font-size:11px;font-weight:700;color:#555;max-width:300px;white-space:nowrap;overflow:hidden;text-overflow:ellipsis' })
      ]),
      h('div', { style: 'display:flex;align-items:center;gap:12px;margin-top:2px' }, [
        h('span', { style: 'font-size:40px;font-weight:800;letter-spacing:-1px;line-height:1.1' }, [
          String(travel.minutes),
          h('span', { text: ' min', style: 'font-size:16px;font-weight:700' })
        ]),
        travel.delayMinutes >= 3 ? h('span', { text: '+' + travel.delayMinutes + ' min file', style: 'background:#000;color:#fff;font-size:12px;font-weight:800;padding:1px 7px;border-radius:4px' }) : null,
        h('div', { style: 'margin-left:auto;display:flex;gap:16px;text-align:right' }, [
          h('div', {}, [
            h('div', { text: 'Vertrek', style: 'font-size:11px;font-weight:700;color:#555' }),
            h('div', { text: travel.depart, style: 'font-size:20px;font-weight:800' })
          ]),
          h('div', {}, [
            h('div', { text: 'Aankomst', style: 'font-size:11px;font-weight:700;color:#555' }),
            h('div', { text: travel.arrive, style: 'font-size:20px;font-weight:800' })
          ])
        ])
      ]),
      routeBar(travel),
      h('div', { style: 'display:flex;justify-content:space-between;font-size:11px;font-weight:700;color:#555;margin-top:2px' }, [
        h('span', { text: 'Thuis' }),
        h('span', { text: middle.join(' · ') }),
        h('span', { text: 'Werk' })
      ])
    ]);
  }

  function render(data) {
    window.renderHeader(window.dom.byId('header'), {
      icon: 'agenda',
      heading: 'Vandaag',
      sub: data.dayLabel,
      meta: 'week ' + data.week,
      badge: ''
    });
    var content = window.dom.byId('content');
    window.dom.clear(content);
    content.appendChild(h('div', { style: abs('left:12px;top:46px;width:282px;height:426px;display:flex;flex-direction:column') }, leftColumn(data)));
    content.appendChild(h('div', { style: abs('left:306px;top:40px;width:2px;height:436px;background:#000') }));
    content.appendChild(agendaColumn(data));
    if (data.travel) {
      content.appendChild(travelBox(data.travel));
    }
  }

  function renderOffline() {
    window.renderHeader(window.dom.byId('header'), { icon: 'agenda', heading: 'Vandaag', sub: '', meta: '', badge: 'geen gegevens' });
    var content = window.dom.byId('content');
    window.dom.clear(content);
    content.appendChild(h('div', { class: 'offline', text: 'Overzicht niet beschikbaar' }));
  }

  var data = window.data;
  if (data && data.time && (data.weather || data.agenda)) {
    render(data);
  } else {
    renderOffline();
  }
})();
