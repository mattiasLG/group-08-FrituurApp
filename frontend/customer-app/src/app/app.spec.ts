import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { App } from './app';
import { routes } from './app.routes';
import { LanguageService } from './i18n/language.service';
import { PRODUCTS } from './menu/products';
import { CartService } from './cart/cart.service';

describe('App', () => {
  beforeEach(async () => {
    sessionStorage.clear();
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter(routes)],
    }).compileComponents();
  });

  async function render(url: string): Promise<HTMLElement> {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl(url);
    await fixture.whenStable();
    fixture.detectChanges();
    return fixture.nativeElement as HTMLElement;
  }

  it('should render the header, navigation and footer', async () => {
    const page = await render('/');

    expect(page.querySelector('header .brand')).toBeTruthy();
    expect(page.querySelectorAll('nav a').length).toBe(5);
    expect(page.querySelector('header app-language-switcher')).toBeTruthy();
    expect(page.querySelector('footer')).toBeTruthy();
  });

  it('should show the menu with every seed product and a photo on the default route', async () => {
    const page = await render('/');

    const cards = page.querySelectorAll('.product-card');
    expect(cards.length).toBe(PRODUCTS.length);
    expect(page.querySelector('.product-card img')?.getAttribute('src')).toBe(
      '/assets/dorve/menu/fries.webp',
    );
    expect(page.querySelector('.hero h1')?.textContent).toContain('Frituur zoals');
  });

  it('should expose product name and price to screen readers', async () => {
    const page = await render('/');
    const productButton = page.querySelector<HTMLButtonElement>('.product-open')!;
    const productName = productButton.querySelector('h3')?.textContent?.trim();
    const productPrice = productButton.querySelector('.product-price')?.textContent?.trim();

    expect(productButton.getAttribute('aria-label')).toContain(productName);
    expect(productButton.getAttribute('aria-label')).toContain(productPrice);
    expect(page.querySelector('.choices')?.getAttribute('role')).toBe('group');
  });

  it('should keep the header interactive while product details are open', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;
    const dialog = page.querySelector<HTMLDialogElement>('.product-dialog')!;
    dialog.show = () => dialog.setAttribute('open', '');
    dialog.close = () => dialog.removeAttribute('open');

    page.querySelector<HTMLButtonElement>('.product-open')!.click();
    fixture.detectChanges();
    expect(page.querySelector('.dialog-add')?.textContent).toContain('In winkelwagen');
    expect(page.querySelector('.hero')?.hasAttribute('inert')).toBe(true);
    expect(page.querySelector('.menu-sections')?.hasAttribute('inert')).toBe(true);
    expect(page.querySelector('header')?.hasAttribute('inert')).toBe(false);

    page
      .querySelector<HTMLButtonElement>(
        'header app-language-switcher button[aria-label="Engels"]',
      )!
      .click();
    fixture.detectChanges();

    expect(TestBed.inject(LanguageService).language()).toBe('en');
    expect(page.querySelector('.dialog-add')?.textContent).toContain('Add to cart');
    expect(dialog.hasAttribute('open')).toBe(true);
  });

  it('should show menu sections in the same order as the category choices', async () => {
    const page = await render('/');
    const choices = Array.from(page.querySelectorAll('.choice')).map((choice) =>
      choice.textContent?.trim(),
    );
    const headings = Array.from(page.querySelectorAll('.food-section h2')).map((heading) =>
      heading.textContent?.trim(),
    );

    expect(headings).toEqual(choices);
  });

  it('should mark the current page as active in the navigation', async () => {
    const page = await render('/orders');

    expect(page.querySelector('nav a.active')?.textContent?.trim()).toBe('Bestellingen');
    expect(page.querySelector('.content h1')?.textContent).toContain('Bestellingen');
  });

  it('should keep the menu link active with a #fragment or ?query in the URL', async () => {
    const page = await render('/?lang=en#catalog');

    expect(page.querySelector('nav a.active')?.textContent?.trim()).toBe('Menu');
  });

  it('should show a 404 page for unknown URLs', async () => {
    const page = await render('/does-not-exist');

    // The URL is kept and a 404 page with a way back is shown.
    expect(TestBed.inject(Router).url).toBe('/does-not-exist');
    expect(page.querySelector('app-not-found-page h1')?.textContent).toContain('Pagina niet gevonden');
    expect(page.querySelector('app-not-found-page a')?.getAttribute('href')).toBe('/');
  });

  it('should update the text after switching to English', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();

    TestBed.inject(LanguageService).setLanguage('en');
    fixture.detectChanges();

    const page = fixture.nativeElement as HTMLElement;
    expect(page.querySelector('.hero h1')?.textContent).toContain('Belgian fries.');
    expect(page.querySelector('.product-card h3')?.textContent).toContain('Belgian fries');
  });

  it('should search across categories and reset an empty result', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;
    const sauceFilter = Array.from(page.querySelectorAll<HTMLButtonElement>('.choice')).find(
      (button) => button.textContent?.trim() === 'Sauzen',
    )!;
    sauceFilter.click();
    fixture.detectChanges();
    expect(page.querySelectorAll('.product-card').length).toBe(PRODUCTS.length);
    const search = page.querySelector<HTMLInputElement>('input[type="search"]')!;
    search.value = 'mayonaise';
    search.dispatchEvent(new Event('input'));
    fixture.detectChanges();
    expect(page.querySelectorAll('.product-card').length).toBe(3);
    expect(page.querySelector('.product-card h3')?.textContent).toContain('Julientje');
    search.value = 'onbestaand';
    search.dispatchEvent(new Event('input'));
    fixture.detectChanges();
    expect(page.querySelectorAll('.product-card').length).toBe(0);
    page.querySelector<HTMLButtonElement>('.empty-state button')!.click();
    fixture.detectChanges();
    expect(page.querySelectorAll('.product-card').length).toBe(PRODUCTS.length);
  });

  it('should open navigation and close it with Escape', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/orders');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;
    const toggle = page.querySelector<HTMLButtonElement>('.menu-toggle')!;
    toggle.click();
    fixture.detectChanges();
    expect(toggle.getAttribute('aria-expanded')).toBe('true');
    expect(page.querySelector('.site-menu')?.hasAttribute('inert')).toBe(false);
    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
    fixture.detectChanges();
    expect(toggle.getAttribute('aria-expanded')).toBe('false');
    expect(page.querySelector('.site-menu')?.hasAttribute('inert')).toBe(true);
  });

  it('should skip to the menu without changing the URL', async () => {
    const page = await render('/');
    const url = window.location.href;
    const firstCategory = page.querySelector<HTMLElement>('#catalog .choice')!;

    page.querySelector<HTMLAnchorElement>('.skip-link')!.click();

    expect(window.location.href).toBe(url);
    expect(document.activeElement).toBe(firstCategory);
  });

  it('should browse to the first menu category from the footer without changing the URL', async () => {
    const scrollTo = vi.spyOn(window, 'scrollTo').mockImplementation(() => undefined);
    const page = await render('/');
    const url = window.location.href;
    const firstCategory = page.querySelector<HTMLElement>('#catalog .choice')!;

    page.querySelector<HTMLElement>('#catalog .choice[data-category="snacks"]')!.click();
    scrollTo.mockClear();
    page.querySelector<HTMLAnchorElement>('.footer-menu-link')!.click();

    expect(window.location.href).toBe(url);
    expect(document.activeElement).toBe(firstCategory);
    expect(firstCategory.getAttribute('aria-pressed')).toBe('true');
    expect(scrollTo).toHaveBeenCalledWith(expect.objectContaining({ behavior: 'smooth' }));

    page.querySelector<HTMLAnchorElement>('.footer-links a')!.click();
    expect(window.location.href).toBe(url);
    expect(document.activeElement).toBe(firstCategory);
    expect(firstCategory.getAttribute('aria-pressed')).toBe('true');
    scrollTo.mockRestore();
  });

  it('should browse to the menu from the header navigation without adding a fragment', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;
    const firstCategory = page.querySelector<HTMLElement>('#catalog .choice')!;
    page.querySelector<HTMLElement>('.choice[data-category="snacks"]')!.click();
    fixture.detectChanges();

    page.querySelector<HTMLButtonElement>('.menu-toggle')!.click();
    fixture.detectChanges();
    Array.from(page.querySelectorAll<HTMLAnchorElement>('.site-menu nav a'))
      .find((link) => link.textContent?.trim() === 'Menu')!
      .click();
    await fixture.whenStable();
    await new Promise<void>((resolve) => requestAnimationFrame(() => resolve()));
    fixture.detectChanges();

    expect(TestBed.inject(Router).url).toBe('/');
    expect(window.location.hash).toBe('');
    expect(document.activeElement).toBe(firstCategory);
    expect(firstCategory.getAttribute('aria-pressed')).toBe('true');
    expect(page.querySelector('.menu-toggle')?.getAttribute('aria-expanded')).toBe('false');
  });

  it('should reset the scroll position when navigating to another page from the menu', async () => {
    const scrollTo = vi.spyOn(window, 'scrollTo').mockImplementation(() => undefined);
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;

    page.querySelector<HTMLButtonElement>('.menu-toggle')!.click();
    fixture.detectChanges();
    Array.from(page.querySelectorAll<HTMLAnchorElement>('.site-menu nav a'))
      .find((link) => link.textContent?.trim() === 'Bestellingen')!
      .click();
    await fixture.whenStable();
    fixture.detectChanges();

    expect(TestBed.inject(Router).url).toBe('/orders');
    expect(scrollTo).toHaveBeenCalledWith({ top: 0, behavior: 'instant' });
    expect(page.querySelector('.menu-toggle')?.getAttribute('aria-expanded')).toBe('false');
    scrollTo.mockRestore();
  });

  it('should navigate from the empty cart directly to the menu', async () => {
    const scrollTo = vi.spyOn(window, 'scrollTo').mockImplementation(() => undefined);
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/cart');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;

    page.querySelector<HTMLAnchorElement>('.cart-page-empty a')!.click();
    await fixture.whenStable();
    await new Promise<void>((resolve) => requestAnimationFrame(() => resolve()));
    fixture.detectChanges();

    const firstCategory = page.querySelector<HTMLElement>('#catalog .choice')!;
    expect(TestBed.inject(Router).url).toBe('/');
    expect(window.location.hash).toBe('');
    expect(document.activeElement).toBe(firstCategory);
    expect(firstCategory.getAttribute('aria-pressed')).toBe('true');
    expect(scrollTo).toHaveBeenCalledWith(expect.objectContaining({ behavior: 'smooth' }));
    scrollTo.mockRestore();
  });

  it('should browse to the menu from the populated cart', async () => {
    const scrollTo = vi.spyOn(window, 'scrollTo').mockImplementation(() => undefined);
    TestBed.inject(CartService).add(PRODUCTS.find((product) => product.available)!);
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/cart');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;

    page.querySelector<HTMLAnchorElement>('.cart-page-items > a')!.click();
    await fixture.whenStable();
    await new Promise<void>((resolve) => requestAnimationFrame(() => resolve()));
    fixture.detectChanges();

    const firstCategory = page.querySelector<HTMLElement>('#catalog .choice')!;
    expect(TestBed.inject(Router).url).toBe('/');
    expect(window.location.hash).toBe('');
    expect(document.activeElement).toBe(firstCategory);
    expect(firstCategory.getAttribute('aria-pressed')).toBe('true');
    expect(scrollTo).toHaveBeenCalledWith(expect.objectContaining({ behavior: 'smooth' }));
    scrollTo.mockRestore();
  });

  it('should browse to the menu from the orders page', async () => {
    const scrollTo = vi.spyOn(window, 'scrollTo').mockImplementation(() => undefined);
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/orders');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;

    page.querySelector<HTMLAnchorElement>('.order-list .empty-state a')!.click();
    await fixture.whenStable();
    await new Promise<void>((resolve) => requestAnimationFrame(() => resolve()));
    fixture.detectChanges();

    const firstCategory = page.querySelector<HTMLElement>('#catalog .choice')!;
    expect(TestBed.inject(Router).url).toBe('/');
    expect(window.location.hash).toBe('');
    expect(document.activeElement).toBe(firstCategory);
    expect(firstCategory.getAttribute('aria-pressed')).toBe('true');
    expect(scrollTo).toHaveBeenCalledWith(expect.objectContaining({ behavior: 'smooth' }));
    scrollTo.mockRestore();
  });

  it('should scroll to categories without filtering the menu', async () => {
    const scrollTo = vi.spyOn(window, 'scrollTo').mockImplementation(() => undefined);
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;
    scrollTo.mockClear();
    const select = (label: string) => {
      Array.from(page.querySelectorAll<HTMLButtonElement>('.choice'))
        .find((button) => button.textContent?.trim() === label)!
        .click();
      fixture.detectChanges();
    };
    select('Alcoholische dranken');
    expect(page.querySelectorAll('.product-card').length).toBe(PRODUCTS.length);
    expect(
      page.querySelector('.choice[data-category="alcohol"]')?.getAttribute('aria-pressed'),
    ).toBe('true');
    expect(page.querySelector('.menu-sections')?.textContent).toContain('Stella Artois');
    select('Alcoholvrije dranken');
    expect(page.querySelectorAll('.product-card').length).toBe(PRODUCTS.length);
    expect(
      page.querySelector('.choice[data-category="drinks"]')?.getAttribute('aria-pressed'),
    ).toBe('true');
    expect(page.querySelector('.menu-sections')?.textContent).toContain('Coca-Cola Zero');
    expect(scrollTo).toHaveBeenCalledTimes(2);
    scrollTo.mockRestore();
  });

  it('opens the separate cart from the header and keeps basket and calculator off the menu', async () => {
    const page = await render('/');
    expect(page.querySelector('.sharing-section')).toBeNull();
    expect(page.querySelector('#basket')).toBeNull();
    expect(page.querySelector('header .cart-link')?.getAttribute('href')).toBe('/cart');
    await TestBed.inject(Router).navigateByUrl('/cart');
    expect(TestBed.inject(Router).url).toBe('/cart');
  });

  it('closes the dialog after adding, confirms with a toast and opens the cart at the top', async () => {
    const scrollTo = vi.spyOn(window, 'scrollTo').mockImplementation(() => undefined);
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;
    const dialog = page.querySelector<HTMLDialogElement>('dialog')!;
    dialog.show = () => dialog.setAttribute('open', '');
    dialog.close = () => dialog.removeAttribute('open');
    Array.from(page.querySelectorAll<HTMLButtonElement>('.product-open'))
      .find((button) => button.querySelector('h3')?.textContent?.trim() === 'Dorvé cheeseburger')!
      .click();
    fixture.detectChanges();
    expect(page.querySelector('.cart-toast')).toBeNull();
    expect(page.querySelector('.mobile-cart-bar')).toBeNull();

    const quantityButtons = page.querySelectorAll<HTMLButtonElement>(
      '.dialog-quantity button',
    );
    expect(quantityButtons[0].disabled).toBe(true);
    quantityButtons[1].click();
    quantityButtons[1].click();
    fixture.detectChanges();
    expect(page.querySelector('.dialog-quantity span[aria-live]')?.textContent).toBe('3');
    expect(page.querySelector('.dialog-add')?.textContent).toContain('22,50');

    page.querySelector<HTMLButtonElement>('.dialog-add')!.click();
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    // The dialog closes so the customer can keep ordering; no extra button in the dialog.
    expect(dialog.hasAttribute('open')).toBe(false);
    expect(page.querySelector('header .cart-link')?.textContent).toContain('3');
    const toast = page.querySelector('.cart-toast')!;
    expect(toast.textContent).toContain('3× Dorvé cheeseburger');
    expect(toast.textContent).toContain('toegevoegd aan je winkelwagen');
    expect(page.querySelector('.cart-toast-status')?.textContent).toContain(
      '3× Dorvé cheeseburger',
    );
    expect(page.querySelector('.mobile-cart-bar')).toBeNull();

    page.querySelector<HTMLButtonElement>('.cart-toast-link')!.click();
    await fixture.whenStable();
    fixture.detectChanges();
    expect(TestBed.inject(Router).url).toBe('/cart');
    expect(scrollTo).toHaveBeenCalledWith({ top: 0, behavior: 'instant' });
    // The toast is not shown on the cart page itself.
    expect(page.querySelector('.cart-toast')).toBeNull();
    expect(page.querySelector('.mobile-cart-bar')).toBeNull();
    scrollTo.mockRestore();
  });

  it('hides the toast by itself after a few seconds', async () => {
    vi.useFakeTimers();
    try {
      const fixture = TestBed.createComponent(App);
      await TestBed.inject(Router).navigateByUrl('/');
      fixture.detectChanges();
      const cart = TestBed.inject(CartService);
      cart.add(PRODUCTS.find((product) => product.id === 'burger')!);
      fixture.detectChanges();
      const page = fixture.nativeElement as HTMLElement;
      expect(page.querySelector('.cart-toast')).toBeTruthy();

      vi.advanceTimersByTime(4100);
      fixture.detectChanges();
      expect(page.querySelector('.cart-toast')).toBeNull();
    } finally {
      vi.useRealTimers();
    }
  });

  it('shows a matching burger photo and stores omitted ingredients in the separate cart', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;
    const dialog = page.querySelector<HTMLDialogElement>('dialog')!;
    dialog.show = () => dialog.setAttribute('open', '');
    dialog.close = () => dialog.removeAttribute('open');
    Array.from(page.querySelectorAll<HTMLButtonElement>('.product-open'))
      .find((button) => button.querySelector('h3')?.textContent?.trim() === 'Dorvé cheeseburger')!
      .click();
    fixture.detectChanges();
    const lettuce = Array.from(
      page.querySelectorAll<HTMLInputElement>('.burger-option input'),
    ).find((input) => input.parentElement?.textContent?.includes('Sla'))!;
    lettuce.checked = false;
    lettuce.dispatchEvent(new Event('change'));
    fixture.detectChanges();
    expect(page.querySelector('.dialog-product-photo')?.getAttribute('src')).toContain(
      'burger--without-lettuce.webp',
    );
    page.querySelector<HTMLButtonElement>('.dialog-add')!.click();
    await TestBed.inject(Router).navigateByUrl('/cart');
    await fixture.whenStable();
    fixture.detectChanges();
    expect(page.querySelector('.cart-exclusions')?.textContent).toContain('Zonder Sla');
    expect(page.querySelector('.cart-page-item img')?.getAttribute('src')).toContain(
      'burger--without-lettuce.webp',
    );
    TestBed.inject(LanguageService).setLanguage('en');
    fixture.detectChanges();
    expect(page.querySelector('.cart-exclusions')?.textContent).toContain('Without Lettuce');
  });
});
