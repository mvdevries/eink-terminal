export function distinctViewName(appName: string | null, viewName: string | null): string | null {
  return viewName === null || viewName === appName ? null : viewName;
}

export function renderTitle(appName: string, viewName: string | null): string {
  const view = distinctViewName(appName, viewName);
  return view === null ? appName : `${appName} · ${view}`;
}
