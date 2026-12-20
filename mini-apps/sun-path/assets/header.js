(function () {
  var icons = {
    agenda: 'M4 6h16a1 1 0 0 1 1 1v13a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1V7a1 1 0 0 1 1-1zM3 11h18M8 3v4M16 3v4',
    weer: 'M8 4v1M3.5 6.5l.7.7M2 11h1M12.5 6.5l-.7.7M5.5 10a3 3 0 0 1 5-2M9 19h8a3.5 3.5 0 0 0 0-7 5 5 0 0 0-9.4 1.6A2.8 2.8 0 0 0 9 19z',
    download: 'M12 3v12M7 10.5l5 5 5-5M4 20h16',
    sun: 'M12 7a5 5 0 1 0 0 10 5 5 0 0 0 0-10zM12 1.5v3M12 19.5v3M4.2 4.2l2.1 2.1M17.7 17.7l2.1 2.1M1.5 12h3M19.5 12h3M4.2 19.8l2.1-2.1M17.7 6.3l2.1-2.1'
  };

  window.renderHeader = function (target, options) {
    var h = window.dom.h;
    var s = window.dom.s;
    window.dom.clear(target);
    target.appendChild(h('div', {
      style: 'width:796px;height:40px;box-sizing:border-box;padding:0 12px;display:flex;align-items:center;justify-content:space-between;border-bottom:3px solid #000;background:#fff;color:#000'
    }, [
      h('div', { style: 'display:flex;align-items:center;gap:10px;min-width:0' }, [
        s('svg', {
          width: 26,
          height: 26,
          viewBox: '0 0 24 24',
          fill: 'none',
          stroke: '#000',
          'stroke-width': 2.2,
          'stroke-linecap': 'round',
          'stroke-linejoin': 'round',
          'aria-hidden': 'true'
        }, [s('path', { d: icons[options.icon] || icons.agenda })]),
        h('h1', { text: options.heading, style: 'margin:0;font-size:22px;font-weight:800;letter-spacing:-0.3px;white-space:nowrap' }),
        options.sub ? h('span', { text: options.sub, style: 'font-size:14px;font-weight:600;color:#555;white-space:nowrap' }) : null
      ]),
      h('div', { style: 'display:flex;align-items:center;gap:8px' }, [
        options.meta ? h('span', { text: options.meta, style: 'font-size:13px;font-weight:600;color:#555;white-space:nowrap' }) : null,
        options.badge ? h('span', { text: options.badge, style: 'background:#000;color:#fff;font-size:13px;font-weight:700;padding:3px 8px;border-radius:4px;white-space:nowrap' }) : null
      ])
    ]));
  };
})();
