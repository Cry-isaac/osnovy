(function () {
  var QUEUES = [
    { key: "theory", cls: "theory", title: "Теория и код", sub: "Вопросы по теории и показ кода" },
    { key: "practice", cls: "practice", title: "Практика", sub: "Практическое задание" }
  ];

  var state = {
    backend: null, ownerKey: null, isAdmin: false,
    data: { theory: [], practice: [] },
    ready: { theory: false, practice: false },
    busy: {}, doneOpen: {}
  };

  var lanesEl = document.getElementById("lanes");
  var nameEl = document.getElementById("name");
  var statusEl = document.getElementById("status");
  var modeEl = document.getElementById("mode");
  var statusTimer = null;
  var sessionKey = "s_" + Math.random().toString(36).slice(2);

  function uid() { return Date.now().toString(36) + Math.random().toString(36).slice(2, 8); }

  /* ---------- Хранилище: два варианта с одним интерфейсом ---------- */

  // Локальный режим: данные лежат в localStorage этого браузера.
  // Вкладки одного браузера синхронизируются сами. Другие устройства не видят очередь.
  function makeLocal() {
    var KEY = "lq-data";
    var subs = [];
    function read() {
      try {
        var d = JSON.parse(localStorage.getItem(KEY) || "{}");
        return { theory: d.theory || [], practice: d.practice || [] };
      } catch (e) { return { theory: [], practice: [] }; }
    }
    function write(d) {
      try { localStorage.setItem(KEY, JSON.stringify(d)); } catch (e) { return Promise.reject(e); }
      emit();
      return Promise.resolve();
    }
    function emit() {
      var d = read();
      subs.forEach(function (s) { s.cb(d[s.key]); });
    }
    window.addEventListener("storage", function (e) { if (e.key === KEY) emit(); });
    return {
      mode: "local",
      subscribe: function (key, cb) { subs.push({ key: key, cb: cb }); cb(read()[key]); },
      add: function (key, entry) {
        var d = read();
        entry.id = uid();
        d[key].push(entry);
        return write(d);
      },
      markDone: function (key, id) {
        var d = read();
        d[key].forEach(function (e) { if (e.id === id) { e.status = "done"; e.doneAt = Date.now(); } });
        return write(d);
      },
      remove: function (key, id) {
        var d = read();
        d[key] = d[key].filter(function (e) { return e.id !== id; });
        return write(d);
      }
    };
  }

  // Общий режим: данные лежат на сервере (server.js), страница опрашивает его раз в 2 секунды.
  function makeServer(initial) {
    var subs = [];
    var cache = initial;
    var last = JSON.stringify(initial);
    function emit() { subs.forEach(function (s) { s.cb(cache[s.key] || []); }); }
    function pull() {
      return fetch("/api/queues", { cache: "no-store" })
        .then(function (r) { return r.json(); })
        .then(function (d) {
          var s = JSON.stringify(d);
          if (s !== last) { last = s; cache = d; emit(); }
        })
        .catch(function () {});
    }
    function api(method, path, body) {
      return fetch("/api/queues/" + path, {
        method: method,
        headers: { "Content-Type": "application/json" },
        body: body ? JSON.stringify(body) : undefined
      }).then(function (r) {
        if (r.status === 409) { var c = new Error("conflict"); c.code = "conflict"; throw c; }
        if (!r.ok) throw new Error("http " + r.status);
        return pull();
      });
    }
    setInterval(pull, 2000);
    return {
      mode: "server",
      subscribe: function (key, cb) { subs.push({ key: key, cb: cb }); cb(cache[key] || []); },
      add: function (key, entry) { return api("POST", key, entry); },
      markDone: function (key, id) { return api("PATCH", key + "/" + id, { status: "done" }); },
      remove: function (key, id) { return api("DELETE", key + "/" + id); }
    };
  }

  // Если рядом запущен server.js, берём его. Под Live Server такого адреса нет, тогда локальный режим.
  function detect() {
    return fetch("/api/queues", { cache: "no-store" })
      .then(function (r) {
        var ct = r.headers.get("content-type") || "";
        if (!r.ok || ct.indexOf("json") < 0) throw new Error("no server");
        return r.json();
      })
      .then(function (d) { return makeServer({ theory: d.theory || [], practice: d.practice || [] }); })
      .catch(function () { return makeLocal(); });
  }

  /* ---------- Вспомогательное ---------- */

  function el(tag, cls, text) {
    var n = document.createElement(tag);
    if (cls) n.className = cls;
    if (text != null) n.textContent = text;
    return n;
  }
  function store(k, v) {
    try { if (v === undefined) return localStorage.getItem(k); localStorage.setItem(k, v); } catch (e) {}
    return null;
  }
  function localKey() {
    var k = store("lq-key");
    if (!k) { k = "l_" + uid(); store("lq-key", k); }
    return k || sessionKey;
  }
  function say(text, bad) {
    statusEl.textContent = text || "";
    statusEl.className = "status" + (bad ? " bad" : "");
    clearTimeout(statusTimer);
    if (text) statusTimer = setTimeout(function () { statusEl.textContent = ""; statusEl.className = "status"; }, 6000);
  }
  function failText(e) {
    if (e && e.code === "conflict") return "Ты уже стоишь в этой очереди.";
    return "Не получилось. Проверь, что сервер запущен, и попробуй ещё раз.";
  }
  function fmt(ts) {
    if (typeof ts !== "number") return "";
    var d = new Date(ts), now = new Date();
    var t = d.toLocaleTimeString("ru-RU", { hour: "2-digit", minute: "2-digit" });
    if (d.toDateString() === now.toDateString()) return t;
    return d.toLocaleDateString("ru-RU", { day: "numeric", month: "short" }) + ", " + t;
  }
  function pad(n) { return n < 10 ? "0" + n : String(n); }
  function canAct(entry) { return state.isAdmin || entry.ownerKey === state.ownerKey; }

  function run(key, fn) {
    if (state.busy[key]) return;
    state.busy[key] = true;
    render();
    Promise.resolve().then(fn).catch(function (e) { say(failText(e), true); }).then(function () {
      state.busy[key] = false;
      render();
    });
  }

  /* ---------- Действия ---------- */

  function join(q) {
    var name = nameEl.value.trim().replace(/\s+/g, " ");
    if (!name) { say("Впиши своё имя, чтобы встать в очередь.", true); nameEl.focus(); return; }
    var already = state.data[q.key].some(function (e) { return e.status !== "done" && e.ownerKey === state.ownerKey; });
    if (already) return;
    run("join-" + q.key, function () {
      store("lq-name", name);
      return state.backend.add(q.key, { name: name, ownerKey: state.ownerKey, joinedAt: Date.now(), status: "waiting" })
        .then(function () { say("Ты в очереди «" + q.title + "»."); });
    });
  }
  function markDone(q, e) {
    run("done-" + e.id, function () { return state.backend.markDone(q.key, e.id); });
  }
  function leave(q, e) {
    run("del-" + e.id, function () { return state.backend.remove(q.key, e.id); });
  }
  function clearDone(q, list) {
    run("clear-" + q.key, function () {
      var chain = Promise.resolve();
      list.forEach(function (e) {
        chain = chain.then(function () { return state.backend.remove(q.key, e.id); });
      });
      return chain;
    });
  }

  /* ---------- Отрисовка ---------- */

  function renderLane(q) {
    var all = state.data[q.key];
    var waiting = all.filter(function (e) { return e.status !== "done"; });
    var done = all.filter(function (e) { return e.status === "done"; })
      .sort(function (a, b) { return (b.doneAt || 0) - (a.doneAt || 0); });
    var myIndex = -1;
    waiting.forEach(function (e, i) { if (e.ownerKey === state.ownerKey) myIndex = i; });

    var lane = el("section", "lane " + q.cls);
    lane.setAttribute("aria-labelledby", "h-" + q.key);

    var head = el("div", "lane-head");
    var titles = el("div");
    var h = el("h2", null, q.title);
    h.id = "h-" + q.key;
    titles.appendChild(h);
    titles.appendChild(el("p", "sub", q.sub));
    var count = el("div", "count");
    count.appendChild(el("b", null, state.ready[q.key] ? String(waiting.length) : "–"));
    count.appendChild(el("span", null, "в очереди"));
    head.appendChild(titles);
    head.appendChild(count);
    lane.appendChild(head);

    var body = el("div", "lane-body");

    var jb = el("button", "join");
    jb.type = "button";
    if (myIndex >= 0) {
      jb.textContent = "Ты в очереди, номер " + (myIndex + 1);
      jb.disabled = true;
    } else if (!state.ready[q.key]) {
      jb.textContent = "Загружаю очередь…";
      jb.disabled = true;
    } else {
      jb.textContent = "Встать в очередь";
      jb.disabled = !!state.busy["join-" + q.key];
      jb.addEventListener("click", function () { join(q); });
    }
    body.appendChild(jb);

    if (state.ready[q.key] && waiting.length === 0) {
      body.appendChild(el("div", "empty", "Пока никого. Можно вставать первым."));
    } else if (waiting.length) {
      var ul = el("ul", "tickets");
      waiting.forEach(function (e, i) {
        var li = el("li", "ticket" + (i === 0 ? " now" : ""));
        li.appendChild(el("div", "stub", pad(i + 1)));
        var main = el("div", "main");
        var line = el("div", "nameline");
        line.appendChild(el("span", "nm", e.name || "Без имени"));
        if (e.ownerKey === state.ownerKey) line.appendChild(el("span", "chip", "ты"));
        if (i === 0) line.appendChild(el("span", "chip now", "сдаёт сейчас"));
        main.appendChild(line);
        main.appendChild(el("div", "meta", "записан в " + fmt(e.joinedAt)));
        if (canAct(e)) {
          var acts = el("div", "acts");
          var ok = el("button", "btn ok", "Сдал(а)");
          ok.type = "button";
          ok.disabled = !!state.busy["done-" + e.id];
          ok.addEventListener("click", function () { markDone(q, e); });
          var out = el("button", "btn", "Выйти из очереди");
          out.type = "button";
          out.disabled = !!state.busy["del-" + e.id];
          out.addEventListener("click", function () { leave(q, e); });
          acts.appendChild(ok);
          acts.appendChild(out);
          main.appendChild(acts);
        }
        li.appendChild(main);
        ul.appendChild(li);
      });
      body.appendChild(ul);
    }

    if (done.length) {
      var det = el("details", "done");
      det.open = !!state.doneOpen[q.key];
      det.addEventListener("toggle", function () { state.doneOpen[q.key] = det.open; });
      det.appendChild(el("summary", null, "Уже сдали: " + done.length));
      var dl = el("ul", "donelist");
      done.forEach(function (e) {
        var li = el("li");
        var left = el("span");
        left.appendChild(el("span", "ok", "✓"));
        left.appendChild(document.createTextNode(e.name || "Без имени"));
        li.appendChild(left);
        li.appendChild(el("span", "t", fmt(e.doneAt)));
        dl.appendChild(li);
      });
      det.appendChild(dl);
      if (state.isAdmin) {
        var cl = el("button", "btn clear", "Очистить список сдавших");
        cl.type = "button";
        cl.disabled = !!state.busy["clear-" + q.key];
        cl.addEventListener("click", function () { clearDone(q, done); });
        det.appendChild(cl);
      }
      body.appendChild(det);
    }

    lane.appendChild(body);
    return lane;
  }

  function render() {
    var frag = document.createDocumentFragment();
    QUEUES.forEach(function (q) { frag.appendChild(renderLane(q)); });
    lanesEl.replaceChildren(frag);
  }

  function renderMode() {
    modeEl.textContent = "";
    if (state.backend.mode === "server") {
      modeEl.appendChild(el("b", null, "Общая очередь. "));
      modeEl.appendChild(document.createTextNode("Её видят все, кто открыл эту страницу с сервера."));
    } else {
      modeEl.appendChild(el("b", null, "Локальный режим. "));
      modeEl.appendChild(document.createTextNode("Очередь видна только в этом браузере. Чтобы её видели остальные, запусти "));
      modeEl.appendChild(el("code", null, "node server.js"));
      modeEl.appendChild(document.createTextNode("."));
    }
  }

  /* ---------- Запуск ---------- */

  var saved = store("lq-name");
  if (saved) nameEl.value = saved;
  state.ownerKey = localKey();
  render();

  detect().then(function (backend) {
    state.backend = backend;
    var h = location.hostname;
    // Хозяин очереди открывает страницу на своём компьютере, остальные заходят по IP.
    state.isAdmin = backend.mode === "local" || h === "localhost" || h === "127.0.0.1" || h === "[::1]";
    renderMode();
    QUEUES.forEach(function (q) {
      backend.subscribe(q.key, function (list) {
        state.data[q.key] = list;
        state.ready[q.key] = true;
        render();
      });
    });
  });
})();
