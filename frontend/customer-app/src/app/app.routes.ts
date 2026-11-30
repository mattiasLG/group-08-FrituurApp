import { Routes } from '@angular/router';
import { MenuPage } from './pages/menu-page/menu-page';
import { OrdersPage } from './pages/orders-page/orders-page';

export const routes: Routes = [
  { path: '', component: MenuPage, title: 'Bosrand · Menu' },
  { path: 'orders', component: OrdersPage, title: 'Bosrand · Bestellingen' },
  // Unknown URLs go back to the menu.
  { path: '**', redirectTo: '' },
];
