import { Component, computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import { APP_ROLES } from '../../auth/auth.config';
import { AuthService } from '../../auth/auth.service';
import { LoginForm } from '../../auth/login-form/login-form';
import { TranslatePipe } from '../../i18n/translate.pipe';

/** Staff login. Staff cannot register: the administrator creates their accounts. */
@Component({
  selector: 'app-login-page',
  imports: [LoginForm, TranslatePipe],
  template: `
    <section class="content auth-page">
      <div class="auth-card">
        @if (auth.isLoggedIn() && !allowed()) {
          <p class="eyebrow">{{ 'auth.staffTitle' | t }}</p>
          <h2>{{ 'auth.noAccessTitle' | t }}</h2>
          <p role="alert">{{ 'auth.noAccess' | t }}</p>
          <button type="button" class="primary full" (click)="auth.logout()">
            {{ 'nav.logout' | t }}
          </button>
        } @else {
          <app-login-form (done)="continue()" />
        }
      </div>
    </section>
  `,
})
export class LoginPage {
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  protected readonly allowed = computed(() => this.auth.hasRole(APP_ROLES));

  constructor() {
    if (this.allowed()) this.continue();
  }

  /** Back to the page that asked for the login; only paths inside this app. */
  protected continue(): void {
    if (!this.allowed()) return;
    const returnUrl = this.router.parseUrl(this.router.url).queryParams['returnUrl'];
    const safe =
      typeof returnUrl === 'string' && returnUrl.startsWith('/') && !returnUrl.startsWith('//')
        ? returnUrl
        : '/';
    void this.router.navigateByUrl(safe);
  }
}
