import { existsSync, readFileSync, readdirSync, statSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const I18N_DIRECTORY = join(ROOT, 'public', 'i18n');
const SOURCE_DIRECTORY = join(ROOT, 'src');
const SOURCE_EXTENSIONS = ['.ts', '.html'];
const FILE_EXTENSIONS = ['json', 'ts', 'html', 'css', 'js', 'mjs', 'svg', 'md'];
const PLURAL_CATEGORIES = ['zero', 'one', 'two', 'few', 'many', 'other'];
const REQUIRED_CATEGORIES = { default: ['other'], en: ['one', 'other'], nl: ['one', 'other'] };
const PARAMETER_PATTERN = /\{\{\s*([A-Za-z0-9_]+)\s*\}\}/g;
const KEY_BODY = '([A-Za-z][A-Za-z0-9]*(?:\\.[A-Za-z0-9_]*)+)';
const KEY_LITERAL_PATTERN = new RegExp(`(['\`])${KEY_BODY}\\1`, 'g');
const SOURCE_KEY_PATTERN = /^[a-z][A-Za-z0-9]*(\.[A-Za-z0-9_]+)+\.?$/;

function readJson(path) {
  return JSON.parse(readFileSync(path, 'utf8'));
}

function isRecord(value) {
  return typeof value === 'object' && value !== null && !Array.isArray(value);
}

function isPluralObject(value) {
  const keys = Object.keys(value);
  return keys.length > 0 && keys.every((key) => PLURAL_CATEGORIES.includes(key)) && 'other' in value;
}

function parametersOf(text) {
  return [...text.matchAll(PARAMETER_PATTERN)].map((match) => match[1]);
}

function flatten(value, prefix, entries, problems) {
  if (typeof value === 'string') {
    entries.set(prefix, { plural: false, forms: { other: value } });
    return;
  }
  if (isRecord(value) && isPluralObject(value)) {
    entries.set(prefix, { plural: true, forms: value });
    return;
  }
  if (isRecord(value)) {
    Object.entries(value).forEach(([name, child]) => flatten(child, `${prefix}.${name}`, entries, problems));
    return;
  }
  problems.push(`${prefix}: the value is not a text, a plural object or a group`);
}

function namespaceFiles(language) {
  const directory = join(I18N_DIRECTORY, language);
  if (!existsSync(directory)) {
    return [];
  }
  return readdirSync(directory)
    .filter((name) => name.endsWith('.json'))
    .sort();
}

function loadLanguage(language, problems) {
  const entries = new Map();
  namespaceFiles(language).forEach((file) => {
    const namespace = file.replace(/\.json$/, '');
    const content = readJson(join(I18N_DIRECTORY, language, file));
    if (!isRecord(content)) {
      problems.push(`${language}/${file}: the file is not an object`);
      return;
    }
    Object.entries(content).forEach(([name, child]) => {
      flatten(child, `${namespace}.${name}`, entries, problems);
    });
  });
  return entries;
}

function allParameters(entry) {
  const texts = Object.values(entry.forms).filter((text) => typeof text === 'string');
  const found = texts.flatMap((text) => parametersOf(text));
  return [...new Set(found)].sort();
}

function checkFileSets(languages, problems) {
  const english = namespaceFiles('en');
  languages.forEach((language) => {
    const files = namespaceFiles(language);
    english
      .filter((file) => !files.includes(file))
      .forEach((file) => problems.push(`${language}: the file ${file} is missing`));
    files
      .filter((file) => !english.includes(file))
      .forEach((file) => problems.push(`${language}: the file ${file} does not exist in en`));
  });
}

function checkKeySets(language, english, translated, problems) {
  [...english.keys()]
    .filter((key) => !translated.has(key))
    .forEach((key) => problems.push(`${language}: the key ${key} is missing`));
  [...translated.keys()]
    .filter((key) => !english.has(key))
    .forEach((key) => problems.push(`${language}: the key ${key} does not exist in en`));
}

function checkParameters(language, english, translated, problems) {
  english.forEach((entry, key) => {
    const other = translated.get(key);
    if (other === undefined) {
      return;
    }
    const expected = allParameters(entry).join(', ');
    const actual = allParameters(other).join(', ');
    if (expected !== actual) {
      problems.push(`${language}: the key ${key} has parameters (${actual}) but en has (${expected})`);
    }
  });
}

function checkPluralKinds(language, english, translated, problems) {
  english.forEach((entry, key) => {
    const other = translated.get(key);
    if (other !== undefined && other.plural !== entry.plural) {
      const kind = other.plural ? 'plural' : 'not plural';
      problems.push(`${language}: the key ${key} is ${kind} but en differs`);
    }
  });
}

function checkPluralCategories(language, translated, problems) {
  const required = REQUIRED_CATEGORIES[language] ?? REQUIRED_CATEGORIES.default;
  translated.forEach((entry, key) => {
    if (!entry.plural) {
      return;
    }
    required
      .filter((category) => !(category in entry.forms))
      .forEach((category) => problems.push(`${language}: the plural key ${key} has no ${category} form`));
  });
}

function checkValues(language, translated, problems) {
  translated.forEach((entry, key) => {
    Object.entries(entry.forms).forEach(([category, text]) => {
      const label = entry.plural ? `${key}.${category}` : key;
      if (typeof text !== 'string' || text.trim() === '') {
        problems.push(`${language}: the value of ${label} is empty`);
      } else if (/[<>]/.test(text)) {
        problems.push(`${language}: the value of ${label} contains HTML characters`);
      }
    });
  });
}

function checkLanguagesFile(problems) {
  const path = join(I18N_DIRECTORY, 'languages.json');
  const languages = readJson(path);
  if (!Array.isArray(languages) || languages.length === 0) {
    problems.push('languages.json: the file is not a list of languages');
    return [];
  }
  const codes = languages.map((language) => language.code);
  codes
    .filter((code) => typeof code !== 'string' || code === '')
    .forEach(() => problems.push('languages.json: a language has no code'));
  if (!codes.includes('en')) {
    problems.push('languages.json: en is missing');
  }
  return codes.filter((code) => typeof code === 'string' && code !== '');
}

function sourceFiles(directory) {
  return readdirSync(directory).flatMap((name) => {
    const path = join(directory, name);
    if (statSync(path).isDirectory()) {
      return sourceFiles(path);
    }
    const included = SOURCE_EXTENSIONS.some((extension) => name.endsWith(extension));
    return included && !name.endsWith('.spec.ts') && name !== 'i18n-test-providers.ts' ? [path] : [];
  });
}

function usedKeysIn(path, namespaces) {
  const text = readFileSync(path, 'utf8');
  return [...text.matchAll(KEY_LITERAL_PATTERN)]
    .map((match) => match[2])
    .filter((literal) => SOURCE_KEY_PATTERN.test(literal))
    .filter((literal) => namespaces.includes(literal.split('.')[0]))
    .filter((literal) => !FILE_EXTENSIONS.includes(literal.split('.').at(-1)))
    .map((literal) => ({ key: literal, file: path.slice(ROOT.length + 1) }));
}

function isKnownKey(literal, english) {
  const prefix = literal.endsWith('.') ? literal : `${literal}.`;
  return english.has(literal) || [...english.keys()].some((key) => key.startsWith(prefix));
}

function isCovered(key, usedKeys) {
  return usedKeys.some((used) => {
    const prefix = used.endsWith('.') ? used : `${used}.`;
    return used === key || key.startsWith(prefix);
  });
}

function checkCodeUsage(english, problems, warnings) {
  const namespaces = namespaceFiles('en').map((file) => file.replace(/\.json$/, ''));
  const used = sourceFiles(SOURCE_DIRECTORY).flatMap((path) => usedKeysIn(path, namespaces));
  used
    .filter(({ key }) => !isKnownKey(key, english))
    .forEach(({ key, file }) => problems.push(`${file}: the key ${key} is used but does not exist in en`));
  const usedKeys = used.map(({ key }) => key);
  [...english.keys()]
    .filter((key) => !isCovered(key, usedKeys))
    .forEach((key) => warnings.push(`the key ${key} is not used in the code`));
}

function checkLanguage(language, english, problems) {
  const translated = loadLanguage(language, problems);
  checkKeySets(language, english, translated, problems);
  checkParameters(language, english, translated, problems);
  checkPluralKinds(language, english, translated, problems);
  checkPluralCategories(language, translated, problems);
  checkValues(language, translated, problems);
}

function run() {
  const problems = [];
  const warnings = [];
  const languages = checkLanguagesFile(problems);
  checkFileSets(languages, problems);
  const english = loadLanguage('en', problems);
  const others = languages.filter((language) => language !== 'en');
  others.forEach((language) => checkLanguage(language, english, problems));
  checkPluralCategories('en', english, problems);
  checkValues('en', english, problems);
  checkCodeUsage(english, problems, warnings);
  warnings.forEach((warning) => console.warn(`warning: ${warning}`));
  problems.forEach((problem) => console.error(`error: ${problem}`));
  console.log(
    `i18n check: ${languages.length} languages, ${english.size} keys, ` +
      `${problems.length} errors, ${warnings.length} warnings`,
  );
  process.exit(problems.length === 0 ? 0 : 1);
}

run();
