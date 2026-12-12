(function () {
  var cloudHigh = 'M7 13.5h10a4 4 0 0 0 0-8 6 6 0 0 0-11.5 1.5A3.3 3.3 0 0 0 7 13.5z';
  var cloudFull = 'M7 19h10.5a4.5 4.5 0 0 0 .4-9A6.5 6.5 0 0 0 5.6 11.6 3.8 3.8 0 0 0 7 19z';

  var paths = {
    zon: ['M12 7.5a4.5 4.5 0 1 0 0 9 4.5 4.5 0 1 0 0-9zM12 1.5V4M12 20v2.5M1.5 12H4M20 12h2.5M4.6 4.6l1.8 1.8M17.6 17.6l1.8 1.8M4.6 19.4l1.8-1.8M17.6 6.4l1.8-1.8', ''],
    nacht: ['M20 14.5A8.5 8.5 0 1 1 9.5 4a7 7 0 0 0 10.5 10.5z', 'M17.5 3.5l.6 1.4 1.4.6-1.4.6-.6 1.4-.6-1.4-1.4-.6 1.4-.6z'],
    halfbewolkt: ['M8 3v1.5M3 5.5l1 1M1.5 10.5H3M13 5.5l-1 1M5.3 10a3.2 3.2 0 0 1 5.6-2.4M9 20h8.5a4 4 0 0 0 0-8 5.5 5.5 0 0 0-10.3 1.9A3 3 0 0 0 9 20z', ''],
    bewolkt: [cloudFull + 'M15.5 7.2A4.5 4.5 0 0 1 22 10.5', ''],
    mist: ['M3 7h18M5 11h14M3 15h18M6 19h12', ''],
    motregen: [cloudHigh + 'M8 17.5v.1M12 17.5v.1M16 17.5v.1M10 21v.1M14 21v.1', ''],
    regen: [cloudHigh + 'M8.5 16.5 7 21M12.5 16.5 11 21M16.5 16.5 15 21', ''],
    buien: ['M6 2.5V4M2.2 5.2l1 1M1 9.5h1.5M9.8 5.2l-1 1M4 9.2a2.6 2.6 0 0 1 4.4-2.1M9 15h8.5a3.5 3.5 0 0 0 0-7 5 5 0 0 0-9.3 1.7A2.7 2.7 0 0 0 9 15zM10.5 18 9.5 21M14.5 18l-1 3', ''],
    onweer: [cloudHigh, 'M13.5 14.5 9 19.5h3l-1.5 4 5-5.5h-3l1.5-3.5z'],
    sneeuw: [cloudHigh + 'M8 16.5v4M6.3 17.5l3.4 2M6.3 19.5l3.4-2M16 16.5v4M14.3 17.5l3.4 2M14.3 19.5l3.4-2', ''],
    'natte-sneeuw': [cloudHigh + 'M8.5 16.5 7 21M16 16.5v4M14.3 17.5l3.4 2M14.3 19.5l3.4-2', ''],
    hagel: [cloudHigh, 'M8 16.5a1.3 1.3 0 1 0 0 2.6 1.3 1.3 0 1 0 0-2.6zM12 19a1.3 1.3 0 1 0 0 2.6 1.3 1.3 0 1 0 0-2.6zM16 16.5a1.3 1.3 0 1 0 0 2.6 1.3 1.3 0 1 0 0-2.6z'],
    ijzel: [cloudHigh + 'M8.5 15.5 7.5 18.5M12.5 15.5l-1 3M16.5 15.5l-1 3M3 21.5h18M6 21.5l-1.5 1.5M12 21.5l-1.5 1.5M18 21.5l-1.5 1.5', ''],
    vorst: ['M12 2v20M3.3 7l17.4 10M3.3 17l17.4-10M9.5 3.8 12 6.3l2.5-2.5M9.5 20.2 12 17.7l2.5 2.5M3.6 10.2l3.4-.9-.9-3.4M20.4 13.8l-3.4.9.9 3.4M3.6 13.8l3.4.9-.9 3.4M20.4 10.2l-3.4-.9.9-3.4', ''],
    wind: ['M3 8h10a3 3 0 1 0-3-3M3 12h15a3 3 0 1 1-3 3M3 16h7a2.5 2.5 0 1 1-2.5 2.5', ''],
    storm: [cloudHigh + 'M3 17h11a2 2 0 1 0-2-2M5 20.5h14', ''],
    hitte: ['M9 6.5a3.5 3.5 0 1 0 0 7 3.5 3.5 0 1 0 0-7zM9 1.5V3M9 17v1.5M1.5 10H3M15 10h.5M3.7 4.7l1 1M13.3 15.3l-1-1M3.7 15.3l1-1M13.3 4.7l-1 1M17 13.5V4.5a1.5 1.5 0 0 1 3 0v9a3 3 0 1 1-3 0zM18.5 15v-6M2 21.5c1.5-1 3-1 4.5 0s3 1 4.5 0', '']
  };

  window.weatherIcon = function (kind, size) {
    var pair = paths[kind] || paths.halfbewolkt;
    var strokeWidth = size <= 28 ? 2.3 : size <= 48 ? 2 : 1.7;
    return window.dom.s('svg', {
      width: size,
      height: size,
      viewBox: '0 0 24 24',
      fill: 'none',
      stroke: '#000',
      'stroke-width': strokeWidth,
      'stroke-linecap': 'round',
      'stroke-linejoin': 'round',
      'aria-hidden': 'true',
      style: 'display:block;flex:none'
    }, [
      window.dom.s('path', { d: pair[0] }),
      window.dom.s('path', { d: pair[1] || 'M0 0', fill: '#000', stroke: 'none' })
    ]);
  };
})();
