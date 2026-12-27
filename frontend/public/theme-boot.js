function readStoredTheme() {
  try {
    return globalThis.localStorage.getItem('eink-terminal.theme');
  } catch {
    return null;
  }
}

function applyTheme(theme) {
  const page = globalThis.document;
  page.documentElement.setAttribute('data-theme', theme);
  for (const scheme of ['light', 'dark']) {
    page
      .querySelector(`meta[name="theme-color"][data-theme-color="${scheme}"]`)
      ?.setAttribute('media', scheme === theme ? 'all' : 'not all');
  }
}

const storedTheme = readStoredTheme();

if (storedTheme === 'light' || storedTheme === 'dark') {
  applyTheme(storedTheme);
}
