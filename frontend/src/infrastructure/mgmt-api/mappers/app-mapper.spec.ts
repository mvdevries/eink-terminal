import { AppResponse } from '../generated/models/app-response';
import { toApp, toAppSummary } from './app-mapper';

function appResponse(overrides: Partial<AppResponse> = {}): AppResponse {
  return {
    id: 'app-1',
    slug: 'sample',
    name: 'Sample',
    version: '1.0.0',
    status: 'ok',
    lastError: null,
    views: [{ id: 'view-1', key: 'main', name: 'Main', template: 'full', hasPreview: true }],
    files: ['app.json'],
    settingsSchema: [
      {
        key: 'city',
        label: 'City',
        type: 'string',
        required: true,
        default: 'Sample',
        options: null,
        min: null,
        max: null,
      },
    ],
    secretsSchema: [],
    settings: { city: 'Sample' },
    secretKeysSet: ['token'],
    source: { type: 'zip', originalFileName: 'sample.zip', importedAt: '2026-01-01T10:00:00Z' },
    usedIn: [
      {
        dayPlanId: 'plan-1',
        dayPlanName: 'Weekday',
        blockId: 'block-1',
        slideId: 'slide-1',
        viewKey: 'main',
      },
    ],
    dataTtlSeconds: 300,
    ...overrides,
  };
}

describe('app-mapper', () => {
  it('given an app response when mapped then nested collections are mapped', () => {
    const app = toApp(appResponse());

    expect(app.views).toEqual([
      { id: 'view-1', key: 'main', name: 'Main', template: 'full', hasPreview: true },
    ]);
    expect(app.settingsSchema[0]?.default).toBe('Sample');
    expect(app.source.originalFileName).toBe('sample.zip');
    expect(app.usedIn[0]?.dayPlanName).toBe('Weekday');
    expect(app.secretKeysSet).toEqual(['token']);
  });

  it('given an app without settings when mapped then settings are null', () => {
    const app = toApp(appResponse({ settings: null }));

    expect(app.settings).toBeNull();
  });

  it('given an app summary response when mapped then it matches the domain summary', () => {
    const summary = toAppSummary({
      id: 'app-1',
      slug: 'sample',
      name: 'Sample',
      version: '1.0.0',
      status: 'broken',
      lastError: 'failure',
      viewCount: 2,
      usedInCount: 3,
      templates: ['full', 'half'],
    });

    expect(summary).toEqual({
      id: 'app-1',
      slug: 'sample',
      name: 'Sample',
      version: '1.0.0',
      status: 'broken',
      lastError: 'failure',
      viewCount: 2,
      usedInCount: 3,
      templates: ['full', 'half'],
    });
  });
});
