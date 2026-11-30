import {
  Component,
  DestroyRef,
  ElementRef,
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
import {
  CATEGORIES,
  PLACEHOLDER_IMAGE,
  PRODUCTS,
  Product,
  ProductCategory,
} from '../../menu/products';

/**
 * Atelier design study with the existing Dorvé seed menu.
 * Product details, search and category selection are interactive; checkout remains a prototype.
 */
@Component({
  selector: 'app-menu-page',
  imports: [TranslatePipe],
  templateUrl: './menu-page.html',
})
export class MenuPage {
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly destroyRef = inject(DestroyRef);
  private readonly zone = inject(NgZone);
  private readonly router = inject(Router);
  protected readonly i18n = inject(LanguageService);
  protected readonly cart = inject(CartService);
  protected readonly portions = PORTIONS;
  protected readonly selectedPortion = signal<PortionSize>('small');
  protected readonly added = signal(false);
  protected readonly quantity = signal(1);
  protected readonly burgerOptions = BURGER_OPTIONS;
  protected readonly productPhoto = burgerPhoto;
  protected readonly removedIngredients = signal<readonly string[]>([]);
  protected readonly products = PRODUCTS;
  protected readonly categories = CATEGORIES;
  protected readonly selectedCategory = signal<'all' | ProductCategory>('all');
  protected readonly query = signal('');
  protected readonly selectedProduct = signal<Product | null>(null);
  protected readonly sections = computed(() => {
    const query = this.query().toLocaleLowerCase().trim();
    return (['fries', 'sauces', 'burgers', 'snacks', 'drinks', 'alcohol'] as ProductCategory[])
      .filter(
        (category) => this.selectedCategory() === 'all' || category === this.selectedCategory(),
      )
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
    if (typeof window.matchMedia !== 'function' || typeof IntersectionObserver === 'undefined')
      return;
    const root = this.host.nativeElement;
    const reduced = window.matchMedia('(prefers-reduced-motion: reduce)');
    const hero = root.querySelector<HTMLElement>('.hero');
    const sections = root.querySelector<HTMLElement>('.menu-sections');
    let frame = 0;
    const stop = () => {
      this.lenis?.destroy();
      this.lenis = undefined;
    };
    const configure = () => {
      stop();
      if (!reduced.matches)
        this.lenis = new Lenis({
          lerp: 0.1,
          wheelMultiplier: 0.7,
          syncTouch: false,
          anchors: { offset: -90 },
          prevent: (node) =>
            !!document.querySelector('.navigation-open, dialog[open]') ||
            !!node.closest('[data-lenis-prevent]'),
        });
    };
    configure();
    reduced.addEventListener('change', configure);
    const update = (time: number) => {
      this.lenis?.raf(time);
      const height = window.innerHeight;
      const progress = Math.max(0, Math.min(1, window.scrollY / height));
      hero?.style.setProperty(
        '--hero-shift',
        reduced.matches ? '0px' : `${-0.3 * height * progress}px`,
      );
      hero?.style.setProperty('--hero-shade', String(reduced.matches ? 0 : progress * 0.6));
      if (sections) {
        const entering = Math.max(
          0,
          Math.min(1, (height - sections.getBoundingClientRect().top) / (height * 0.3)),
        );
        sections.style.setProperty(
          '--section-scale',
          String(reduced.matches ? 1 : 0.9 + entering * 0.1),
        );
      }
      document.documentElement.dataset['navTheme'] =
        window.scrollY > height - 85 ? 'light' : 'dark';
      frame = requestAnimationFrame(update);
    };
    frame = requestAnimationFrame(update);
    const observer = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            entry.target.classList.add('is-revealed');
            observer.unobserve(entry.target);
          }
        });
      },
      { threshold: 0, rootMargin: '0px 0px -15% 0px' },
    );
    root.querySelectorAll<HTMLElement>('[data-reveal]').forEach((element) => {
      element.classList.add('will-reveal');
      observer.observe(element);
    });
    this.destroyRef.onDestroy(() => {
      cancelAnimationFrame(frame);
      stop();
      observer.disconnect();
      reduced.removeEventListener('change', configure);
      delete document.documentElement.dataset['navTheme'];
    });
  }

  protected browse(event: Event): void {
    if (!this.lenis) return;
    event.preventDefault();
    this.lenis.scrollTo('#catalog', { offset: -75, duration: 1.4 });
  }

  protected search(event: Event): void {
    this.query.set((event.target as HTMLInputElement).value);
  }

  protected openProduct(product: Product, event: Event): void {
    this.opener = event.currentTarget as HTMLElement;
    this.selectedProduct.set(product);
    this.selectedPortion.set('small');
    this.quantity.set(1);
    this.added.set(false);
    this.removedIngredients.set([]);
    this.preloadBurgerPhotos(product, []);
    this.host.nativeElement.querySelector<HTMLDialogElement>('.product-dialog')?.showModal();
    this.lenis?.stop();
  }

  protected closeProduct(): void {
    this.host.nativeElement.querySelector<HTMLDialogElement>('.product-dialog')?.close();
    this.selectedProduct.set(null);
    this.lenis?.start();
    this.opener?.focus();
  }

  protected closeOnBackdrop(event: MouseEvent): void {
    if (event.target === event.currentTarget) this.closeProduct();
  }

  protected addProduct(product: Product): void {
    this.cart.add(product, this.selectedPortion(), this.removedIngredients(), this.quantity());
    this.added.set(true);
  }

  /** Closes the dialog and opens the shopping cart page. */
  protected goToCart(): void {
    this.closeProduct();
    // Start the cart page at the top (the menu uses its own smooth scrolling).
    void this.router.navigateByUrl('/cart').then(() => window.scrollTo({ top: 0, behavior: 'instant' }));
  }

  /** Highest quantity that can be chosen for this product. */
  protected maxQuantity(product: Product): number {
    return Math.max(1, Math.min(MAX_QUANTITY, product.stock));
  }

  protected changeQuantity(product: Product, change: number): void {
    this.quantity.update((value) =>
      Math.max(1, Math.min(this.maxQuantity(product), value + change)),
    );
    this.added.set(false);
  }

  protected toggleIngredient(id: string, event: Event): void {
    const included = (event.target as HTMLInputElement).checked;
    this.removedIngredients.update((removed) =>
      included ? removed.filter((value) => value !== id) : [...removed, id],
    );
    this.added.set(false);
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
