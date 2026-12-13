import { Routes } from '@angular/router';
import { DeviceDetailComponent } from './device-detail.component';

export const deviceDetailRoutes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: '/overview' },
  { path: ':id', component: DeviceDetailComponent },
];
