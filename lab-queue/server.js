// Маленький сервер для общей очереди. Без зависимостей, нужен только Node.js 16+.
// Запуск: node server.js   (порт можно поменять: PORT=8080 node server.js)

const http = require("http");
const fs = require("fs");
const path = require("path");
const os = require("os");
const crypto = require("crypto");

const PORT = Number(process.env.PORT) || 3000;
const DIR = __dirname;
const DB_FILE = path.join(DIR, "data.json");
const KEYS = ["theory", "practice"];
const STATIC = {
  "index.html": "text/html; charset=utf-8",
  "style.css": "text/css; charset=utf-8",
  "app.js": "text/javascript; charset=utf-8",
};

let data = { theory: [], practice: [] };
try {
  const saved = JSON.parse(fs.readFileSync(DB_FILE, "utf8"));
  KEYS.forEach((k) => { if (Array.isArray(saved[k])) data[k] = saved[k]; });
} catch (e) { /* первого запуска файла ещё нет */ }

function save() {
  fs.writeFileSync(DB_FILE + ".tmp", JSON.stringify(data, null, 2));
  fs.renameSync(DB_FILE + ".tmp", DB_FILE);
}

function send(res, code, obj) {
  res.writeHead(code, { "Content-Type": "application/json; charset=utf-8", "Cache-Control": "no-store" });
  res.end(JSON.stringify(obj));
}

function readBody(req) {
  return new Promise((resolve, reject) => {
    let s = "";
    req.on("data", (c) => {
      s += c;
      if (s.length > 10000) { reject(new Error("too big")); req.destroy(); }
    });
    req.on("end", () => {
      try { resolve(s ? JSON.parse(s) : {}); } catch (e) { reject(e); }
    });
    req.on("error", reject);
  });
}

const server = http.createServer(async (req, res) => {
  try {
    const url = new URL(req.url, "http://localhost");
    const parts = url.pathname.split("/").filter(Boolean);

    if (parts[0] === "api" && parts[1] === "queues") {
      if (req.method === "GET" && parts.length === 2) return send(res, 200, data);

      const key = parts[2];
      if (!KEYS.includes(key)) return send(res, 404, { error: "no such queue" });

      if (req.method === "POST" && parts.length === 3) {
        const b = await readBody(req);
        const name = String(b.name || "").trim().replace(/\s+/g, " ").slice(0, 40);
        const ownerKey = String(b.ownerKey || "").slice(0, 80);
        if (!name || !ownerKey) return send(res, 400, { error: "name and ownerKey required" });
        if (data[key].some((e) => e.status !== "done" && e.ownerKey === ownerKey)) {
          return send(res, 409, { error: "already in queue" });
        }
        const entry = { id: crypto.randomUUID(), name, ownerKey, joinedAt: Date.now(), status: "waiting" };
        data[key].push(entry);
        save();
        return send(res, 201, entry);
      }

      if (parts.length === 4) {
        const i = data[key].findIndex((e) => e.id === parts[3]);
        if (req.method === "PATCH") {
          if (i < 0) return send(res, 404, { error: "no such entry" });
          data[key][i].status = "done";
          data[key][i].doneAt = Date.now();
          save();
          return send(res, 200, data[key][i]);
        }
        if (req.method === "DELETE") {
          if (i >= 0) { data[key].splice(i, 1); save(); }
          return send(res, 200, { ok: true });
        }
      }
      return send(res, 405, { error: "method not allowed" });
    }

    if (req.method !== "GET") return send(res, 405, { error: "method not allowed" });
    const file = parts.join("/") || "index.html";
    if (!STATIC[file]) return send(res, 404, { error: "not found" });
    res.writeHead(200, { "Content-Type": STATIC[file], "Cache-Control": "no-store" });
    res.end(fs.readFileSync(path.join(DIR, file)));
  } catch (e) {
    send(res, 500, { error: "server error" });
  }
});

server.listen(PORT, "0.0.0.0", () => {
  console.log("\nОчередь на лабу запущена.\n");
  console.log("  У тебя:         http://localhost:" + PORT);
  Object.values(os.networkInterfaces()).flat().forEach((n) => {
    if (n && n.family === "IPv4" && !n.internal) {
      console.log("  Для остальных:  http://" + n.address + ":" + PORT + "   (та же Wi-Fi сеть)");
    }
  });
  console.log("\nОстановить: Ctrl+C. Записи хранятся в data.json.\n");
});
