import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { ApiTokensFeature } from '../../../application/api-tokens/api-tokens.feature';
import { ToastsFeature } from '../../../application/toasts/toasts.feature';
import { EntityId, Timestamp } from '../../../domain/common/values';
import { ButtonComponent } from '../../design-system/button/button.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { SectionComponent } from '../../design-system/section/section.component';
import { TableColumn, TableComponent } from '../../design-system/table/table.component';
import { LocalizedText } from '../../i18n/localized-text.service';
import { formatDateTime } from '../../../application/common/date-time-format';

@Component({
  selector: 'eink-api-tokens-section',
  imports: [
    TranslocoDirective,
    SectionComponent,
    PanelComponent,
    FieldComponent,
    ButtonComponent,
    TableComponent,
    EmptyStateComponent,
  ],
  templateUrl: './api-tokens-section.component.html',
  styleUrl: './api-tokens-section.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ApiTokensSectionComponent {
  private readonly apiTokens = inject(ApiTokensFeature);
  private readonly toasts = inject(ToastsFeature);
  private readonly localized = inject(LocalizedText);

  protected readonly name = signal('');
  protected readonly submitted = signal(false);
  protected readonly tokens = this.apiTokens.tokens;
  protected readonly createdToken = this.apiTokens.createdToken;
  protected readonly busy = this.apiTokens.busy;

  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { id: 'name', label: this.localized.translate('auth.apiTokens.name') },
    { id: 'keyId', label: this.localized.translate('auth.apiTokens.keyId') },
    { id: 'lastUsed', label: this.localized.translate('auth.apiTokens.lastUsed') },
    {
      id: 'actions',
      label: this.localized.translate('auth.apiTokens.revoke'),
      align: 'end',
      card: 'actions',
    },
  ]);

  protected readonly nameError = computed(() =>
    this.submitted() && this.name().trim() === ''
      ? this.localized.translate('auth.errors.tokenNameRequired')
      : undefined,
  );

  protected readonly loadedTokens = computed(() => {
    const tokens = this.tokens();
    return tokens.status === 'loaded' ? tokens.value : undefined;
  });

  protected readonly loading = computed(() => this.tokens().status === 'loading');

  protected readonly failed = computed(() => this.tokens().status === 'failed');

  constructor() {
    void this.apiTokens.load();
  }

  protected updateName(event: Event): void {
    this.name.set(event.target instanceof HTMLInputElement ? event.target.value : '');
  }

  protected async create(event: Event): Promise<void> {
    event.preventDefault();
    this.submitted.set(true);
    if (this.name().trim() === '') {
      return;
    }
    const created = await this.apiTokens.create(this.name().trim());
    if (created) {
      this.name.set('');
      this.submitted.set(false);
      this.toasts.show({ kind: 'success', messageKey: 'auth.toasts.tokenCreated' });
    }
  }

  protected async revoke(id: EntityId): Promise<void> {
    const revoked = await this.apiTokens.revoke(id);
    if (revoked) {
      this.toasts.show({ kind: 'success', messageKey: 'auth.toasts.tokenRevoked' });
    }
  }

  protected acknowledgeSecret(): void {
    this.apiTokens.forgetCreatedToken();
  }

  protected formatLastUsed(timestamp: Timestamp | null): string {
    if (timestamp === null) {
      return this.localized.translate('auth.apiTokens.neverUsed');
    }
    return formatDateTime(timestamp, this.localized.locale());
  }
}
