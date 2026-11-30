import { Routes } from '@angular/router';
import { DemoPage } from './pages/demo-page/demo-page';
import { KitchenPage } from './pages/kitchen-page/kitchen-page';

export const routes: Routes = [
  { path: '', component: KitchenPage, title: 'Bosrand · Keuken' },
  { path: 'demo', component: DemoPage, title: 'Bosrand · Demo' },
  // Unknown URLs go back to the kitchen board.
  { path: '**', redirectTo: '' },
];
