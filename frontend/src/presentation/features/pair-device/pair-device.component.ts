import { ChangeDetectionStrategy, Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { TranslocoDirective } from '@jsverse/transloco';
import { elapsedDescriptor, TextDescriptor } from '../../../application/devices/device-status';
import { Clock } from '../../../application/interfaces/clock';
import { PairingFeature } from '../../../application/pairing/pairing.feature';
import { ButtonComponent } from '../../design-system/button/button.component';
import { FieldComponent } from '../../design-system/field/field.component';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';
import { PanelComponent } from '../../design-system/panel/panel.component';

export interface PendingRow {
  readonly id: string;
  readonly macAddress: string;
  readonly friendlyId: string;
  readonly version: string;
  readonly seen: TextDescriptor;
  readonly selected: boolean;
}

@Component({
  selector: 'eink-pair-device',
  imports: [
    TranslocoDirective,
    RouterLink,
    ButtonComponent,
    FieldComponent,
    PageHeaderComponent,
    PanelComponent,
  ],
  templateUrl: './pair-device.component.html',
  styleUrl: './pair-device.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PairDeviceComponent {
  private readonly feature = inject(PairingFeature);
  private readonly router = inject(Router);
  private readonly clock = inject(Clock);
  private readonly selectedId = signal<string | undefined>(undefined);

  protected readonly pending = this.feature.pendingDevices;
  protected readonly setupAddress = this.feature.setupAddress;
  protected readonly claimed = this.feature.claimedDevice;
  protected readonly claiming = this.feature.claiming;
  protected readonly claimError = this.feature.claimError;
  protected readonly name = signal('');
  protected readonly copied = signal(false);

  protected readonly pendingErrorKind = computed(() => {
    const state = this.pending();
    return state.status === 'failed' ? state.error.kind : 'unexpected';
  });

  protected readonly rows = computed<readonly PendingRow[]>(() => {
    const state = this.pending();
    if (state.status !== 'loaded') {
      return [];
    }
    const active = this.activeId();
    const now = this.clock.now();
    return state.value.map((device) => ({
      id: device.id,
      macAddress: device.macAddress,
      friendlyId: device.friendlyId,
      version: device.firmwareVersion ?? '',
      seen: elapsedDescriptor(device.lastSeenAt, now),
      selected: device.id === active,
    }));
  });

  protected readonly activeId = computed(() => {
    const state = this.pending();
    if (state.status !== 'loaded') {
      return undefined;
    }
    const chosen = this.selectedId();
    const stillPending = state.value.some((device) => device.id === chosen);
    return stillPending ? chosen : state.value[0]?.id;
  });

  protected readonly claimErrorKey = computed(() => {
    const error = this.claimError();
    if (error === undefined) {
      return undefined;
    }
    if (error.code === 'device.name_required') {
      return 'devices.pair.step3.nameRequired';
    }
    if (error.code === 'device.name_too_long') {
      return 'devices.pair.step3.nameTooLong';
    }
    return `errors.${error.kind}`;
  });

  constructor() {
    void this.feature.load();
    inject(DestroyRef).onDestroy(() => {
      this.feature.stop();
    });
  }

  protected select(id: string): void {
    this.selectedId.set(id);
  }

  protected updateName(event: Event): void {
    if (event.target instanceof HTMLInputElement) {
      this.name.set(event.target.value);
    }
  }

  protected async copyAddress(): Promise<void> {
    const address = this.setupAddress();
    if (address === undefined) {
      return;
    }
    await navigator.clipboard.writeText(address);
    this.copied.set(true);
  }

  protected submitClaim(event: Event): void {
    event.preventDefault();
    const id = this.activeId();
    if (id !== undefined) {
      void this.claim(id);
    }
  }

  protected async finish(): Promise<void> {
    const device = this.claimed();
    if (device !== undefined) {
      await this.router.navigate(['/device', device.id]);
    }
  }

  private async claim(id: string): Promise<void> {
    if (await this.feature.claim(id, this.name())) {
      this.name.set('');
    }
  }
}
