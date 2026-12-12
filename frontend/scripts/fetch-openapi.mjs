import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const OUTPUT = join(ROOT, 'openapi', 'mgmt.json');
const BASE = process.env['services__api__http__0'] ?? 'http://localhost:5080';
const ADDRESS = process.argv[2] ?? `${BASE}/openapi/mgmt.json`;

async function run() {
  const response = await fetch(ADDRESS);
  if (!response.ok) {
    console.error(`Could not fetch ${ADDRESS}: HTTP ${response.status}`);
    process.exit(1);
  }
  const document = await response.json();
  mkdirSync(dirname(OUTPUT), { recursive: true });
  writeFileSync(OUTPUT, `${JSON.stringify(document, null, 2)}\n`);
  console.log(`Wrote ${OUTPUT} from ${ADDRESS}`);
}

run().catch((error) => {
  console.error(error);
  process.exit(1);
});
