import { spawnSync } from 'node:child_process';
import { existsSync } from 'node:fs';
import { basename, dirname, resolve } from 'node:path';

const STEPS = [
  { name: 'lint', command: ['npm', 'run', 'lint'] },
  { name: 'typecheck', command: ['npm', 'run', 'typecheck'] },
  { name: 'i18n check', command: ['npm', 'run', 'i18n:check'] },
  { name: 'unit tests', command: ['npm', 'test'] },
];

function resolveWorktree() {
  const argument = process.argv[2];
  if (!argument) {
    console.error('Usage: node scripts/verify.mjs <worktree>');
    process.exit(2);
  }
  const worktree = resolve(argument);
  if (!existsSync(resolve(worktree, 'package.json'))) {
    console.error(`No package.json in ${worktree}`);
    process.exit(2);
  }
  return worktree;
}

function run(command, worktree) {
  const [executable, ...args] = command;
  const result = spawnSync(executable, args, { cwd: worktree, stdio: 'inherit', env: process.env });
  return result.status === 0;
}

function ensureDependencies(worktree) {
  if (existsSync(resolve(worktree, 'node_modules'))) {
    return true;
  }
  console.log('Installing dependencies with npm ci');
  return run(['npm', 'ci', '--prefer-offline', '--no-audit', '--no-fund'], worktree);
}

function listedFiles(worktree) {
  const result = spawnSync('git', ['ls-files', '--cached', '--others', '--exclude-standard'], {
    cwd: worktree,
    encoding: 'utf8',
  });
  if (result.status !== 0) {
    throw new Error(`git ls-files failed in ${worktree}`);
  }
  return result.stdout.split('\n').filter((line) => line.length > 0);
}

function isInside(file, folder) {
  return folder === '.' || file.startsWith(`${folder}/`);
}

function foldersWithStrayGitkeep(worktree) {
  const files = listedFiles(worktree).filter((file) => existsSync(resolve(worktree, file)));
  const gitkeepFolders = files.filter((file) => basename(file) === '.gitkeep').map((file) => dirname(file));
  return gitkeepFolders
    .filter((folder) => files.some((file) => isInside(file, folder) && file !== `${folder}/.gitkeep`))
    .sort();
}

function checkGitkeep(worktree) {
  const stray = foldersWithStrayGitkeep(worktree);
  for (const folder of stray) {
    console.error(`.gitkeep next to other files in ${folder}`);
  }
  return stray.length === 0;
}

const worktree = resolveWorktree();
const results = [];

if (!ensureDependencies(worktree)) {
  console.error('npm ci failed');
  process.exit(1);
}

results.push({ name: '.gitkeep', passed: checkGitkeep(worktree) });
for (const step of STEPS) {
  console.log(`\n== ${step.name} (${worktree})`);
  results.push({ name: step.name, passed: run(step.command, worktree) });
}

console.log(`\nSummary for ${worktree}`);
for (const result of results) {
  console.log(`  ${result.passed ? 'PASS' : 'FAIL'}  ${result.name}`);
}
process.exit(results.every((result) => result.passed) ? 0 : 1);
