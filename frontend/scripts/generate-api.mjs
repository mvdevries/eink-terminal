import { spawnSync } from 'node:child_process';
import { mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const CONFIG = JSON.parse(readFileSync(join(ROOT, 'ng-openapi-gen.json'), 'utf8'));
const SUPPORTED_VERSION = '3.1.1';

function readDocument() {
  return JSON.parse(readFileSync(join(ROOT, CONFIG.input), 'utf8'));
}

function supportedDocument(document) {
  return document.openapi.startsWith('3.2') ? { ...document, openapi: SUPPORTED_VERSION } : document;
}

function generate(input) {
  const result = spawnSync('npx', ['ng-openapi-gen', '--input', input], { cwd: ROOT, stdio: 'inherit' });
  return result.status ?? 1;
}

const directory = mkdtempSync(join(tmpdir(), 'eink-openapi-'));
const input = join(directory, 'mgmt.json');
try {
  writeFileSync(input, JSON.stringify(supportedDocument(readDocument()), null, 2));
  process.exitCode = generate(input);
} finally {
  rmSync(directory, { recursive: true, force: true });
}
