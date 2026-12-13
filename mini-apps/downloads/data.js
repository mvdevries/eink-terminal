var HOUR = 3600000;
var DAY = 86400000;
var SINGLE_COLUMN_LIMIT = 5;
var DOUBLE_COLUMN_LIMIT = 12;
var STATUS_STOPPED = 0;
var STATUS_CHECK_WAIT = 1;
var STATUS_CHECKING = 2;
var STATUS_DOWNLOAD_WAIT = 3;
var STATUS_DOWNLOADING = 4;
var SESSION_HEADER = 'X-Transmission-Session-Id';
var TORRENT_FIELDS = ['id', 'name', 'status', 'error', 'percentDone', 'rateDownload', 'rateUpload', 'eta', 'sizeWhenDone', 'leftUntilDone', 'doneDate'];
var BASE64 = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789+/';

function pad(number) {
  return (number < 10 ? '0' : '') + number;
}

function lastSunday(year, month) {
  var last = new Date(Date.UTC(year, month + 1, 0));
  return last.getUTCDate() - last.getUTCDay();
}

function inEuropeanSummerTime(utcMs) {
  var year = new Date(utcMs).getUTCFullYear();
  var start = Date.UTC(year, 2, lastSunday(year, 2), 1);
  var end = Date.UTC(year, 9, lastSunday(year, 9), 1);
  return utcMs >= start && utcMs < end;
}

function createClock(settings) {
  var base = parseFloat(settings.utcOffsetHours);
  var standard = isNaN(base) ? 1 : base;
  var summerTime = settings.summerTime !== false;
  return function offsetAt(utcMs) {
    return (standard + (summerTime && inEuropeanSummerTime(utcMs) ? 1 : 0)) * HOUR;
  };
}

function wallClock(utcMs, offsetAt) {
  var wall = new Date(utcMs + offsetAt(utcMs));
  return pad(wall.getUTCHours()) + ':' + pad(wall.getUTCMinutes());
}

function startOfWallDay(utcMs, offsetAt) {
  var wall = utcMs + offsetAt(utcMs);
  return wall - (wall % DAY) - offsetAt(utcMs);
}

function utf8Bytes(text) {
  var bytes = [];
  for (var i = 0; i < text.length; i++) {
    var code = text.charCodeAt(i);
    if (code < 0x80) {
      bytes.push(code);
    } else if (code < 0x800) {
      bytes.push(0xc0 | (code >> 6), 0x80 | (code & 63));
    } else {
      bytes.push(0xe0 | (code >> 12), 0x80 | ((code >> 6) & 63), 0x80 | (code & 63));
    }
  }
  return bytes;
}

function base64(text) {
  var bytes = utf8Bytes(text);
  var out = '';
  for (var i = 0; i < bytes.length; i += 3) {
    var chunk = (bytes[i] << 16) | ((bytes[i + 1] || 0) << 8) | (bytes[i + 2] || 0);
    out += BASE64.charAt((chunk >> 18) & 63) + BASE64.charAt((chunk >> 12) & 63);
    out += i + 1 < bytes.length ? BASE64.charAt((chunk >> 6) & 63) : '=';
    out += i + 2 < bytes.length ? BASE64.charAt(chunk & 63) : '=';
  }
  return out;
}

function rpcUrl(value) {
  var text = String(value || '').trim().replace(/\/+$/, '');
  if (!text) {
    throw new Error('Transmission address is not set');
  }
  var withScheme = /^https?:\/\//i.test(text) ? text : 'http://' + text;
  return /^https?:\/\/[^\/]+$/i.test(withScheme) ? withScheme + '/transmission/rpc' : withScheme;
}

function baseHeaders(secrets) {
  var headers = { 'Content-Type': 'application/json' };
  if (secrets.username || secrets.password) {
    headers.Authorization = 'Basic ' + base64(String(secrets.username || '') + ':' + String(secrets.password || ''));
  }
  return headers;
}

function createRpc(ctx) {
  var url = rpcUrl(ctx.settings.rpcUrl);
  var headers = baseHeaders(ctx.secrets || {});
  function send(method, args) {
    return ctx.http.request({ method: 'POST', url: url, headers: headers, body: { method: method, arguments: args || {} } });
  }
  return function call(method, args) {
    var response = send(method, args);
    if (response.status === 409) {
      headers[SESSION_HEADER] = response.headers[SESSION_HEADER.toLowerCase()] || '';
      response = send(method, args);
    }
    if (response.status === 401 || response.status === 403) {
      throw new Error('Transmission rejected the login');
    }
    if (response.status < 200 || response.status >= 300) {
      throw new Error('Transmission answered with status ' + response.status);
    }
    var parsed = JSON.parse(response.body);
    if (parsed.result !== 'success') {
      throw new Error('Transmission error: ' + parsed.result);
    }
    return parsed.arguments || {};
  };
}

function decimal(value, digits) {
  return value.toFixed(digits).replace('.', ',');
}

function bytesLabel(bytes) {
  if (bytes >= 1e12) {
    return decimal(bytes / 1e12, 1) + ' TB';
  }
  if (bytes >= 1e9) {
    return decimal(bytes / 1e9, bytes >= 1e10 ? 0 : 1) + ' GB';
  }
  if (bytes >= 1e6) {
    return Math.round(bytes / 1e6) + ' MB';
  }
  if (bytes >= 1e3) {
    return Math.round(bytes / 1e3) + ' kB';
  }
  return Math.round(bytes) + ' B';
}

function speedLabel(bytesPerSecond) {
  if (bytesPerSecond >= 1e6) {
    return decimal(bytesPerSecond / 1e6, 1) + ' MB/s';
  }
  if (bytesPerSecond >= 1e3) {
    return Math.round(bytesPerSecond / 1e3) + ' kB/s';
  }
  return Math.round(bytesPerSecond) + ' B/s';
}

function etaLabel(seconds) {
  if (seconds < 0) {
    return 'onbekend';
  }
  var minutes = Math.round(seconds / 60);
  if (minutes < 1) {
    return 'nog < 1 min';
  }
  if (minutes < 60) {
    return 'nog ' + minutes + ' min';
  }
  var hours = Math.floor(minutes / 60);
  if (hours >= 100) {
    return 'nog ' + Math.round(hours / 24) + ' dagen';
  }
  return 'nog ' + hours + ' u ' + (minutes % 60) + ' min';
}

function isIncomplete(torrent) {
  return torrent.leftUntilDone > 0 || torrent.percentDone < 1;
}

function phaseOf(torrent) {
  if (torrent.status === STATUS_DOWNLOADING || torrent.status === STATUS_CHECKING) {
    return 'active';
  }
  if (torrent.status === STATUS_DOWNLOAD_WAIT || torrent.status === STATUS_CHECK_WAIT) {
    return 'waiting';
  }
  return torrent.status === STATUS_STOPPED ? 'paused' : 'active';
}

var PHASE_ORDER = { active: 0, waiting: 1, paused: 2 };

function sortKey(torrent) {
  return torrent.eta < 0 ? Number.MAX_VALUE : torrent.eta;
}

function compareTorrents(a, b) {
  var byPhase = PHASE_ORDER[phaseOf(a)] - PHASE_ORDER[phaseOf(b)];
  return byPhase !== 0 ? byPhase : sortKey(a) - sortKey(b);
}

function stateLabel(torrent) {
  var phase = phaseOf(torrent);
  if (torrent.error) {
    return 'fout';
  }
  if (phase === 'waiting') {
    return 'wacht';
  }
  if (phase === 'paused') {
    return 'gepauzeerd';
  }
  return torrent.status === STATUS_CHECKING ? 'controleren' : etaLabel(torrent.eta);
}

function toRow(torrent) {
  var total = torrent.sizeWhenDone || 0;
  var done = Math.max(0, total - (torrent.leftUntilDone || 0));
  return {
    name: String(torrent.name || ''),
    percent: Math.floor((torrent.percentDone || 0) * 100),
    size: bytesLabel(done) + ' van ' + bytesLabel(total),
    down: speedLabel(torrent.rateDownload || 0),
    up: speedLabel(torrent.rateUpload || 0),
    eta: stateLabel(torrent)
  };
}

function count(list, phase) {
  return list.filter(function (torrent) { return phaseOf(torrent) === phase; }).length;
}

function summaryLabel(queue, hidden) {
  var parts = [count(queue, 'active') + ' actief'];
  var waiting = count(queue, 'waiting');
  var paused = count(queue, 'paused');
  if (waiting > 0) {
    parts.push(waiting + ' wachten');
  }
  if (paused > 0) {
    parts.push(paused + ' gepauzeerd');
  }
  if (hidden > 0) {
    parts.push('+ ' + hidden + ' meer');
  }
  return queue.length === 0 ? 'geen actieve torrents' : parts.join(' · ');
}

function errorBadge(torrents) {
  var failing = torrents.filter(function (torrent) { return torrent.error; }).length;
  return failing === 0 ? '' : failing + (failing === 1 ? ' fout' : ' fouten');
}

function todayStats(torrents, stats, now, offsetAt) {
  var midnight = startOfWallDay(now, offsetAt) / 1000;
  var finished = torrents.filter(function (torrent) { return !isIncomplete(torrent) && torrent.doneDate >= midnight; });
  var received = 0;
  var last = 0;
  finished.forEach(function (torrent) {
    received += torrent.sizeWhenDone || 0;
    last = Math.max(last, torrent.doneDate);
  });
  var cumulative = stats.cumulativeStats || {};
  var ratio = cumulative.downloadedBytes > 0 ? cumulative.uploadedBytes / cumulative.downloadedBytes : 0;
  return {
    received: bytesLabel(received),
    finished: finished.length + ' klaar' + (last > 0 ? ' · laatst ' + wallClock(last * 1000, offsetAt) : ''),
    ratio: decimal(ratio, 2)
  };
}

function data(ctx) {
  var call = createRpc(ctx);
  var offsetAt = createClock(ctx.settings || {});
  var now = Date.now();
  var torrents = call('torrent-get', { fields: TORRENT_FIELDS }).torrents || [];
  var stats = call('session-stats');
  var queue = torrents.filter(isIncomplete).sort(compareTorrents);
  var limit = queue.length > SINGLE_COLUMN_LIMIT ? DOUBLE_COLUMN_LIMIT : SINGLE_COLUMN_LIMIT;
  var shown = queue.slice(0, limit);
  var seeding = torrents.length - queue.length;
  return {
    skip: queue.length === 0,
    meta: 'bijgewerkt ' + wallClock(now, offsetAt),
    badge: errorBadge(torrents),
    down: speedLabel(stats.downloadSpeed || 0),
    up: speedLabel(stats.uploadSpeed || 0),
    summary: summaryLabel(queue, queue.length - shown.length),
    layout: queue.length > SINGLE_COLUMN_LIMIT ? 'double' : 'single',
    rows: shown.map(toRow),
    emptyNote: seeding > 0 ? 'Alle downloads zijn klaar en worden geseed' : 'Er staan geen torrents in Transmission',
    today: todayStats(torrents, stats, now, offsetAt)
  };
}
