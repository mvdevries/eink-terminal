import { Page, Route } from '@playwright/test';

interface MockBlock {
  id: string;
  start: string;
  end: string;
  intervalSeconds: number;
  order: number;
  rotation: string;
  slides: unknown[];
}

interface MockPlan {
  id: string;
  name: string;
  blocks: MockBlock[];
}

const WEEKDAYS = ['monday', 'tuesday', 'wednesday', 'thursday', 'friday', 'saturday', 'sunday'];

function json(route: Route, body: unknown, status = 200): Promise<void> {
  return route.fulfill({ status, contentType: 'application/json', body: JSON.stringify(body) });
}

function device(): unknown {
  return {
    id: 'device-1',
    macAddress: '00:00:00:00:00:01',
    name: 'Test device',
    model: 'test-model',
    friendlyId: 'TEST01',
    pairingStatus: 'claimed',
    batteryPercent: null,
    wifiRssi: null,
    firmwareVersion: null,
    lastSeenAt: null,
    refreshRateSeconds: null,
    sleepUntil: null,
    scheduleId: 'schedule-1',
  };
}

function app(): unknown {
  return {
    id: 'app-1',
    slug: 'clock',
    name: 'Clock app',
    version: '1.0.0',
    status: 'ok',
    lastError: null,
    dataTtlSeconds: null,
    files: [],
    secretKeysSet: [],
    secretsSchema: [],
    settings: null,
    settingsSchema: [],
    source: { type: 'zip', originalFileName: 'clock.zip', importedAt: '2026-01-01T00:00:00Z' },
    usedIn: [],
    views: [{ id: 'view-1', key: 'clock', name: 'Clock', template: 'full' }],
  };
}

export async function mockSchedulingApi(page: Page, planName = 'Workday'): Promise<void> {
  const plans: MockPlan[] = [
    {
      id: 'plan-1',
      name: planName,
      blocks: [
        {
          id: 'block-1',
          start: '08:00:00',
          end: '09:00:00',
          intervalSeconds: 300,
          order: 0,
          rotation: 'sequence',
          slides: [],
        },
      ],
    },
  ];
  let days = WEEKDAYS.map((weekday) => ({ weekday, dayPlanId: 'plan-1' }));

  await page.route('**/mgmt/**', async (route) => {
    const request = route.request();
    const path = new URL(request.url()).pathname;
    const method = request.method();
    const body = request.postDataJSON() as Record<string, unknown> | null;
    const planMatch = /\/day-plans\/([^/]+)(\/.*)?$/.exec(path);
    const plan = plans.find((candidate) => candidate.id === planMatch?.[1]);

    if (path.endsWith('/mgmt/devices') && method === 'GET') return json(route, [device()]);
    if (path.endsWith('/schedule') && method === 'GET')
      return json(route, { id: 'schedule-1', deviceId: 'device-1', days });
    if (path.endsWith('/mgmt/apps') && method === 'GET') {
      return json(route, [
        {
          id: 'app-1',
          slug: 'clock',
          name: 'Clock app',
          version: '1.0.0',
          status: 'ok',
          lastError: null,
          viewCount: 1,
        },
      ]);
    }
    if (path.endsWith('/mgmt/apps/app-1')) return json(route, app());
    if (path.endsWith('/schedules/schedule-1/days') && method === 'PUT') {
      days = (body?.['days'] ?? days) as typeof days;
      return json(route, { id: 'schedule-1', deviceId: 'device-1', days });
    }
    if (path.endsWith('/schedules/schedule-1/day-plans') && method === 'GET') {
      return json(
        route,
        plans.map((item) => ({ id: item.id, name: item.name, usedOn: [] })),
      );
    }
    if (path.endsWith('/schedules/schedule-1/day-plans') && method === 'POST') {
      const created = { id: `plan-${String(plans.length + 1)}`, name: String(body?.['name']), blocks: [] };
      plans.push(created);
      return json(route, created, 201);
    }
    if (plan !== undefined && planMatch?.[2] === undefined && method === 'GET') return json(route, plan);
    if (plan !== undefined && planMatch?.[2] === '/blocks' && method === 'POST') {
      plan.blocks.push({
        id: 'block-2',
        order: 1,
        slides: [],
        ...(body as Omit<MockBlock, 'id' | 'order' | 'slides'>),
      });
      return json(route, plan, 201);
    }
    if (plan !== undefined && planMatch?.[2]?.endsWith('/slides') && method === 'POST') {
      plan.blocks[0]?.slides.push({
        id: 'slide-1',
        order: 0,
        layout: body?.['layout'],
        views: [{ id: 'slide-view-1', position: 'full', viewId: 'view-1', settings: null }],
      });
      return json(route, plan, 201);
    }
    return route.fulfill({ status: 404, contentType: 'application/json', body: '{"code":"notFound"}' });
  });
}
