import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { App } from './app';
import { routes } from './app.routes';
import { LanguageService } from './i18n/language.service';
import { PRODUCTS } from './menu/products';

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
      '/assets/local/dorve/menu/fries.webp',
    );
    expect(page.querySelector('.hero h1')?.textContent).toContain('Frituur zoals');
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

  it('should send unknown URLs back to the menu', async () => {
    const page = await render('/does-not-exist');

    expect(TestBed.inject(Router).url).toBe('/');
    expect(page.querySelector('.product-grid')).toBeTruthy();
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

  it('should combine category selection with search and reset an empty result', async () => {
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
    expect(page.querySelectorAll('.product-card').length).toBe(6);
    const search = page.querySelector<HTMLInputElement>('input[type="search"]')!;
    search.value = 'mayonaise';
    search.dispatchEvent(new Event('input'));
    fixture.detectChanges();
    expect(page.querySelectorAll('.product-card').length).toBe(1);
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

  it('should keep alcoholic and non-alcoholic drinks in separate categories', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;
    const select = (label: string) => {
      Array.from(page.querySelectorAll<HTMLButtonElement>('.choice'))
        .find((button) => button.textContent?.trim() === label)!
        .click();
      fixture.detectChanges();
    };
    select('Alcoholische dranken');
    expect(page.querySelectorAll('.product-card').length).toBe(9);
    expect(page.querySelector('.product-grid')?.textContent).toContain('Stella Artois');
    expect(page.querySelector('.product-grid')?.textContent).not.toContain('Cola');
    select('Alcoholvrije dranken');
    expect(page.querySelectorAll('.product-card').length).toBe(11);
    expect(page.querySelector('.product-grid')?.textContent).toContain('Coca-Cola Zero');
    expect(page.querySelector('.product-grid')?.textContent).not.toContain('Stella Artois');
  });

  it('opens the separate cart from the header and keeps basket and calculator off the menu', async () => {
    const page = await render('/');
    expect(page.querySelector('.sharing-section')).toBeNull();
    expect(page.querySelector('#basket')).toBeNull();
    expect(page.querySelector('header .cart-link')?.getAttribute('href')).toBe('/cart');
    await TestBed.inject(Router).navigateByUrl('/cart');
    expect(TestBed.inject(Router).url).toBe('/cart');
  });

  it('offers a button to the cart after adding a product and opens the cart at the top', async () => {
    const scrollTo = vi.spyOn(window, 'scrollTo').mockImplementation(() => undefined);
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;
    const dialog = page.querySelector<HTMLDialogElement>('dialog')!;
    dialog.showModal = () => dialog.setAttribute('open', '');
    dialog.close = () => dialog.removeAttribute('open');
    page
      .querySelector<HTMLButtonElement>('.product-open[aria-label="Dorvé cheeseburger"]')!
      .click();
    fixture.detectChanges();
    expect(page.querySelector('.dialog-cart-link')).toBeNull();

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
    expect(page.querySelector('header .cart-link')?.textContent).toContain('3');
    const cartButton = page.querySelector<HTMLButtonElement>('.dialog-cart-link')!;
    expect(cartButton.textContent).toContain('Naar winkelwagen');

    cartButton.click();
    await fixture.whenStable();
    expect(TestBed.inject(Router).url).toBe('/cart');
    expect(dialog.hasAttribute('open')).toBe(false);
    expect(scrollTo).toHaveBeenCalledWith({ top: 0, behavior: 'instant' });
    scrollTo.mockRestore();
  });

  it('shows a matching burger photo and stores omitted ingredients in the separate cart', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;
    const dialog = page.querySelector<HTMLDialogElement>('dialog')!;
    dialog.showModal = () => dialog.setAttribute('open', '');
    dialog.close = () => dialog.removeAttribute('open');
    page
      .querySelector<HTMLButtonElement>('.product-open[aria-label="Dorvé cheeseburger"]')!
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
