import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  effect,
  inject,
  input,
  signal,
} from '@angular/core';
import { Router } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { RenderDetailFeature } from '../../../application/render-detail/render-detail.feature';
import { formatDateTime, formatTime, sameDay } from '../../../application/common/date-time-format';
import { EntityId } from '../../../domain/common/values';
import { Render } from '../../../domain/rendering/render';
import { Breadcrumb, PageComponent } from '../../design-system/page/page.component';
import { ButtonComponent } from '../../design-system/button/button.component';
import { DevicePreviewComponent } from '../../design-system/device-preview/device-preview.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { PillComponent } from '../../design-system/pill/pill.component';
import { LocalizedText } from '../../i18n/localized-text.service';
import { SectionComponent } from '../../design-system/section/section.component';
import { renderTitle } from '../../../application/renders/render-names';

interface DetailRow {
  readonly labelKey: string;
  readonly value: string;
}

@Component({
  selector: 'eink-render-detail',
  imports: [
    TranslocoDirective,
    PageComponent,
    ButtonComponent,
    DevicePreviewComponent,
    EmptyStateComponent,
    PanelComponent,
    PillComponent,
    SectionComponent,
  ],
  templateUrl: './render-detail.component.html',
  styleUrl: './render-detail.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RenderDetailComponent {
  private readonly feature = inject(RenderDetailFeature);
  private readonly router = inject(Router);
  private readonly text = inject(LocalizedText);
  private readonly imageUrlState = signal<string | undefined>(undefined);
  private currentImageUrl: string | undefined;

  readonly renderId = input<string>();

  protected readonly render = this.feature.render;
  protected readonly image = this.feature.image;
  protected readonly renderingNow = this.feature.renderingNow;
  protected readonly imageUrl = this.imageUrlState.asReadonly();

  protected readonly loadedRender = computed<Render | undefined>(() => {
    const state = this.render();
    return state.status === 'loaded' ? state.value : undefined;
  });

  protected readonly rows = computed<readonly DetailRow[]>(() => {
    const render = this.loadedRender();
    return render === undefined ? [] : this.toRows(render);
  });

  protected readonly title = computed(() => {
    const render = this.loadedRender();
    return render?.appName === null || render === undefined
      ? this.text.translate('rendering.detail.title')
      : renderTitle(render.appName, render.viewName);
  });

  protected readonly breadcrumbs = computed<readonly Breadcrumb[]>(() => {
    const render = this.loadedRender();
    return [
      { label: this.text.translate('rendering.detail.historyCrumb'), route: '/history' },
      {
        label:
          render === undefined
            ? this.text.translate('rendering.detail.title')
            : formatDateTime(render.createdAt, this.text.locale()),
      },
    ];
  });

  protected readonly previousLabel = computed(() =>
    this.neighbourTime(this.loadedRender()?.previousCreatedAt),
  );
  protected readonly nextLabel = computed(() => this.neighbourTime(this.loadedRender()?.nextCreatedAt));

  constructor() {
    const destroyRef = inject(DestroyRef);
    destroyRef.onDestroy(() => {
      this.revokeImageUrl();
    });
    effect(() => {
      const id = this.renderId();
      if (id !== undefined) {
        void this.feature.load(id);
      }
    });
    effect(() => {
      this.syncImageUrl();
    });
  }

  protected retry(): void {
    const id = this.renderId();
    if (id !== undefined) {
      void this.feature.load(id);
    }
  }

  protected goTo(id: EntityId | null): void {
    if (id !== null) {
      void this.router.navigate(['/history', id]);
    }
  }

  protected download(filename: string): void {
    const state = this.image();
    if (state.status !== 'loaded') {
      return;
    }
    const url = URL.createObjectURL(state.value);
    const anchor = document.createElement('a');
    anchor.href = url;
    anchor.download = filename;
    anchor.click();
    URL.revokeObjectURL(url);
  }

  protected async renderNow(render: Render): Promise<void> {
    const id = await this.feature.renderNow({
      slideId: null,
      slideViewId: render.slideViewId,
      viewId: render.viewId,
      settings: null,
    });
    if (id !== undefined) {
      void this.router.navigate(['/history', id]);
    }
  }

  private syncImageUrl(): void {
    const state = this.image();
    this.revokeImageUrl();
    if (state.status === 'loaded') {
      this.currentImageUrl = URL.createObjectURL(state.value);
      this.imageUrlState.set(this.currentImageUrl);
    }
  }

  private revokeImageUrl(): void {
    if (this.currentImageUrl !== undefined) {
      URL.revokeObjectURL(this.currentImageUrl);
      this.currentImageUrl = undefined;
      this.imageUrlState.set(undefined);
    }
  }

  private toRows(render: Render): readonly DetailRow[] {
    const locale = this.text.locale();
    const rows: DetailRow[] = [
      { labelKey: 'rendering.detail.rendered', value: formatDateTime(render.createdAt, locale) },
      {
        labelKey: 'rendering.detail.duration',
        value: this.text.translate('rendering.detail.durationValue', { milliseconds: render.durationMs }),
      },
      {
        labelKey: 'rendering.detail.size',
        value: this.text.translate('rendering.detail.sizeValue', {
          width: render.width,
          height: render.height,
        }),
      },
      { labelKey: 'rendering.detail.file', value: render.filename },
      { labelKey: 'rendering.detail.hash', value: render.contentHash },
      { labelKey: 'rendering.detail.expires', value: formatDateTime(render.expiresAt, locale) },
    ];
    if (render.viewName !== null) {
      rows.push({ labelKey: 'rendering.detail.view', value: render.viewName });
    }
    if (render.placement !== null) {
      const { dayPlanName, start, end } = render.placement;
      rows.push({ labelKey: 'rendering.detail.slide', value: `${dayPlanName} · ${start}–${end}` });
    }
    return rows;
  }

  private neighbourTime(timestamp: string | null | undefined): string | undefined {
    const render = this.loadedRender();
    if (timestamp === null || timestamp === undefined || render === undefined) {
      return undefined;
    }
    const locale = this.text.locale();
    return sameDay(timestamp, render.createdAt)
      ? formatTime(timestamp, locale)
      : formatDateTime(timestamp, locale);
  }
}
