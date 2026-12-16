import {
  Component,
  DestroyRef,
  ElementRef,
  HostListener,
  effect,
  inject,
  signal,
  untracked,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  IsActiveMatchOptions,
  NavigationEnd,
  NavigationStart,
  Router,
  RouterLink,
  RouterLinkActive,
} from '@angular/router';
import { TranslatePipe } from '../i18n/translate.pipe';
import { LanguageSwitcher } from '../language-switcher/language-switcher';
import { CURRENT_APP, NAV_ITEMS, appUrl } from './app-links';
import { BrandLogo } from './brand-logo';
import { CartService } from '../cart/cart.service';
import { browseMenu } from './menu-navigation';
import { AuthService } from '../auth/auth.service';
import { LoginDialogService } from '../auth/login-dialog/login-dialog.service';

@Component({
  selector: 'app-site-header',
  imports: [RouterLink, RouterLinkActive, TranslatePipe, LanguageSwitcher, BrandLogo],
  templateUrl: './site-header.html',
  // `contents` keeps the sticky header working: the host element adds no extra box.
  styles: ':host { display: contents; }',
})
export class SiteHeader {
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly router = inject(Router);
  protected readonly menuOpen = signal(false);
  protected readonly cart = inject(CartService);
  protected readonly auth = inject(AuthService);
  protected readonly loginDialog = inject(LoginDialogService);
  /** Short pulse on the cart icon when its count goes up. */
  protected readonly cartBumped = signal(false);
  private bumpTimer?: ReturnType<typeof setTimeout>;
  protected readonly currentApp = CURRENT_APP;
  protected readonly navItems = NAV_ITEMS;
  protected readonly appUrl = appUrl;
  constructor() {
    let previousCount = this.cart.count();
    effect(() => {
      const count = this.cart.count();
      untracked(() => {
        if (count > previousCount) {
          this.cartBumped.set(false);
          clearTimeout(this.bumpTimer);
          // Next frame, so the animation restarts on quick successive additions.
          requestAnimationFrame(() => this.cartBumped.set(true));
          this.bumpTimer = setTimeout(() => this.cartBumped.set(false), 700);
        }
        previousCount = count;
      });
    });
    inject(DestroyRef).onDestroy(() => clearTimeout(this.bumpTimer));
    let navigationTrigger: string | undefined;
    let hasPreviousNavigation = false;
    this.router.events.pipe(takeUntilDestroyed())
      .subscribe((event) => {
        if (event instanceof NavigationStart) {
          navigationTrigger = event.navigationTrigger;
          hasPreviousNavigation = this.router.lastSuccessfulNavigation !== null;
        }
        if (event instanceof NavigationEnd) {
          this.closeMenu(false);
          if (hasPreviousNavigation && navigationTrigger === 'imperative')
            window.scrollTo({ top: 0, behavior: 'instant' });
        }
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

  protected async browseMenu(event: MouseEvent): Promise<void> {
    if (
      event.button !== 0 ||
      event.altKey ||
      event.ctrlKey ||
      event.metaKey ||
      event.shiftKey
    ) {
      return;
    }

    event.preventDefault();
    this.closeMenu(false);
    await new Promise<void>((resolve) => requestAnimationFrame(() => resolve()));
    return browseMenu(this.router, event);
  }

  protected isMenuActive(): boolean {
    return this.router.isActive('/', this.activeOptions);
  }

  protected skipToContent(event: MouseEvent): void {
    event.preventDefault();
    const categoryChoice = document.querySelector<HTMLElement>('#catalog .choice');
    const target = categoryChoice ?? document.querySelector<HTMLElement>('#main-content');
    if (!target) return;

    target.focus({ preventScroll: true });
    const scrollTarget =
      document.querySelector<HTMLElement>('#catalog .catalog-toolbar') ?? target;
    const scrollPadding =
      Number.parseFloat(getComputedStyle(document.documentElement).scrollPaddingTop) || 0;
    const top = scrollTarget.getBoundingClientRect().top + window.scrollY - scrollPadding;
    window.scrollTo({ top: Math.max(0, top), behavior: 'smooth' });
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
}
