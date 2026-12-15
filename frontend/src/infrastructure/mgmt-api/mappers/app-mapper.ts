import { App, AppSummary, SettingField, UsedIn, View } from '../../../domain/apps/app';
import { AppResponse } from '../generated/models/app-response';
import { AppSummaryResponse } from '../generated/models/app-summary-response';
import { SettingFieldResponse } from '../generated/models/setting-field-response';
import { UsedInResponse } from '../generated/models/used-in-response';
import { ViewResponse } from '../generated/models/view-response';
import { toNullableJsonValue } from './json-value-mapper';

export function toAppSummary(response: AppSummaryResponse): AppSummary {
  return {
    id: response.id,
    slug: response.slug,
    name: response.name,
    version: response.version,
    status: response.status,
    lastError: response.lastError,
    viewCount: response.viewCount,
    templates: response.templates,
    usedInCount: response.usedInCount,
  };
}

function toView(response: ViewResponse): View {
  return {
    id: response.id,
    key: response.key,
    name: response.name,
    template: response.template,
    hasPreview: response.hasPreview,
  };
}

function toSettingField(response: SettingFieldResponse): SettingField {
  return {
    key: response.key,
    label: response.label,
    type: response.type,
    required: response.required,
    default: toNullableJsonValue(response.default),
    options: response.options,
    min: response.min,
    max: response.max,
  };
}

function toUsedIn(response: UsedInResponse): UsedIn {
  return {
    dayPlanId: response.dayPlanId,
    dayPlanName: response.dayPlanName,
    blockId: response.blockId,
    slideId: response.slideId,
    viewKey: response.viewKey,
  };
}

export function toApp(response: AppResponse): App {
  return {
    id: response.id,
    slug: response.slug,
    name: response.name,
    version: response.version,
    status: response.status,
    lastError: response.lastError,
    views: response.views.map(toView),
    files: response.files,
    settingsSchema: response.settingsSchema.map(toSettingField),
    secretsSchema: response.secretsSchema.map(toSettingField),
    settings: toNullableJsonValue(response.settings),
    secretKeysSet: response.secretKeysSet,
    source: {
      type: response.source.type,
      originalFileName: response.source.originalFileName,
      importedAt: response.source.importedAt,
    },
    usedIn: response.usedIn.map(toUsedIn),
    dataTtlSeconds: response.dataTtlSeconds,
  };
}
