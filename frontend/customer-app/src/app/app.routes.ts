import { Routes } from '@angular/router';
import { MenuPage } from './pages/menu-page/menu-page';
import { OrdersPage } from './pages/orders-page/orders-page';
import { CartPage } from './pages/cart-page/cart-page';

export const routes: Routes = [
  { path: '', component: MenuPage, title: 'Dorvé · Menu' },
  { path: 'orders', component: OrdersPage, title: 'Dorvé · Bestellingen' },
  { path: 'cart', component: CartPage, title: 'Dorvé · Winkelwagen' },
  // Unknown URLs go back to the menu.
  { path: '**', redirectTo: '' },
];
