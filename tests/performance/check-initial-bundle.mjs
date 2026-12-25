// PERF-08: fail the production build check if the initial JS exceeds budget or route chunks are absent.
import { readdir, readFile } from 'node:fs/promises';
import { gzipSync } from 'node:zlib';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const projectRoot = resolve(dirname(fileURLToPath(import.meta.url)), '../..');
const distDirectory = join(projectRoot, 'frontend', 'dist');
const html = await readFile(join(distDirectory, 'index.html'), 'utf8');
const initialAssets = new Set();

for (const [, , attributes] of html.matchAll(/<(script|link)\b([^>]*)>/gi)) {
  const type = attributes.match(/\btype=["']([^"']+)["']/i)?.[1];
  const source = attributes.match(/\bsrc=["']([^"']+)["']/i)?.[1];
  const rel = attributes.match(/\brel=["']([^"']+)["']/i)?.[1];
  const href = attributes.match(/\bhref=["']([^"']+)["']/i)?.[1];

  if (type === 'module' && source) initialAssets.add(source);
  if (rel === 'modulepreload' && href) initialAssets.add(href);
}

if (initialAssets.size === 0) {
  throw new Error('Production HTML has no initial JavaScript module to measure. Run the Vite build first.');
}

let initialGzipBytes = 0;
for (const assetUrl of initialAssets) {
  const assetPath = join(distDirectory, decodeURIComponent(new URL(assetUrl, 'http://localhost').pathname).replace(/^\//, ''));
  const contents = await readFile(assetPath);
  initialGzipBytes += gzipSync(contents).byteLength;
}

const javascriptAssets = (await readdir(join(distDirectory, 'assets'))).filter((name) => name.endsWith('.js'));
const initialAssetNames = new Set([...initialAssets].map((assetUrl) => assetUrl.split('/').pop()));
const lazyChunkCount = javascriptAssets.filter((name) => !initialAssetNames.has(name)).length;
const maxInitialGzipBytes = 300_000;

console.log(`Initial JavaScript gzip: ${(initialGzipBytes / 1024).toFixed(1)} KiB (limit: ${(maxInitialGzipBytes / 1024).toFixed(1)} KiB)`);
console.log(`Additional JavaScript chunks: ${lazyChunkCount}`);

if (initialGzipBytes > maxInitialGzipBytes) {
  throw new Error('Initial JavaScript exceeds the 300 KB gzip performance budget.');
}
if (lazyChunkCount < 1) {
  throw new Error('No lazy JavaScript chunks were emitted; route code splitting is missing.');
}

