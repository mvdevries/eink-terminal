import { Routes } from '@angular/router';
import { DeviceDetailComponent } from './device-detail.component';

export const deviceDetailRoutes: Routes = [
  { path: '', component: DeviceDetailComponent },
  { path: ':id', component: DeviceDetailComponent },
];
