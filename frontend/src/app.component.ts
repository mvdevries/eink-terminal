import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AppShellComponent } from './presentation/shell/app-shell.component';
import { ToastHostComponent } from './presentation/shell/toast-host/toast-host.component';

@Component({
  selector: 'eink-root',
  imports: [RouterOutlet, AppShellComponent, ToastHostComponent],
  templateUrl: './app.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AppComponent {}
