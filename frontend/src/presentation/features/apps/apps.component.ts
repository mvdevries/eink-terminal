import { ChangeDetectionStrategy, Component, computed, inject, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { appErrorKey } from '../../../application/apps/app-errors';
import { AppsFeature } from '../../../application/apps/apps.feature';
import { AppSummary } from '../../../domain/apps/app';
import { ButtonComponent } from '../../design-system/button/button.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { PillComponent } from '../../design-system/pill/pill.component';
import { TableColumn, TableComponent } from '../../design-system/table/table.component';
import { LocalizedText } from '../../i18n/localized-text.service';

@Component({
  selector: 'eink-apps',
  imports: [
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

  protected readonly errorKey = appErrorKey;

  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { id: 'app', label: this.localized.translate('apps.list.app') },
    { id: 'views', label: this.localized.translate('apps.list.views') },
    { id: 'usedIn', label: this.localized.translate('apps.list.usedIn') },
    { id: 'version', label: this.localized.translate('apps.list.version') },
    { id: 'status', label: this.localized.translate('apps.list.status'), align: 'end' },
  ]);

  ngOnInit(): void {
    void this.feature.load();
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
