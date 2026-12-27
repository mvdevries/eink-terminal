(function () {
  var SVG = 'http://www.w3.org/2000/svg';
  var STAR_HEADER = 'M12 2.5l2.8 6 6.6.7-4.9 4.4 1.4 6.5L12 16.8l-5.9 3.3 1.4-6.5L2.6 9.2l6.6-.7z';
  var STAR_TILE = 'M12 2l2.9 6.3 6.9.7-5.2 4.6 1.5 6.8L12 16.9 5.9 20.4l1.5-6.8L2.2 9l6.9-.7z';
  var LOCK_BODY = { x: 5, y: 11, width: 14, height: 10, rx: 2 };
  var LOCK_SHACKLE = 'M8 11V8a4 4 0 0 1 8 0v3';
  var TEXTS = {
    en: {
      yourStars: 'Your stars',
      rank: 'Rank',
      points: 'Points',
      starsTotal: function (mine, total) { return mine + ' of ' + total + ' stars in total'; },
      stillOpen: function (count) { return 'still open: ' + count; },
      notStarted: 'not started yet',
      nothingOpen: 'nothing open',
      stars: 'stars',
      pointsShort: 'pts',
      noData: 'no data',
      notSetUp: 'Enter your leaderboard and session cookie',
      unavailable: 'Leaderboard not available'
    },
    nl: {
      yourStars: 'Jouw sterren',
      rank: 'Plek',
      points: 'Punten',
      starsTotal: function (mine, total) { return mine + ' van ' + total + ' sterren totaal'; },
      stillOpen: function (count) { return 'nog open: ' + count; },
      notStarted: 'nog niet begonnen',
      nothingOpen: 'niets open',
      stars: 'sterren',
      pointsShort: 'pnt',
      noData: 'geen gegevens',
      notSetUp: 'Vul je leaderboard en sessiecookie in',
      unavailable: 'Leaderboard niet beschikbaar'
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

  function percent(value, total) {
    return total > 0 ? Math.max(0, Math.min(100, value / total * 100)) : 0;
  }

  function headerTitle(heading) {
    var title = el('div', 'header-title');
    var icon = svg('svg', { width: 26, height: 26, viewBox: '0 0 24 24', fill: '#000', stroke: '#000', 'stroke-width': 2.2, 'stroke-linecap': 'round', 'stroke-linejoin': 'round', 'aria-hidden': 'true' });
    icon.appendChild(svg('path', { d: STAR_HEADER }));
    title.appendChild(icon);
    title.appendChild(el('h1', null, heading));
    return title;
  }

  function headerWithoutData() {
    var bar = el('div', 'header');
    bar.appendChild(headerTitle('Advent of Code'));
    bar.appendChild(el('span', 'badge', TEXT.noData));
    return bar;
  }

  function header(data) {
    var bar = el('div', 'header');
    var title = headerTitle('Advent of Code ' + data.year);
    bar.appendChild(title);
    bar.appendChild(el('span', 'meta', data.updatedLabel));
    return bar;
  }

  function labelled(label, value, suffix) {
    var block = el('div');
    block.appendChild(el('div', 'label', label));
    var number = el('div', 'number', value);
    if (suffix) {
      number.appendChild(el('small', null, suffix));
    }
    block.appendChild(number);
    return block;
  }

  function mineTop(data) {
    var top = el('div', 'mine-top');
    var stars = el('div');
    stars.appendChild(el('div', 'label', TEXT.yourStars));
    var line = el('div', 'stars-line');
    line.appendChild(el('span', 'stars-count', String(data.mine)));
    line.appendChild(el('span', 'stars-of', '/ ' + data.available));
    stars.appendChild(line);
    var numbers = el('div', 'numbers');
    numbers.appendChild(labelled(TEXT.rank, data.rank === null ? '–' : String(data.rank), '/' + data.playerCount));
    numbers.appendChild(labelled(TEXT.points, String(data.points)));
    top.appendChild(stars);
    top.appendChild(numbers);
    return top;
  }

  function progress(data) {
    var bar = el('div', 'progress');
    var done = el('div', 'progress-done');
    done.style.width = percent(data.mine, data.total) + '%';
    var open = el('div', 'progress-open');
    open.style.width = percent(data.available - data.mine, data.total) + '%';
    bar.appendChild(done);
    bar.appendChild(open);
    var openCount = data.available - data.mine;
    var text = el('div', 'progress-text');
    text.appendChild(el('span', null, TEXT.starsTotal(data.mine, data.total)));
    text.appendChild(el('span', null, openCount > 0 ? TEXT.stillOpen(openCount) : data.available === 0 ? TEXT.notStarted : TEXT.nothingOpen));
    var wrapper = el('div');
    wrapper.appendChild(bar);
    wrapper.appendChild(text);
    return wrapper;
  }

  function star(filled, color) {
    var node = svg('svg', { width: 15, height: 15, viewBox: '0 0 24 24', 'aria-hidden': 'true' });
    node.appendChild(svg('path', { d: STAR_TILE, fill: filled ? color : 'none', stroke: color, 'stroke-width': 2 }));
    return node;
  }

  function lock() {
    var node = svg('svg', { width: 16, height: 16, viewBox: '0 0 24 24', fill: 'none', stroke: '#555', 'stroke-width': 2.4, 'aria-hidden': 'true' });
    node.appendChild(svg('rect', LOCK_BODY));
    node.appendChild(svg('path', { d: LOCK_SHACKLE }));
    return node;
  }

  function tile(item) {
    var node = el('div', 'tile ' + item.state);
    node.appendChild(el('span', 'tile-day', String(item.day)));
    if (item.state === 'locked') {
      node.appendChild(lock());
      return node;
    }
    var color = item.state === 'done' ? '#fff' : '#000';
    var stars = el('div', 'tile-stars');
    stars.appendChild(star(item.stars >= 1, color));
    stars.appendChild(star(item.stars >= 2, color));
    node.appendChild(stars);
    return node;
  }

  function tiles(data) {
    var grid = el('div', 'tiles');
    data.tiles.forEach(function (item) { grid.appendChild(tile(item)); });
    return grid;
  }

  function nextBox(box) {
    var node = el('div', box.inverted ? 'next inverted' : 'next');
    var text = el('div');
    text.appendChild(el('div', 'next-label', box.label));
    text.appendChild(el('div', 'next-text', box.text));
    node.appendChild(text);
    node.appendChild(el('div', 'next-big', box.big));
    return node;
  }

  function minePanel(data) {
    var panel = el('div', 'mine-panel');
    panel.appendChild(mineTop(data));
    panel.appendChild(progress(data));
    panel.appendChild(tiles(data));
    panel.appendChild(nextBox(data.box));
    return panel;
  }

  function boardHead(title) {
    var head = el('div', 'board-head');
    head.appendChild(el('span', 'col-rank', '#'));
    head.appendChild(el('span', 'col-name', title));
    head.appendChild(el('span', 'col-track', TEXT.stars));
    head.appendChild(el('span', 'col-stars', '★'));
    head.appendChild(el('span', 'col-points', TEXT.pointsShort));
    return head;
  }

  function boardRow(player, maxStars) {
    var row = el('div', player.me ? 'row me' : 'row');
    row.appendChild(el('span', 'col-rank', String(player.rank)));
    row.appendChild(el('span', 'col-name', player.name));
    var track = el('span', 'col-track track');
    var bar = el('span', 'bar');
    bar.style.width = Math.round(percent(player.stars, maxStars)) + '%';
    track.appendChild(bar);
    row.appendChild(track);
    row.appendChild(el('span', 'col-stars', String(player.stars)));
    row.appendChild(el('span', 'col-points', String(player.points)));
    return row;
  }

  function board(data) {
    var panel = el('div', 'board');
    panel.appendChild(boardHead(data.boardTitle));
    data.board.forEach(function (player) { panel.appendChild(boardRow(player, data.maxStars)); });
    var foot = el('div', 'board-foot');
    foot.appendChild(el('span', null, data.footLeft));
    foot.appendChild(el('span', null, data.footRight));
    panel.appendChild(foot);
    return panel;
  }

  function render(data, root) {
    root.appendChild(header(data));
    root.appendChild(minePanel(data));
    root.appendChild(el('div', 'divider'));
    root.appendChild(board(data));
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

  function isUsableTile(item) {
    return hasNumbers(item, ['day', 'stars']) && hasTexts(item, ['state']);
  }

  function isUsablePlayer(player) {
    return hasNumbers(player, ['rank', 'stars', 'points']) && hasTexts(player, ['name']);
  }

  function isUsable(data) {
    return hasNumbers(data, ['year', 'mine', 'available', 'total', 'playerCount', 'points', 'maxStars'])
      && (data.rank === null || typeof data.rank === 'number')
      && hasTexts(data, ['updatedLabel', 'boardTitle', 'footLeft', 'footRight'])
      && isListOf(data.tiles, isUsableTile)
      && isListOf(data.board, isUsablePlayer)
      && hasTexts(data.box, ['label', 'text', 'big']);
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
