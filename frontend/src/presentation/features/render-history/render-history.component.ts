import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  effect,
  inject,
  signal,
} from '@angular/core';
import { Router } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { AppsFeature } from '../../../application/apps/apps.feature';
import { formatPeriod } from '../../../application/common/date-time-format';
import { RendersFeature } from '../../../application/renders/renders.feature';
import { EntityId } from '../../../domain/common/values';
import { RenderQuery, RenderStatus } from '../../../domain/rendering/render';
import { ButtonComponent } from '../../design-system/button/button.component';
import { ChoiceComponent } from '../../design-system/choice/choice.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PageComponent } from '../../design-system/page/page.component';
import { PillVariant } from '../../design-system/pill/pill.component';
import { RenderCardComponent } from '../../design-system/render-card/render-card.component';
import { LocalizedText } from '../../i18n/localized-text.service';

export const ALL_APPS = '';

interface RenderCardModel {
  readonly id: EntityId;
  readonly timeLabel: string;
  readonly statusKey: string;
  readonly statusVariant: PillVariant;
  readonly title: string;
  readonly meta: string;
  readonly imageAlt: string;
  readonly imageUrl: string | undefined;
}

import { RenderRun, collapseRepeatedRenders } from '../../../application/renders/render-runs';
import { distinctViewName } from '../../../application/renders/render-names';
@Component({
  selector: 'eink-render-history',
  imports: [
    TranslocoDirective,
    PageComponent,
    RenderCardComponent,
    FieldComponent,
    ChoiceComponent,
    ButtonComponent,
    EmptyStateComponent,
  ],
  templateUrl: './render-history.component.html',
  styleUrl: './render-history.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RenderHistoryComponent {
  private readonly rendersFeature = inject(RendersFeature);
  private readonly appsFeature = inject(AppsFeature);
  private readonly router = inject(Router);
  private readonly text = inject(LocalizedText);
  private readonly thumbnailUrls = signal<ReadonlyMap<EntityId, string>>(new Map());
  private readonly createdUrls = new Map<EntityId, string>();

  protected readonly renders = this.rendersFeature.renders;
  protected readonly hasMore = this.rendersFeature.hasMore;
  protected readonly loadingMore = this.rendersFeature.loadingMore;
  protected readonly selectedAppId = signal(ALL_APPS);
  protected readonly onlyErrors = signal(false);

  protected readonly appOptions = computed(() => {
    const apps = this.appsFeature.apps();
    return apps.status === 'loaded' ? apps.value : [];
  });

  protected readonly hasFilter = computed(() => this.selectedAppId() !== ALL_APPS || this.onlyErrors());

  protected readonly cards = computed<readonly RenderCardModel[]>(() => {
    const renders = this.renders();
    if (renders.status !== 'loaded') {
      return [];
    }
    const urls = this.thumbnailUrls();
    return collapseRepeatedRenders(renders.value).map((run) => this.toCard(run, urls.get(run.summary.id)));
  });

  constructor() {
    inject(DestroyRef).onDestroy(() => {
      this.revokeUrls();
    });
    void this.appsFeature.load();
    void this.rendersFeature.load({});
    effect(() => {
      this.loadMissingImages();
    });
    effect(() => {
      this.createUrlsForImages();
    });
  }

  protected applyFilters(): void {
    void this.rendersFeature.load(this.currentQuery());
  }

  protected selectApp(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLSelectElement) {
      this.selectedAppId.set(target.value);
      this.applyFilters();
    }
  }

  protected setOnlyErrors(checked: boolean): void {
    this.onlyErrors.set(checked);
    this.applyFilters();
  }

  protected loadMore(): void {
    void this.rendersFeature.loadMore();
  }

  protected open(id: EntityId): void {
    void this.router.navigate(['/history', id]);
  }

  protected retry(): void {
    this.applyFilters();
  }

  private currentQuery(): RenderQuery {
    const appId = this.selectedAppId();
    const status: RenderStatus | undefined = this.onlyErrors() ? 'failed' : undefined;
    return { appId: appId === ALL_APPS ? undefined : appId, status };
  }

  private loadMissingImages(): void {
    const renders = this.renders();
    if (renders.status !== 'loaded') {
      return;
    }
    renders.value
      .filter((summary) => summary.status === 'ok')
      .forEach((summary) => void this.rendersFeature.loadImage(summary.id));
  }

  private createUrlsForImages(): void {
    const images = this.rendersFeature.images();
    let created = false;
    for (const [id, blob] of images) {
      if (!this.createdUrls.has(id)) {
        this.createdUrls.set(id, URL.createObjectURL(blob));
        created = true;
      }
    }
    if (created) {
      this.thumbnailUrls.set(new Map(this.createdUrls));
    }
  }

  private revokeUrls(): void {
    this.createdUrls.forEach((url) => {
      URL.revokeObjectURL(url);
    });
    this.createdUrls.clear();
  }

  private toCard(run: RenderRun, imageUrl: string | undefined): RenderCardModel {
    const summary = run.summary;
    const failed = summary.status === 'failed';
    const title = summary.appName ?? this.text.translate('rendering.history.unknownApp');
    const viewName = distinctViewName(
      title,
      summary.viewName ?? this.text.translate('rendering.history.unknownView'),
    );
    const duration = this.text.translate('rendering.history.duration', { milliseconds: summary.durationMs });
    return {
      id: summary.id,
      timeLabel: formatPeriod(run.from, run.until, this.text.locale()),
      statusKey: failed ? 'rendering.history.statusFailed' : 'rendering.history.statusOk',
      statusVariant: failed ? 'error' : 'ok',
      title,
      meta: viewName === null ? duration : `${viewName} · ${duration}`,
      imageAlt: this.text.translate('rendering.history.thumbnailAlt', { name: title }),
      imageUrl,
    };
  }
}
