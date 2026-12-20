(function () {
  var h = window.dom.h;
  var s = window.dom.s;

  var TEXTS = {
    en: {
      emptyTitle: 'Nothing in the queue',
      receivedToday: 'received today ',
      ratio: 'ratio ',
      noConnection: 'no connection',
      unreachable: 'Transmission not reachable',
      checkSettings: 'Check the address and the login in the app settings'
    },
    nl: {
      emptyTitle: 'Niets in de wachtrij',
      receivedToday: 'vandaag binnen ',
      ratio: 'ratio ',
      noConnection: 'geen verbinding',
      unreachable: 'Transmission niet bereikbaar',
      checkSettings: 'Controleer het adres en de inlog in de app-instellingen'
    }
  };
  var TEXT = window.settings && window.settings.locale === 'nl' ? TEXTS.nl : TEXTS.en;

  function header(data) {
    window.renderHeader(window.dom.byId('header'), {
      icon: 'download',
      heading: 'Downloads',
      sub: 'Transmission',
      meta: data.meta || '',
      badge: data.badge || ''
    });
  }

  function speeds(data) {
    return h('div', { class: 'speeds' }, [
      h('span', { class: 'speed-pair' }, [
        h('span', { text: '↓ ' + data.down }),
        h('span', { text: '↑ ' + data.up })
      ]),
      h('span', { class: 'summary', text: data.summary })
    ]);
  }

  function row(item, index) {
    return h('div', { class: 'row' }, [
      h('div', { class: 'row-head' }, [
        h('span', { class: 'name', text: item.name }),
        h('span', { class: 'percent', text: item.percent + '%' })
      ]),
      h('div', { class: 'bar' }, [
        h('div', { class: index === 0 ? 'bar-fill lead' : 'bar-fill', style: 'width:' + item.percent + '%' })
      ]),
      h('div', { class: 'row-foot' }, [
        h('span', { text: item.size }),
        h('span', { class: 'rates', text: '↓ ' + item.down + ' · ↑ ' + item.up + ' · ' + item.eta })
      ])
    ]);
  }

  function rows(data) {
    return h('div', { class: data.layout === 'double' ? 'rows double' : 'rows single' }, data.rows.map(row));
  }

  function checkIcon() {
    return s('svg', { width: 96, height: 96, viewBox: '0 0 24 24', fill: 'none', stroke: '#000', 'stroke-width': 1.6, 'stroke-linecap': 'round', 'stroke-linejoin': 'round', 'aria-hidden': 'true' }, [
      s('circle', { cx: 12, cy: 12, r: 10 }),
      s('path', { d: 'M7.5 12.5l3 3 6-7' })
    ]);
  }

  function stat(parts) {
    return h('span', { class: 'empty-stat' }, parts.map(function (part) {
      return part.bold ? h('b', { text: part.text }) : part.text;
    }));
  }

  function empty(data) {
    return h('div', { class: 'empty' }, [
      checkIcon(),
      h('div', { class: 'empty-title', text: TEXT.emptyTitle }),
      h('div', { class: 'empty-note', text: data.emptyNote }),
      h('div', { class: 'empty-stats' }, [
        stat([{ text: TEXT.receivedToday }, { text: data.today.received, bold: true }]),
        stat([{ text: data.today.finished }]),
        stat([{ text: TEXT.ratio }, { text: data.today.ratio, bold: true }])
      ])
    ]);
  }

  function offline() {
    window.renderHeader(window.dom.byId('header'), { icon: 'download', heading: 'Downloads', sub: 'Transmission', meta: '', badge: TEXT.noConnection });
    return h('div', { class: 'offline' }, [
      h('div', { class: 'offline-title', text: TEXT.unreachable }),
      h('div', { class: 'offline-note', text: TEXT.checkSettings })
    ]);
  }

  function render(data) {
    var content = window.dom.byId('content');
    window.dom.clear(content);
    if (!data || !data.rows) {
      content.appendChild(offline());
      return;
    }
    header(data);
    content.appendChild(speeds(data));
    content.appendChild(data.rows.length > 0 ? rows(data) : empty(data));
  }

  render(window.data);
})();
