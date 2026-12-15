import { Component, effect, inject, untracked } from '@angular/core';
import { Router, RouterOutlet } from '@angular/router';
import { APP_ROLES } from './auth/auth.config';
import { AuthService } from './auth/auth.service';
import { SiteFooter } from './layout/site-footer';
import { SiteHeader } from './layout/site-header';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, SiteHeader, SiteFooter],
  templateUrl: './app.html',
})
export class App {
  constructor() {
    const auth = inject(AuthService);
    const router = inject(Router);

    // When the login ends (signed out or token expired), leave the staff page for the login page.
    let wasAllowed = auth.hasRole(APP_ROLES);
    effect(() => {
      const allowed = auth.hasRole(APP_ROLES);
      if (wasAllowed && !allowed) {
        untracked(() => {
          const returnUrl = router.url.startsWith('/login') ? '/' : router.url;
          void router.navigate(['/login'], { queryParams: { returnUrl } });
        });
      }
      wasAllowed = allowed;
    });
  }
}
