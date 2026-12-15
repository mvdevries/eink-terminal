import { toOnDemandRenderRequest, toRender, toRenderPage } from './render-mapper';

describe('render-mapper', () => {
  it('given a render page response when mapped then items and cursor are mapped', () => {
    const page = toRenderPage({
      items: [
        {
          id: 'render-1',
          viewId: 'view-1',
          appName: 'Sample',
          viewName: 'Main',
          status: 'ok',
          durationMs: 120,
          createdAt: '2026-01-01T10:00:00Z',
          contentHash: 'hash-1',
          lastUsedAt: '2026-01-01T10:30:00Z',
        },
      ],
      nextCursor: 'cursor-2',
    });

    expect(page.nextCursor).toBe('cursor-2');
    expect(page.items).toEqual([
      {
        id: 'render-1',
        viewId: 'view-1',
        appName: 'Sample',
        viewName: 'Main',
        status: 'ok',
        durationMs: 120,
        createdAt: '2026-01-01T10:00:00Z',
        contentHash: 'hash-1',
        lastUsedAt: '2026-01-01T10:30:00Z',
      },
    ]);
  });

  it('given a render response when mapped then every field is carried over', () => {
    const response = {
      id: 'render-1',
      viewId: null,
      slideViewId: 'slide-view-1',
      width: 800,
      height: 480,
      contentHash: 'hash',
      filename: 'render.png',
      durationMs: 90,
      status: 'failed' as const,
      error: 'timeout',
      createdAt: '2026-01-01T10:00:00Z',
      expiresAt: '2026-01-08T10:00:00Z',
      previousId: null,
      nextId: 'render-2',
      previousCreatedAt: null,
      nextCreatedAt: '2026-01-01T10:05:00Z',
      appName: 'Weather',
      viewName: 'Today',
      placementDayPlanName: 'Workday',
      placementStart: '07:00',
      placementEnd: '12:00',
    };

    const render = toRender(response);

    expect(render).toEqual({
      id: 'render-1',
      viewId: null,
      slideViewId: 'slide-view-1',
      width: 800,
      height: 480,
      contentHash: 'hash',
      filename: 'render.png',
      durationMs: 90,
      status: 'failed',
      error: 'timeout',
      createdAt: '2026-01-01T10:00:00Z',
      expiresAt: '2026-01-08T10:00:00Z',
      previousId: null,
      nextId: 'render-2',
      previousCreatedAt: null,
      nextCreatedAt: '2026-01-01T10:05:00Z',
      appName: 'Weather',
      viewName: 'Today',
      placement: { dayPlanName: 'Workday', start: '07:00', end: '12:00' },
    });
  });

  it('given a render without placement when mapped then it has no placement', () => {
    const render = toRender({
      id: 'render-1',
      viewId: null,
      slideViewId: null,
      width: 800,
      height: 480,
      contentHash: 'hash',
      filename: 'render.png',
      durationMs: 90,
      status: 'ok',
      error: null,
      createdAt: '2026-01-01T10:00:00Z',
      expiresAt: '2026-01-08T10:00:00Z',
      previousId: null,
      nextId: null,
      previousCreatedAt: null,
      nextCreatedAt: null,
      appName: null,
      viewName: null,
      placementDayPlanName: null,
      placementStart: null,
      placementEnd: null,
    });

    expect(render.placement).toBeNull();
  });

  it('given an on demand render when mapped then it becomes a request', () => {
    const request = toOnDemandRenderRequest({
      slideId: 'slide-1',
      slideViewId: null,
      viewId: 'view-1',
      settings: { a: 1 },
    });

    expect(request).toEqual({
      slideId: 'slide-1',
      slideViewId: null,
      viewId: 'view-1',
      settings: { a: 1 },
    });
  });
});
