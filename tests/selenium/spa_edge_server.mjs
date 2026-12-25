/**
 * Production-parity SPA Edge Server for Live Selenium E2E (mirrors Nginx in docker-compose.yml).
 * - Serves prebuilt `frontend/dist` static bundle + SPA `index.html` fallback on 127.0.0.1:3000
 * - Proxies `/api/*` and `/hub/*` (HTTP + SignalR WebSockets) to YARP Gateway 127.0.0.1:8000
 * - Uses persistent HTTP Keep-Alive + automatic retry on Windows Hyper-V excluded ephemeral port EACCES
 */
import fs from 'node:fs';
import http from 'node:http';
import net from 'node:net';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const DIST_DIR = path.resolve(__dirname, '..', '..', 'frontend', 'dist');
const HOST = process.env.EDGE_HOST || '127.0.0.1';
const PORT = Number(process.env.EDGE_PORT || 3000);
const GATEWAY_HOST = process.env.GATEWAY_HOST || '127.0.0.1';
const GATEWAY_PORT = Number(process.env.GATEWAY_PORT || 8000);

const MIME_TYPES = {
  '.html': 'text/html; charset=utf-8',
  '.js': 'application/javascript; charset=utf-8',
  '.mjs': 'application/javascript; charset=utf-8',
  '.css': 'text/css; charset=utf-8',
  '.json': 'application/json; charset=utf-8',
  '.svg': 'image/svg+xml',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.jpeg': 'image/jpeg',
  '.webp': 'image/webp',
  '.ico': 'image/x-icon',
  '.woff': 'font/woff',
  '.woff2': 'font/woff2',
};

let safePortCursor = 43000;
function nextSafeLocalPort() {
  const p = 43000 + (safePortCursor % 3000);
  safePortCursor += 1;
  return p;
}

function connectSocketWithEaccesRetry(port, host, attemptsLeft = 48, useSafeLocalPort = false) {
  return new Promise((resolve, reject) => {
    const opts = useSafeLocalPort
      ? { port, host, localAddress: '127.0.0.1', localPort: nextSafeLocalPort() }
      : { port, host };
    const sock = net.connect(opts);
    sock.setNoDelay(true);
    const onError = (err) => {
      sock.destroy();
      if ((err.code === 'EACCES' || err.code === 'EADDRINUSE') && attemptsLeft > 1) {
        connectSocketWithEaccesRetry(port, host, attemptsLeft - 1, true).then(resolve, reject);
      } else {
        reject(err);
      }
    };
    sock.once('error', onError);
    sock.once('connect', () => {
      sock.removeListener('error', onError);
      resolve(sock);
    });
  });
}

const upstreamAgent = new http.Agent({
  keepAlive: true,
  maxSockets: 32,
  keepAliveMsecs: 30_000,
});

upstreamAgent.createConnection = (options, oncreate) => {
  connectSocketWithEaccesRetry(options.port || GATEWAY_PORT, options.host || GATEWAY_HOST)
    .then((sock) => oncreate(null, sock))
    .catch((err) => oncreate(err));
};

function proxyHttpToGateway(req, res, bodyBuffer, attemptsLeft = 512) {
  const headers = { ...req.headers, host: `${GATEWAY_HOST}:${GATEWAY_PORT}` };
  const proxyReq = http.request(
    {
      hostname: GATEWAY_HOST,
      port: GATEWAY_PORT,
      path: req.url,
      method: req.method,
      headers,
      agent: upstreamAgent,
    },
    (proxyRes) => {
      res.writeHead(proxyRes.statusCode || 502, proxyRes.headers);
      proxyRes.pipe(res);
    }
  );

  proxyReq.on('error', (err) => {
    if ((err.code === 'EACCES' || err.code === 'ECONNRESET') && attemptsLeft > 1) {
      proxyHttpToGateway(req, res, bodyBuffer, attemptsLeft - 1);
      return;
    }
    if (!res.headersSent) {
      res.writeHead(502, { 'Content-Type': 'application/json' });
    }
    res.end(JSON.stringify({ success: false, message: `Edge proxy error: ${err.code || err.message}` }));
  });

  if (bodyBuffer.length > 0) {
    proxyReq.write(bodyBuffer);
  }
  proxyReq.end();
}

const server = http.createServer((req, res) => {
  const reqUrl = req.url || '/';
  if (reqUrl.startsWith('/api/') || reqUrl === '/api' || reqUrl.startsWith('/hub/') || reqUrl === '/hub') {
    const chunks = [];
    req.on('data', (c) => chunks.push(c));
    req.on('end', () => proxyHttpToGateway(req, res, Buffer.concat(chunks)));
    return;
  }

  const cleanPath = decodeURIComponent(reqUrl.split('?')[0]);
  if (cleanPath === '/__qa_reset') {
    const resetHtml = Buffer.from('<!doctype html><html lang="en"><head><meta charset="utf-8"><title>Reset</title></head><body>OK</body></html>');
    res.writeHead(200, {
      'Content-Type': 'text/html; charset=utf-8',
      'Content-Length': resetHtml.length,
      'Cache-Control': 'no-store',
    });
    res.end(resetHtml);
    return;
  }

  const candidate = path.resolve(DIST_DIR, `.${cleanPath}`);
  let targetFile = path.join(DIST_DIR, 'index.html');
  if (
    candidate.startsWith(DIST_DIR) &&
    fs.existsSync(candidate) &&
    fs.statSync(candidate).isFile()
  ) {
    targetFile = candidate;
  }

  const stat = fs.statSync(targetFile);
  const ext = path.extname(targetFile).toLowerCase();
  res.writeHead(200, {
    'Content-Type': MIME_TYPES[ext] || 'application/octet-stream',
    'Content-Length': stat.size,
    'Cache-Control': targetFile.endsWith('index.html') ? 'no-cache' : 'public, max-age=3600',
  });
  fs.createReadStream(targetFile).pipe(res);
});

server.keepAliveTimeout = 65_000;
server.headersTimeout = 66_000;

server.on('upgrade', async (req, clientSocket, head) => {
  try {
    const upstream = await connectSocketWithEaccesRetry(GATEWAY_PORT, GATEWAY_HOST);
    const reqLines = [`${req.method} ${req.url} HTTP/${req.httpVersion}`];
    for (let i = 0; i < req.rawHeaders.length; i += 2) {
      const k = req.rawHeaders[i];
      const v = k.toLowerCase() === 'host' ? `${GATEWAY_HOST}:${GATEWAY_PORT}` : req.rawHeaders[i + 1];
      reqLines.push(`${k}: ${v}`);
    }
    reqLines.push('', '');
    upstream.write(reqLines.join('\r\n'));
    if (head && head.length > 0) {
      upstream.write(head);
    }
    upstream.pipe(clientSocket);
    clientSocket.pipe(upstream);
    upstream.on('error', () => clientSocket.destroy());
    clientSocket.on('error', () => upstream.destroy());
  } catch {
    clientSocket.destroy();
  }
});

server.keepAliveTimeout = 60_000;
server.listen(PORT, HOST, () => {
  console.log(`SPA Edge Server listening on http://${HOST}:${PORT} -> Gateway http://${GATEWAY_HOST}:${GATEWAY_PORT}`);
});
