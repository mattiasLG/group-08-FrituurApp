import { Routes } from '@angular/router';
import { AdminPage } from './pages/admin-page/admin-page';

export const routes: Routes = [
  { path: '', component: AdminPage, title: 'Bosrand · Beheer' },
  // Unknown URLs go back to the dashboard.
  { path: '**', redirectTo: '' },
];
