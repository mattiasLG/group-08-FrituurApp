import { Routes } from '@angular/router';

/**
 * Staff (kitchen) app routes. Each page is loaded only when it is opened (lazy loading).
 * `title` is a translation key; see TranslatedTitleStrategy.
 */
export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/kitchen-page/kitchen-page').then((m) => m.KitchenPage),
    title: 'nav.kitchen',
  },
  {
    path: 'demo',
    loadComponent: () => import('./pages/demo-page/demo-page').then((m) => m.DemoPage),
    title: 'nav.demo',
  },
  // Unknown URLs show a 404 page (the URL is kept, no silent redirect).
  {
    path: '**',
    loadComponent: () =>
      import('./pages/not-found-page/not-found-page').then((m) => m.NotFoundPage),
    title: 'notFound.title',
  },
];
