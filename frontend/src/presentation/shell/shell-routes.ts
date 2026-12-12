export const BARE_PATHS: readonly string[] = ['/setup', '/sign-in'];

export function isBareUrl(url: string): boolean {
  const path = url.split(/[?#]/)[0] ?? '';
  return BARE_PATHS.includes(path);
}
