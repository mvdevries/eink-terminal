import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import {
  TextDescriptor,
  batteryDescriptor,
  deviceDisplayName,
  HealthTone,
  deviceHealth,
  healthTone,
  elapsedDescriptor,
  nextRefreshDescriptor,
  DisplayState,
  displayState,
} from '../../../application/devices/device-status';
import { DevicesFeature } from '../../../application/devices/devices.feature';
import { Clock } from '../../../application/interfaces/clock';
import { LanguageProvider } from '../../../application/interfaces/language-provider';
import { Device } from '../../../domain/devices/device';
import { ButtonComponent } from '../../design-system/button/button.component';
import { DevicePreviewComponent } from '../../design-system/device-preview/device-preview.component';
import { EmptyStateComponent } from '../../design-system/empty-state/empty-state.component';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';
import { PanelComponent } from '../../design-system/panel/panel.component';
import { PillComponent } from '../../design-system/pill/pill.component';
import { SectionComponent } from '../../design-system/section/section.component';

export interface OverviewCard {
  readonly id: string;
  readonly name: string;
  readonly model: string;
  readonly health: string;
  readonly healthVariant: HealthTone;
  readonly battery: TextDescriptor;
  readonly nextRefresh: TextDescriptor;
  readonly lastSeen: TextDescriptor;
  readonly previewUrl: string | undefined;
  readonly state: DisplayState | undefined;
}

@Component({
  selector: 'eink-overview',
  imports: [
    TranslocoDirective,
    RouterLink,
    ButtonComponent,
    DevicePreviewComponent,
    EmptyStateComponent,
    PageHeaderComponent,
    PanelComponent,
    PillComponent,
    SectionComponent,
  ],
  templateUrl: './overview.component.html',
  styleUrl: './overview.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OverviewComponent {
  private readonly feature = inject(DevicesFeature);
  private readonly clock = inject(Clock);
  private readonly languageProvider = inject(LanguageProvider);

  protected readonly devices = this.feature.devices;
  protected readonly pendingCount = computed(() => this.feature.pendingDevices().length);
  protected readonly cards = computed(() =>
    this.feature.claimedDevices().map((device) => this.toCard(device)),
  );

  constructor() {
    void this.feature.load();
    inject(DestroyRef).onDestroy(() => {
      this.feature.release();
    });
  }

  protected retry(): void {
    void this.feature.load();
  }

  private toCard(device: Device): OverviewCard {
    const now = this.clock.now();
    const health = deviceHealth(device, now);
    return {
      id: device.id,
      name: deviceDisplayName(device),
      model: device.model,
      health,
      healthVariant: healthTone(health),
      battery: batteryDescriptor(device.batteryPercent),
      nextRefresh: nextRefreshDescriptor(device, now),
      lastSeen: elapsedDescriptor(device.lastSeenAt, now),
      previewUrl: this.feature.previewUrls().get(device.id),
      state: displayState(this.feature.displays().get(device.id), this.languageProvider.activeLanguage()),
    };
  }
}
