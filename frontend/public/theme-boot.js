function readStoredTheme() {
  try {
    return globalThis.localStorage.getItem('eink-terminal.theme');
  } catch {
    return null;
  }
}

const storedTheme = readStoredTheme();

if (storedTheme === 'light' || storedTheme === 'dark') {
  globalThis.document.documentElement.setAttribute('data-theme', storedTheme);
}
