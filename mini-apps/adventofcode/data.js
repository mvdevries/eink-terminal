var HOUR = 3600000;
var MINUTE = 60000;
var UNLOCK_UTC_HOUR = 5;
var TEXTS = {
  en: {
    weekdays: ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'],
    december: 'Dec',
    dayUnit: 'd',
    hourUnit: 'h',
    anonymous: 'anonymous ',
    allSolved: 'All puzzles solved',
    rankOf: function (rank, count) { return 'rank ' + rank + ' of ' + count; },
    dayOpens: function (day) { return 'Day ' + day + ' opens'; },
    lastOpen: 'Last puzzle is open',
    dayNotDone: function (day) { return 'day ' + day + ' not done yet'; },
    othersZero: function (count) { return '+ ' + count + ' others with 0 stars'; },
    others: function (count) { return '+ ' + count + ' others'; },
    privateBoard: function (count) { return 'private leaderboard · ' + count + ' players'; },
    finalStanding: function (year) { return 'final standing ' + year; },
    player: 'player',
    maxToday: function (stars) { return 'max today ' + stars + ' ★'; }
  },
  nl: {
    weekdays: ['zo', 'ma', 'di', 'wo', 'do', 'vr', 'za'],
    december: 'dec',
    dayUnit: 'd',
    hourUnit: 'u',
    anonymous: 'anoniem ',
    allSolved: 'Alle puzzels opgelost',
    rankOf: function (rank, count) { return 'plek ' + rank + ' van ' + count; },
    dayOpens: function (day) { return 'Dag ' + day + ' opent'; },
    lastOpen: 'Laatste puzzel is open',
    dayNotDone: function (day) { return 'dag ' + day + ' nog niet klaar'; },
    othersZero: function (count) { return '+ ' + count + ' anderen met 0 sterren'; },
    others: function (count) { return '+ ' + count + ' anderen'; },
    privateBoard: function (count) { return 'privé leaderboard · ' + count + ' spelers'; },
    finalStanding: function (year) { return 'eindstand ' + year; },
    player: 'speler',
    maxToday: function (stars) { return 'max vandaag ' + stars + ' ★'; }
  }
};

function textsFor(settings) {
  return settings && settings.locale === 'nl' ? TEXTS.nl : TEXTS.en;
}
var BOARD_ROWS = 10;

function pad(n) {
  return n < 10 ? '0' + n : '' + n;
}

function toInt(value, fallback) {
  var n = parseInt(value, 10);
  return isNaN(n) ? fallback : n;
}

function clock(date, offsetHours) {
  var shifted = new Date(date.getTime() + offsetHours * HOUR);
  return pad(shifted.getUTCHours()) + ':' + pad(shifted.getUTCMinutes());
}

function opensLabel(unlock, offsetHours, texts) {
  var shifted = new Date(unlock.getTime() + offsetHours * HOUR);
  return texts.weekdays[shifted.getUTCDay()] + ' ' + shifted.getUTCDate() + ' ' + texts.december + ' · ' + clock(unlock, offsetHours);
}

function countdown(milliseconds, texts) {
  var minutes = Math.max(0, Math.floor(milliseconds / MINUTE));
  var days = Math.floor(minutes / 1440);
  var hours = Math.floor((minutes % 1440) / 60);
  if (days > 0) {
    return days + texts.dayUnit + ' ' + hours + texts.hourUnit;
  }
  return hours + ':' + pad(minutes % 60);
}

function eventPhase(now, days) {
  var eastern = new Date(now.getTime() - UNLOCK_UTC_HOUR * HOUR);
  var year = eastern.getUTCFullYear();
  if (eastern.getUTCMonth() < 11) {
    return { year: year - 1, today: 0, pre: true, nextYear: year };
  }
  return { year: year, today: Math.min(eastern.getUTCDate(), days), pre: false, nextYear: year };
}

function fetchLeaderboard(ctx, year) {
  var url = 'https://adventofcode.com/' + year + '/leaderboard/private/view/'
    + encodeURIComponent(ctx.settings.leaderboardId) + '.json';
  return ctx.http.getJson(url, { headers: { Cookie: 'session=' + ctx.secrets.session } });
}

function starsOfDay(member, day) {
  var level = member.completion_day_level && member.completion_day_level[day];
  if (!level) {
    return 0;
  }
  return (level['1'] ? 1 : 0) + (level['2'] ? 1 : 0);
}

function sortedMembers(leaderboard, texts) {
  var members = Object.keys(leaderboard.members).map(function (id) {
    var member = leaderboard.members[id];
    return {
      id: String(member.id),
      name: member.name || texts.anonymous + member.id,
      stars: member.stars || 0,
      points: member.local_score || 0,
      raw: member
    };
  });
  members.sort(function (a, b) {
    return b.points - a.points || b.stars - a.stars;
  });
  return members;
}

function buildTiles(me, days, today, finished) {
  var tiles = [];
  var stars = 0;
  for (var day = 1; day <= days; day++) {
    var count = me ? starsOfDay(me.raw, day) : 0;
    stars += count;
    var state = 'done';
    if (day > today) {
      state = 'locked';
    } else if (count < 2) {
      state = !finished && day === today ? 'today' : 'partial';
    }
    tiles.push({ day: day, stars: count, state: state });
  }
  return { tiles: tiles, stars: stars };
}

function boardRows(members, meId) {
  var rows = members.map(function (member, index) {
    return { rank: index + 1, name: member.name, stars: member.stars, points: member.points, me: member.id === meId };
  });
  var shown = rows.slice(0, BOARD_ROWS);
  var mine = rows.filter(function (row) { return row.me; })[0];
  if (mine && mine.rank > BOARD_ROWS) {
    shown[BOARD_ROWS - 1] = mine;
  }
  return { shown: shown, hidden: rows.length - shown.length, hiddenAllZero: rows.slice(shown.length).every(function (row) { return row.stars === 0; }) };
}

function nextUnlock(phase, today) {
  var day = phase.pre ? 1 : today + 1;
  return new Date(Date.UTC(phase.nextYear, 11, day, UNLOCK_UTC_HOUR, 0, 0));
}

function buildBox(texts, phase, now, stats, rank, count, days, offsetHours) {
  var allDone = !phase.pre && stats.stars === days * 2;
  if (allDone) {
    return { label: texts.allSolved, text: texts.rankOf(rank, count), big: stats.stars + '/' + days * 2, inverted: true };
  }
  if (phase.pre || phase.today < days) {
    var unlock = nextUnlock(phase, phase.today);
    var next = phase.pre ? 1 : phase.today + 1;
    return { label: texts.dayOpens(next), text: opensLabel(unlock, offsetHours, texts), big: countdown(unlock.getTime() - now.getTime(), texts), inverted: false };
  }
  return { label: texts.lastOpen, text: texts.dayNotDone(days), big: stats.stars + '/' + days * 2, inverted: false };
}

function isBlank(value) {
  return value === undefined || value === null || String(value).trim() === '';
}

function isSetUp(ctx) {
  return !isBlank(ctx.settings.leaderboardId) && !isBlank(ctx.secrets.session);
}

function data(ctx) {
  if (!isSetUp(ctx)) {
    return { notSetUp: true };
  }
  var texts = textsFor(ctx.settings);
  var days = toInt(ctx.settings.days, 12);
  var offsetHours = toInt(ctx.settings.utcOffsetHours, 0);
  var now = new Date();
  var phase = eventPhase(now, days);
  var leaderboard = fetchLeaderboard(ctx, phase.year);
  var members = sortedMembers(leaderboard, texts);
  var meId = String(ctx.settings.memberId);
  var meIndex = members.findIndex(function (member) { return member.id === meId; });
  var me = meIndex >= 0 ? members[meIndex] : null;
  var allDone = !phase.pre && me !== null && me.stars === days * 2;
  var finished = allDone || phase.pre;
  var tileResult = buildTiles(me, days, phase.pre ? days : phase.today, finished);
  var board = boardRows(members, meId);
  var total = days * 2;
  var available = phase.pre ? total : Math.min(total, phase.today * 2);
  var stats = { stars: tileResult.stars };
  var box = buildBox(texts, phase, now, stats, meIndex + 1, members.length, days, offsetHours);
  var finalBoard = phase.pre || allDone;
  var hiddenText = board.hidden > 0
    ? (board.hiddenAllZero ? texts.othersZero(board.hidden) : texts.others(board.hidden))
    : '';
  return {
    year: phase.year,
    updatedLabel: texts.privateBoard(members.length),
    mode: phase.pre ? 'pre' : allDone ? 'done' : 'running',
    tiles: tileResult.tiles,
    mine: tileResult.stars,
    available: available,
    total: total,
    rank: me ? meIndex + 1 : null,
    playerCount: members.length,
    points: me ? me.points : 0,
    boardTitle: finalBoard ? texts.finalStanding(phase.year) : texts.player,
    maxStars: phase.pre || allDone ? total : Math.max(1, phase.today * 2),
    box: box,
    footLeft: hiddenText,
    footRight: finalBoard ? '' : texts.maxToday(available),
    board: board.shown
  };
}
