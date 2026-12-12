import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  computed,
  effect,
  inject,
  input,
  signal,
  untracked,
} from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { DeviceDetailFeature } from '../../../application/device-detail/device-detail.feature';
import {
  LogLevelFilter,
  TextDescriptor,
  batteryDescriptor,
  deviceDisplayName,
  deviceHealth,
  elapsedDescriptor,
  formatClock,
  formatTimestamp,
  healthTone,
  refreshRateDescriptor,
  wifiDescriptor,
} from '../../../application/devices/device-status';
import { DevicesFeature } from '../../../application/devices/devices.feature';
import { Clock } from '../../../application/interfaces/clock';
import { LanguageProvider } from '../../../application/interfaces/language-provider';
import { LocalizedText } from '../../i18n/localized-text.service';
import { ButtonComponent } from '../../design-system/button/button.component';
import { DevicePreviewComponent } from '../../design-system/device-preview/device-preview.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { PillComponent } from '../../design-system/pill/pill.component';
import { SectionComponent } from '../../design-system/section/section.component';
import { TableColumn, TableComponent } from '../../design-system/table/table.component';

export const LOG_LEVEL_FILTERS: readonly LogLevelFilter[] = ['all', 'info', 'warn', 'error'];

export interface LogRow {
  readonly id: string;
  readonly time: string;
  readonly level: string;
  readonly message: string;
}

export interface DetailStat {
  readonly id: string;
  readonly labelKey: string;
  readonly value: TextDescriptor | undefined;
  readonly text: string | undefined;
}

@Component({
  selector: 'eink-device-detail',
  imports: [
    TranslocoDirective,
    RouterLink,
    ButtonComponent,
    DevicePreviewComponent,
    EmptyStateComponent,
    FieldComponent,
    PageHeaderComponent,
    PanelComponent,
    PillComponent,
    SectionComponent,
    TableComponent,
  ],
  templateUrl: './device-detail.component.html',
  styleUrl: './device-detail.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class DeviceDetailComponent {
  private readonly feature = inject(DeviceDetailFeature);
  private readonly devicesFeature = inject(DevicesFeature);
  private readonly router = inject(Router);
  private readonly clock = inject(Clock);
  private readonly languageProvider = inject(LanguageProvider);
  private readonly text = inject(LocalizedText);

  readonly id = input<string>();

  protected readonly device = this.feature.device;
  protected readonly display = this.feature.currentDisplay;
  protected readonly logs = this.feature.logs;
  protected readonly previewUrl = this.feature.previewUrl;
  protected readonly level = this.feature.level;
  protected readonly renaming = this.feature.renaming;
  protected readonly removing = this.feature.removing;
  protected readonly actionError = this.feature.actionError;
  protected readonly levels = LOG_LEVEL_FILTERS;
  protected readonly nameDraft = signal('');
  protected readonly confirmingDelete = signal(false);
  protected readonly noDevice = signal(false);

  protected readonly loadedDevice = computed(() => {
    const state = this.device();
    return state.status === 'loaded' ? state.value : undefined;
  });

  protected readonly errorKind = computed(() => {
    const state = this.device();
    return state.status === 'failed' ? state.error.kind : 'unexpected';
  });

  protected readonly logsErrorKind = computed(() => {
    const state = this.logs();
    return state.status === 'failed' ? state.error.kind : 'unexpected';
  });

  protected readonly actionErrorKey = computed(() => {
    const error = this.actionError();
    if (error === undefined) {
      return undefined;
    }
    if (error.code === 'device.name_required') {
      return 'devices.detail.renameRequired';
    }
    if (error.code === 'device.name_too_long') {
      return 'devices.detail.renameTooLong';
    }
    return `errors.${error.kind}`;
  });

  protected readonly title = computed(() => {
    const state = this.device();
    return state.status === 'loaded' ? deviceDisplayName(state.value) : undefined;
  });

  protected readonly health = computed(() => {
    const state = this.device();
    return state.status === 'loaded' ? deviceHealth(state.value, this.clock.now()) : undefined;
  });

  protected readonly healthVariant = computed(() => {
    const health = this.health();
    return health === undefined ? 'default' : healthTone(health);
  });

  protected readonly renderedAt = computed(() => {
    const state = this.display();
    return state.status === 'loaded'
      ? formatClock(state.value.renderedAt, this.languageProvider.activeLanguage())
      : undefined;
  });

  protected readonly stats = computed<readonly DetailStat[]>(() => {
    const state = this.device();
    if (state.status !== 'loaded') {
      return [];
    }
    const device = state.value;
    const locale = this.languageProvider.activeLanguage();
    const now = this.clock.now();
    return [
      {
        id: 'battery',
        labelKey: 'devices.detail.battery',
        value: batteryDescriptor(device.batteryPercent),
        text: undefined,
      },
      {
        id: 'wifi',
        labelKey: 'devices.detail.wifi',
        value: wifiDescriptor(device.wifiRssi),
        text: undefined,
      },
      {
        id: 'firmware',
        labelKey: 'devices.detail.firmware',
        value: undefined,
        text: device.firmwareVersion ?? undefined,
      },
      {
        id: 'refresh',
        labelKey: 'devices.detail.refreshRate',
        value: refreshRateDescriptor(device.refreshRateSeconds),
        text: undefined,
      },
      {
        id: 'lastSeen',
        labelKey: 'devices.detail.lastSeen',
        value: elapsedDescriptor(device.lastSeenAt, now),
        text: undefined,
      },
      {
        id: 'sleep',
        labelKey: 'devices.detail.sleepUntil',
        value: device.sleepUntil === null ? { key: 'devices.detail.notSleeping' } : undefined,
        text: formatTimestamp(device.sleepUntil, locale),
      },
    ];
  });

  protected readonly logRows = computed<readonly LogRow[]>(() => {
    const locale = this.languageProvider.activeLanguage();
    return this.feature.shownLogs().map((log) => ({
      id: log.id,
      time: formatTimestamp(log.timestamp, locale) ?? log.timestamp,
      level: log.level,
      message: log.message,
    }));
  });

  protected readonly columns = computed<readonly TableColumn[]>(() => [
    { id: 'time', label: this.text.translate('devices.detail.logs.time') },
    { id: 'level', label: this.text.translate('devices.detail.logs.level') },
    { id: 'message', label: this.text.translate('devices.detail.logs.message') },
  ]);

  constructor() {
    inject(DestroyRef).onDestroy(() => {
      this.feature.release();
    });
    effect(() => {
      const id = this.id();
      untracked(() => void this.open(id));
    });
    effect(() => {
      const state = this.device();
      if (state.status === 'loaded') {
        untracked(() => {
          this.nameDraft.set(state.value.name ?? '');
        });
      }
    });
  }

  protected updateName(event: Event): void {
    if (event.target instanceof HTMLInputElement) {
      this.nameDraft.set(event.target.value);
    }
  }

  protected chooseLevel(event: Event): void {
    if (event.target instanceof HTMLSelectElement) {
      this.feature.setLevel(this.toLevel(event.target.value));
    }
  }

  protected submitRename(event: Event): void {
    event.preventDefault();
    void this.feature.rename(this.nameDraft());
  }

  protected askDelete(): void {
    this.confirmingDelete.set(true);
  }

  protected cancelDelete(): void {
    this.confirmingDelete.set(false);
  }

  protected async confirmDelete(): Promise<void> {
    if (await this.feature.remove()) {
      await this.router.navigate(['/overview']);
    }
  }

  protected retry(): void {
    void this.open(this.id());
  }

  private toLevel(value: string): LogLevelFilter {
    return LOG_LEVEL_FILTERS.find((level) => level === value) ?? 'all';
  }

  private async open(id: string | undefined): Promise<void> {
    this.confirmingDelete.set(false);
    if (id !== undefined) {
      this.noDevice.set(false);
      await this.feature.load(id);
      return;
    }
    await this.openFirstClaimedDevice();
  }

  private async openFirstClaimedDevice(): Promise<void> {
    await this.devicesFeature.load();
    const first = this.devicesFeature.claimedDevices()[0];
    if (first === undefined) {
      this.noDevice.set(true);
      return;
    }
    await this.router.navigate(['/device', first.id], { replaceUrl: true });
  }
}
