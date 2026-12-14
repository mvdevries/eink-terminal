import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { ViewOption } from '../../../application/block-editor/view-catalog';
import { ScreenDraft } from '../../../application/settings/settings-validation';
import { FieldComponent } from '../../design-system/field/field.component';

interface AppChoice {
  readonly appId: string;
  readonly appName: string;
}

@Component({
  selector: 'eink-screen-choice',
  imports: [TranslocoDirective, FieldComponent],
  templateUrl: './screen-choice.component.html',
  styleUrl: './screen-choice.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ScreenChoiceComponent {
  readonly controlId = input.required<string>();
  readonly label = input.required<string>();
  readonly helpText = input<string>();
  readonly options = input.required<readonly ViewOption[]>();
  readonly value = input.required<ScreenDraft>();
  readonly errorText = input<string>();
  readonly changed = output<ScreenDraft>();

  protected readonly fullScreenOptions = computed(() =>
    this.options().filter((option) => option.template === 'full'),
  );

  protected readonly apps = computed<readonly AppChoice[]>(() => {
    const byId = new Map<string, AppChoice>();
    for (const option of this.fullScreenOptions()) {
      byId.set(option.appId, { appId: option.appId, appName: option.appName });
    }
    return [...byId.values()];
  });

  protected readonly selectedAppId = computed(() => {
    const draft = this.value();
    return draft.appId !== ''
      ? draft.appId
      : (this.fullScreenOptions().find((option) => option.viewId === draft.viewId)?.appId ?? '');
  });

  protected readonly views = computed(() =>
    this.fullScreenOptions().filter((option) => option.appId === this.selectedAppId()),
  );

  protected readonly appMode = computed(() => this.value().mode === 'app');

  protected changeMode(event: Event): void {
    const mode = this.selectValue(event);
    if (mode === 'default' || mode === 'app') {
      this.emit({ ...this.value(), mode });
    }
  }

  protected changeApp(event: Event): void {
    const appId = this.selectValue(event);
    const firstView = this.fullScreenOptions().find((option) => option.appId === appId);
    this.emit({ mode: 'app', appId, viewId: firstView?.viewId ?? '' });
  }

  protected changeView(event: Event): void {
    this.emit({ mode: 'app', appId: this.selectedAppId(), viewId: this.selectValue(event) });
  }

  private emit(draft: ScreenDraft): void {
    this.changed.emit(draft);
  }

  private selectValue(event: Event): string {
    return event.target instanceof HTMLSelectElement ? event.target.value : '';
  }
}
