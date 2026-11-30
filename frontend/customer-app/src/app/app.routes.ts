import { Routes } from '@angular/router';

/**
 * Customer app routes. Each page is loaded only when it is opened (lazy loading).
 * `title` is a translation key; see TranslatedTitleStrategy.
 */
export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/menu-page/menu-page').then((m) => m.MenuPage),
    title: 'nav.menu',
  },
  {
    path: 'cart',
    loadComponent: () => import('./pages/cart-page/cart-page').then((m) => m.CartPage),
    title: 'nav.cart',
  },
  {
    path: 'orders',
    loadComponent: () => import('./pages/orders-page/orders-page').then((m) => m.OrdersPage),
    title: 'nav.orders',
  },
  // Unknown URLs show a 404 page (the URL is kept, no silent redirect).
  {
    path: '**',
    loadComponent: () =>
      import('./pages/not-found-page/not-found-page').then((m) => m.NotFoundPage),
    title: 'notFound.title',
  },
];
