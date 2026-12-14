import { ChangeDetectionStrategy, Component, computed, effect, inject, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { AppsFeature } from '../../../application/apps/apps.feature';
import { AppSummary } from '../../../domain/apps/app';
import { ButtonComponent } from '../../design-system/button/button.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { PillComponent } from '../../design-system/pill/pill.component';
import { TableColumn, TableComponent } from '../../design-system/table/table.component';
import { LocalizedText } from '../../i18n/localized-text.service';

import { DevicePreviewComponent } from '../../design-system/device-preview/device-preview.component';
import { ViewCatalog } from '../../../application/block-editor/view-catalog';
import { ViewPreviews, previewsByApp } from '../../../application/block-editor/view-previews';
import { EntityId } from '../../../domain/common/values';

@Component({
  selector: 'eink-apps',
  imports: [
    DevicePreviewComponent,
    TranslocoDirective,
    RouterLink,
    PageHeaderComponent,
    ButtonComponent,
    EmptyStateComponent,
    PanelComponent,
    PillComponent,
    TableComponent,
  ],
  templateUrl: './apps.component.html',
  styleUrl: './apps.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppsComponent implements OnInit {
  protected readonly feature = inject(AppsFeature);
  private readonly router = inject(Router);
  private readonly localized = inject(LocalizedText);
  private readonly catalog = inject(ViewCatalog);
  private readonly previews = inject(ViewPreviews);

  protected readonly previewOfApp = computed<ReadonlyMap<EntityId, string>>(() => {
    const options = this.catalog.options();
    return options.status === 'loaded' ? previewsByApp(options.value, this.previews.byViewId()) : new Map();
  });

  constructor() {
    effect(() => {
      const options = this.catalog.options();
      if (options.status === 'loaded') {
        void this.previews.load(options.value);
      }
    });
  }

  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { id: 'app', label: this.localized.translate('apps.list.app') },
    { id: 'views', label: this.localized.translate('apps.list.views') },
    { id: 'usedIn', label: this.localized.translate('apps.list.usedIn') },
    { id: 'version', label: this.localized.translate('apps.list.version') },
    { id: 'status', label: this.localized.translate('apps.list.status'), align: 'end' },
  ]);

  ngOnInit(): void {
    void this.feature.load();
    void this.catalog.load();
  }

  protected reload(): void {
    void this.feature.load();
  }

  protected async chooseFile(event: Event): Promise<void> {
    const input = event.target;
    if (!(input instanceof HTMLInputElement)) {
      return;
    }
    const file = input.files?.item(0);
    input.value = '';
    if (file === null || file === undefined) {
      return;
    }
    const id = await this.feature.upload({ fileName: file.name, content: file });
    if (id !== undefined) {
      await this.router.navigate(['/apps', id]);
    }
  }

  protected isBroken(app: AppSummary): boolean {
    return app.status === 'broken';
  }
}
