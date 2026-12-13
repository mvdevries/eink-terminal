import { Routes } from '@angular/router';
import { authGuard } from './presentation/auth/auth.guard';

export const routes: Routes = [
  {
    path: 'setup',
    title: 'shell.titles.setup',
    loadChildren: () => import('./presentation/features/setup/setup.routes').then((m) => m.setupRoutes),
  },
  {
    path: 'sign-in',
    title: 'shell.titles.signIn',
    loadChildren: () => import('./presentation/features/sign-in/sign-in.routes').then((m) => m.signInRoutes),
  },
  {
    path: '',
    canActivateChild: [authGuard],
    children: [
      {
        path: 'overview',
        title: 'shell.titles.overview',
        loadChildren: () =>
          import('./presentation/features/overview/overview.routes').then((m) => m.overviewRoutes),
      },
      {
        path: 'device/pair',
        title: 'shell.titles.pairDevice',
        loadChildren: () =>
          import('./presentation/features/pair-device/pair-device.routes').then((m) => m.pairDeviceRoutes),
      },
      {
        path: 'device',
        title: 'shell.titles.device',
        loadChildren: () =>
          import('./presentation/features/device-detail/device-detail.routes').then(
            (m) => m.deviceDetailRoutes,
          ),
      },
      {
        path: 'schedule/blocks/:blockId/slides/new',
        title: 'shell.titles.addSlide',
        loadChildren: () =>
          import('./presentation/features/add-slide/add-slide.routes').then((m) => m.addSlideRoutes),
      },
      {
        path: 'schedule/blocks/:blockId',
        title: 'shell.titles.block',
        loadChildren: () =>
          import('./presentation/features/block-editor/block-editor.routes').then((m) => m.blockEditorRoutes),
      },
      {
        path: 'schedule/day-plans',
        title: 'shell.titles.dayPlans',
        loadChildren: () =>
          import('./presentation/features/day-plans/day-plans.routes').then((m) => m.dayPlansRoutes),
      },
      {
        path: 'schedule',
        title: 'shell.titles.schedule',
        loadChildren: () =>
          import('./presentation/features/schedule/schedule.routes').then((m) => m.scheduleRoutes),
      },
      {
        path: 'apps/:appId',
        title: 'shell.titles.appDetail',
        loadChildren: () =>
          import('./presentation/features/app-detail/app-detail.routes').then((m) => m.appDetailRoutes),
      },
      {
        path: 'apps',
        title: 'shell.titles.apps',
        loadChildren: () => import('./presentation/features/apps/apps.routes').then((m) => m.appsRoutes),
      },
      {
        path: 'history/:renderId',
        title: 'shell.titles.renderDetail',
        loadChildren: () =>
          import('./presentation/features/render-detail/render-detail.routes').then(
            (m) => m.renderDetailRoutes,
          ),
      },
      {
        path: 'history',
        title: 'shell.titles.history',
        loadChildren: () =>
          import('./presentation/features/render-history/render-history.routes').then(
            (m) => m.renderHistoryRoutes,
          ),
      },
      {
        path: 'settings/password',
        title: 'shell.titles.changePassword',
        loadChildren: () =>
          import('./presentation/features/change-password/change-password.routes').then(
            (m) => m.changePasswordRoutes,
          ),
      },
      {
        path: 'settings',
        title: 'shell.titles.settings',
        loadChildren: () =>
          import('./presentation/features/settings/settings.routes').then((m) => m.settingsRoutes),
      },
      { path: '', pathMatch: 'full', redirectTo: 'overview' },
      { path: '**', redirectTo: 'overview' },
    ],
  },
];
