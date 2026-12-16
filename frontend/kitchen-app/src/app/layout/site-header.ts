import { Component, ElementRef, HostListener, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  IsActiveMatchOptions,
  NavigationEnd,
  Router,
  RouterLink,
  RouterLinkActive,
} from '@angular/router';
import { TranslatePipe } from '../i18n/translate.pipe';
import { LanguageSwitcher } from '../language-switcher/language-switcher';
import { CURRENT_APP, NAV_ITEMS, appUrl } from './app-links';
import { BrandLogo } from './brand-logo';
import { CartService } from '../cart/cart.service';
import { AuthService } from '../auth/auth.service';

@Component({
  selector: 'app-site-header',
  imports: [RouterLink, RouterLinkActive, TranslatePipe, LanguageSwitcher, BrandLogo],
  templateUrl: './site-header.html',
  // `contents` keeps the sticky header working: the host element adds no extra box.
  styles: ':host { display: contents; }',
})
export class SiteHeader {
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  protected readonly menuOpen = signal(false);
  protected readonly cart = inject(CartService);
  protected readonly auth = inject(AuthService);
  protected readonly currentApp = CURRENT_APP;
  protected readonly navItems = NAV_ITEMS;
  protected readonly appUrl = appUrl;
  constructor() {
    inject(Router)
      .events.pipe(takeUntilDestroyed())
      .subscribe((event) => {
        if (event instanceof NavigationEnd) this.closeMenu(false);
      });
  }

  protected toggleMenu(): void {
    this.menuOpen.update((open) => !open);
    if (this.menuOpen()) {
      requestAnimationFrame(() =>
        this.host.nativeElement.querySelector<HTMLAnchorElement>('nav a')?.focus(),
      );
    }
  }

  protected closeMenu(restoreFocus = true): void {
    if (!this.menuOpen()) return;
    this.menuOpen.set(false);
    if (restoreFocus)
      this.host.nativeElement.querySelector<HTMLButtonElement>('.menu-toggle')?.focus();
  }

  @HostListener('document:keydown', ['$event'])
  protected onKeydown(event: KeyboardEvent): void {
    if (!this.menuOpen()) return;
    if (event.key === 'Escape') this.closeMenu();
    if (event.key !== 'Tab') return;
    const controls = Array.from(
      this.host.nativeElement.querySelectorAll<HTMLElement>(
        '.header-language button, .menu-toggle, .site-menu a, .site-menu button',
      ),
    );
    const current = controls.indexOf(document.activeElement as HTMLElement);
    const next = (current + (event.shiftKey ? -1 : 1) + controls.length) % controls.length;
    event.preventDefault();
    controls[next]?.focus();
  }
  /** Active on the exact path, also with ?query or #fragment (e.g. #catalog). */
  protected readonly activeOptions: IsActiveMatchOptions = {
    paths: 'exact',
    queryParams: 'ignored',
    fragment: 'ignored',
    matrixParams: 'ignored',
  };

  /** App watches the login and moves to the login page; see App. */
  protected logout(): void {
    this.auth.logout();
  }
}
