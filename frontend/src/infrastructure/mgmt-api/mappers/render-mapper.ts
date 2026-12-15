import {
  OnDemandRender,
  Render,
  RenderPage,
  RenderPlacement,
  RenderSummary,
} from '../../../domain/rendering/render';
import { OnDemandRenderRequest } from '../generated/models/on-demand-render-request';
import { RenderPageResponse } from '../generated/models/render-page-response';
import { RenderResponse } from '../generated/models/render-response';
import { RenderSummaryResponse } from '../generated/models/render-summary-response';

function toRenderSummary(response: RenderSummaryResponse): RenderSummary {
  return {
    id: response.id,
    viewId: response.viewId,
    appName: response.appName,
    viewName: response.viewName,
    status: response.status,
    durationMs: response.durationMs,
    createdAt: response.createdAt,
    contentHash: response.contentHash,
    lastUsedAt: response.lastUsedAt,
  };
}

export function toRenderPage(response: RenderPageResponse): RenderPage {
  return { items: response.items.map(toRenderSummary), nextCursor: response.nextCursor };
}

export function toRender(response: RenderResponse): Render {
  return {
    id: response.id,
    viewId: response.viewId,
    slideViewId: response.slideViewId,
    width: response.width,
    height: response.height,
    contentHash: response.contentHash,
    filename: response.filename,
    durationMs: response.durationMs,
    status: response.status,
    error: response.error,
    createdAt: response.createdAt,
    expiresAt: response.expiresAt,
    previousId: response.previousId,
    nextId: response.nextId,
    previousCreatedAt: response.previousCreatedAt,
    nextCreatedAt: response.nextCreatedAt,
    appName: response.appName,
    viewName: response.viewName,
    placement: toPlacement(response),
  };
}

function toPlacement(response: RenderResponse): RenderPlacement | null {
  const { placementDayPlanName, placementStart, placementEnd } = response;
  return placementDayPlanName === null || placementStart === null || placementEnd === null
    ? null
    : { dayPlanName: placementDayPlanName, start: placementStart, end: placementEnd };
}

export function toOnDemandRenderRequest(request: OnDemandRender): OnDemandRenderRequest {
  return {
    slideId: request.slideId,
    slideViewId: request.slideViewId,
    viewId: request.viewId,
    settings: request.settings,
  };
}
