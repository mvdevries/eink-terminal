import { ChangeDetectionStrategy, Component } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { PageHeaderComponent } from '../../design-system/page-header/page-header.component';

@Component({
  selector: 'eink-pair-device',
  imports: [TranslocoDirective, PageHeaderComponent],
  templateUrl: './pair-device.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PairDeviceComponent {}
