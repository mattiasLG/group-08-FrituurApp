import {
  Component,
  DestroyRef,
  ElementRef,
  HostListener,
  NgZone,
  afterNextRender,
  computed,
  inject,
  signal,
} from '@angular/core';
import { Router } from '@angular/router';
import Lenis from 'lenis';
import { CartService, MAX_QUANTITY, PORTIONS, PortionSize } from '../../cart/cart.service';
import { BURGER_OPTIONS, burgerPhoto } from '../../menu/burger-options';
import { LanguageService } from '../../i18n/language.service';
import { TranslatePipe } from '../../i18n/translate.pipe';
import { BrandLogo } from '../../layout/brand-logo';
import { browseMenu } from '../../layout/menu-navigation';
import {
  CATEGORIES,
  PLACEHOLDER_IMAGE,
  PRODUCTS,
  Product,
  ProductCategory,
} from '../../menu/products';
import { MANUFACTURER_INFORMATION } from '../../menu/food-information';
import { DEMO_INGREDIENTS } from '../../menu/demo-ingredients';

/**
 * Atelier design study with the existing Dorvé seed menu.
 * Product details, search and category selection are interactive; checkout remains a prototype.
 */
@Component({
  selector: 'app-menu-page',
  imports: [BrandLogo, TranslatePipe],
  templateUrl: './menu-page.html',
  styleUrl: './menu-page.css',
})
export class MenuPage {
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly destroyRef = inject(DestroyRef);
  private readonly zone = inject(NgZone);
  private readonly router = inject(Router);
  private readonly navigation = this.router.currentNavigation();
  protected readonly intro = signal<'loading' | 'leaving' | 'off'>(
    this.navigation?.previousNavigation === null && !this.navigation.extractedUrl.fragment
      ? 'loading'
      : 'off',
  );
  protected readonly i18n = inject(LanguageService);
  protected readonly cart = inject(CartService);
  protected readonly portions = PORTIONS;
  protected readonly selectedPortion = signal<PortionSize>('small');
  protected readonly quantity = signal(1);
  protected readonly burgerOptions = BURGER_OPTIONS;
  protected readonly productPhoto = burgerPhoto;
  protected readonly removedIngredients = signal<readonly string[]>([]);
  protected readonly products = PRODUCTS;
  protected readonly foodInformation = MANUFACTURER_INFORMATION;
  protected readonly demoIngredients = DEMO_INGREDIENTS;
  protected readonly categories = CATEGORIES;
  protected readonly selectedCategory = signal<ProductCategory>('fries');
  protected readonly query = signal('');
  protected readonly selectedProduct = signal<Product | null>(null);
  protected readonly sections = computed(() => {
    const query = this.query().toLocaleLowerCase().trim();
    return this.categories
      .map((category) => ({
        category,
        products: this.products.filter(
          (product) =>
            product.category === category &&
            (!query ||
              `${this.i18n.text(product.name)} ${this.i18n.text(product.description)}`
                .toLocaleLowerCase()
                .includes(query)),
        ),
      }))
      .filter((section) => section.products.length > 0);
  });

  private lenis?: Lenis;
  private opener?: HTMLElement;
  private readonly cachedPhotos = new Set<string>();

  constructor() {
    afterNextRender(() => this.zone.runOutsideAngular(() => this.startMotion()));
  }

  private startMotion(): void {
    const root = this.host.nativeElement;
    const hero = root.querySelector<HTMLElement>('.hero')!;
    const sections = root.querySelector<HTMLElement>('#catalog')!;
    const image = hero.querySelector<HTMLImageElement>('.hero-image img')!;
    const pageLifetime = new AbortController();
    let frame = 0;
    let lastScroll = -1;
    let lastProgress = -1;
    let catalogStart = 0;
    let heroHeight = 1;
    let catalogOffset = 0;
    const measure = () => {
      heroHeight = Math.max(1, hero.offsetHeight);
      catalogStart = sections.getBoundingClientRect().top + window.scrollY;
      const scrollPadding = getComputedStyle(document.documentElement).scrollPaddingTop;
      catalogOffset = Number.parseFloat(scrollPadding) || 0;
      lastScroll = -1;
    };
    if (this.intro() === 'loading') {
      if (window.scrollY !== 0) window.scrollTo({ top: 0, behavior: 'instant' });
      this.startIntro(image, pageLifetime.signal);
    }
    // Keep the hero animation available on every device. Lenis only smooths wheel input.
    let heroResize: ResizeObserver | undefined;
    if (typeof ResizeObserver !== 'undefined') {
      this.lenis = new Lenis({
        lerp: 0.055,
        wheelMultiplier: 0.7,
        syncTouch: false,
        prevent: (node) =>
          !!document.querySelector('.site-menu.is-open, dialog[open]') ||
          !!node.closest('[data-lenis-prevent]'),
      });
      heroResize = new ResizeObserver(measure);
      heroResize.observe(hero);
    }
    measure();
    window.addEventListener('resize', measure, { signal: pageLifetime.signal });
    const documentRoot = document.documentElement;
    const update = (time: number) => {
      this.lenis?.raf(time);
      frame = requestAnimationFrame(update);
      const scroll = window.scrollY;
      if (scroll === lastScroll) return;
      lastScroll = scroll;
      const catalogTop = catalogStart - scroll;
      const theme = catalogTop <= catalogOffset + 1 ? 'light' : 'dark';
      if (documentRoot.dataset['navTheme'] !== theme) documentRoot.dataset['navTheme'] = theme;

      const progress = Math.max(0, Math.min(1, (heroHeight - catalogTop) / heroHeight));
      if (progress === lastProgress) return;
      lastProgress = progress;
      hero.style.setProperty('--hero-progress', String(progress));
      // Expand early and release the catalog transform before the product grid moves into view.
      const remaining = Math.max(0, 1 - progress / 0.34);
      sections.classList.toggle('is-opening', remaining > 0);
      if (remaining > 0) {
        sections.style.setProperty('--catalog-scale', String(1 - 0.1 * remaining ** 3));
      }
    };
    frame = requestAnimationFrame(update);
    this.observeCatalogReveals(sections);
    this.destroyRef.onDestroy(() => {
      cancelAnimationFrame(frame);
      this.lenis?.destroy();
      heroResize?.disconnect();
      pageLifetime.abort();
      delete documentRoot.dataset['navTheme'];
    });
  }

  private startIntro(image: HTMLImageElement, pageLifetime: AbortSignal): void {
    const introListeners = new AbortController();
    const options = { signal: introListeners.signal };
    const reveal = () => {
      if (this.intro() === 'loading') this.intro.set('leaving');
      cleanup();
    };
    const timeout = window.setTimeout(reveal, 1400);
    const earliest = window.setTimeout(() => {
      if (image.complete) reveal();
      else {
        image.addEventListener('load', reveal, options);
        image.addEventListener('error', reveal, options);
      }
    }, 850);
    const cleanup = () => {
      clearTimeout(earliest);
      clearTimeout(timeout);
      introListeners.abort();
    };
    const skip = () => {
      this.intro.set('off');
      cleanup();
    };
    pageLifetime.addEventListener('abort', cleanup, options);
    window.addEventListener('pointerdown', skip, options);
    window.addEventListener('focusin', skip, options);
    window.addEventListener('scroll', () => {
      if (window.scrollY > 0) skip();
    }, options);
  }

  private observeCatalogReveals(catalog: HTMLElement): void {
    if (typeof IntersectionObserver === 'undefined') return;
    const observer = new IntersectionObserver(
      (entries) => {
        for (const entry of entries) {
          if (!entry.isIntersecting) continue;
          entry.target.classList.add('is-revealed');
          observer.unobserve(entry.target);
        }
      },
      { rootMargin: '0px 0px -6% 0px' },
    );
    const observePending = () => {
      observer.disconnect();
      catalog.querySelectorAll('[data-reveal]:not(.is-revealed)').forEach((element) => {
        element.classList.add('will-reveal');
        observer.observe(element);
      });
    };
    observePending();
    const changes = new MutationObserver(observePending);
    changes.observe(catalog, { childList: true, subtree: true });
    this.destroyRef.onDestroy(() => {
      changes.disconnect();
      observer.disconnect();
    });
  }

  protected finishIntro(event: AnimationEvent): void {
    if (event.target === event.currentTarget && this.intro() === 'leaving') this.intro.set('off');
  }

  protected browse(event: MouseEvent): Promise<void> {
    return browseMenu(this.router, event);
  }

  protected selectCategory(category: ProductCategory): void {
    const target = this.host.nativeElement.querySelector<HTMLElement>(
      `#heading-${category}`,
    );
    const toolbar = this.host.nativeElement.querySelector<HTMLElement>('.catalog-toolbar');
    if (!target || !toolbar) return;

    this.selectedCategory.set(category);
    const toolbarTop = Number.parseFloat(getComputedStyle(toolbar).top) || 0;
    const reveal = target.closest<HTMLElement>('.will-reveal:not(.is-revealed)');
    const revealY = reveal
      ? Number.parseFloat(getComputedStyle(reveal).getPropertyValue('translate').split(' ')[1]) || 0
      : 0;
    const scrollTop =
      target.getBoundingClientRect().top +
      window.scrollY -
      revealY -
      (toolbarTop + toolbar.offsetHeight + 16);
    if (this.lenis) {
      this.lenis.scrollTo(scrollTop, { duration: 1.2 });
    } else {
      window.scrollTo({ top: Math.max(0, scrollTop), behavior: 'smooth' });
    }
  }

  protected keepProductInView(event: FocusEvent): void {
    const product = event.currentTarget as HTMLElement;
    requestAnimationFrame(() => {
      const { top, bottom } = product.getBoundingClientRect();
      const topInset =
        Number.parseFloat(getComputedStyle(document.documentElement).scrollPaddingTop) || 0;
      if (top >= topInset && bottom <= window.innerHeight) return;

      const visibleHeight = window.innerHeight - topInset;
      const offset = -(topInset + Math.max(0, (visibleHeight - product.offsetHeight) / 2));
      if (this.lenis) {
        this.lenis.scrollTo(product, { offset, duration: 0.5 });
      } else {
        product.scrollIntoView({ block: 'center', inline: 'nearest', behavior: 'smooth' });
      }
    });
  }

  protected search(event: Event): void {
    this.query.set((event.target as HTMLInputElement).value);
  }

  protected openProduct(product: Product, event: Event): void {
    this.opener = event.currentTarget as HTMLElement;
    this.selectedProduct.set(product);
    this.selectedPortion.set('small');
    this.quantity.set(1);
    this.removedIngredients.set([]);
    this.preloadBurgerPhotos(product, []);
    const dialog = this.host.nativeElement.querySelector<HTMLDialogElement>('.product-dialog');
    dialog?.show();
    dialog?.querySelector<HTMLButtonElement>('.dialog-close')?.focus();
    this.lenis?.stop();
  }

  protected closeProduct(): void {
    this.host.nativeElement.querySelector<HTMLDialogElement>('.product-dialog')?.close();
    this.selectedProduct.set(null);
    this.lenis?.start();
    const opener = this.opener;
    requestAnimationFrame(() => opener?.focus());
  }

  protected closeOnBackdrop(event: MouseEvent): void {
    if (event.target === event.currentTarget) this.closeProduct();
  }

  @HostListener('document:keydown', ['$event'])
  protected closeProductOnEscape(event: KeyboardEvent): void {
    if (event.key === 'Escape' && this.selectedProduct()) {
      event.preventDefault();
      this.closeProduct();
    }
  }

  protected addProduct(product: Product): void {
    this.cart.add(product, this.selectedPortion(), this.removedIngredients(), this.quantity());
    // Back to the menu: the toast confirms it, so the customer can simply keep ordering.
    this.closeProduct();
  }

  /** Highest quantity that can be chosen for this product. */
  protected maxQuantity(product: Product): number {
    return Math.max(1, Math.min(MAX_QUANTITY, product.stock));
  }

  protected changeQuantity(product: Product, change: number): void {
    this.quantity.update((value) =>
      Math.max(1, Math.min(this.maxQuantity(product), value + change)),
    );
  }

  protected toggleIngredient(id: string, event: Event): void {
    const included = (event.target as HTMLInputElement).checked;
    this.removedIngredients.update((removed) =>
      included ? removed.filter((value) => value !== id) : [...removed, id],
    );
    const product = this.selectedProduct();
    if (product) this.preloadBurgerPhotos(product, this.removedIngredients());
  }

  private preloadBurgerPhotos(product: Product, removed: readonly string[]): void {
    for (const option of BURGER_OPTIONS[product.id] ?? []) {
      const next = removed.includes(option.id)
        ? removed.filter((id) => id !== option.id)
        : [...removed, option.id];
      const src = burgerPhoto(product, next);
      if (this.cachedPhotos.has(src)) continue;
      this.cachedPhotos.add(src);
      const photo = new Image();
      photo.decoding = 'async';
      photo.src = src;
    }
  }

  protected isSoldOut(product: Product): boolean {
    return !product.available || product.stock < 1;
  }

  /** Falls back to the placeholder when a (local-only) photo is missing. */
  protected showPlaceholder(event: Event): void {
    const image = event.target as HTMLImageElement;
    if (!image.src.endsWith(PLACEHOLDER_IMAGE)) image.src = PLACEHOLDER_IMAGE;
  }
}
