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
    expect(page.querySelector('app-language-switcher')).toBeTruthy();
    expect(page.querySelector('footer')).toBeTruthy();
  });

  it('should show the menu with every seed product and a photo on the default route', async () => {
    const page = await render('/');

    const cards = page.querySelectorAll('.product-card');
    expect(cards.length).toBe(PRODUCTS.length);
    expect(page.querySelector('.product-card img')?.getAttribute('src')).toBe(
      '/assets/products/fries.jpg',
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
});
