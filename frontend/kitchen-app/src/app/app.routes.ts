import { Routes } from '@angular/router';
import { staffGuard } from './auth/staff.guard';

/**
 * Staff (kitchen) app routes. Each page is loaded only when it is opened (lazy loading).
 * `title` is a translation key; see TranslatedTitleStrategy.
 * Staff pages need a login with the right role (staffGuard); see APP_ROLES.
 */
export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/kitchen-page/kitchen-page').then((m) => m.KitchenPage),
    title: 'nav.kitchen',
    canActivate: [staffGuard],
  },
  {
    path: 'demo',
    loadComponent: () => import('./pages/demo-page/demo-page').then((m) => m.DemoPage),
    title: 'nav.demo',
    canActivate: [staffGuard],
  },
  {
    path: 'login',
    loadComponent: () => import('./pages/login-page/login-page').then((m) => m.LoginPage),
    title: 'nav.login',
  },
  // Unknown URLs show a 404 page (the URL is kept, no silent redirect).
  {
    path: '**',
    loadComponent: () =>
      import('./pages/not-found-page/not-found-page').then((m) => m.NotFoundPage),
    title: 'notFound.title',
  },
];
