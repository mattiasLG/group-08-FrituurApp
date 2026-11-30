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

  it('should render the header with navigation, language switcher and footer', async () => {
    const page = await render('/');

    expect(page.querySelectorAll('nav a').length).toBe(5);
    expect(page.querySelector('app-language-switcher')).toBeTruthy();
    expect(page.querySelector('footer')).toBeTruthy();
    expect(page.querySelector('nav a.active')?.textContent?.trim()).toBe('Beheer');
  });

  it('should list every seed product on the dashboard', async () => {
    const page = await render('/');

    expect(page.querySelector('.content h1')?.textContent).toContain('Beheer & overzicht');
    expect(page.querySelectorAll('.admin-menu-row').length).toBe(PRODUCTS.length);
  });

  it('should send unknown URLs back to the dashboard', async () => {
    await render('/does-not-exist');

    expect(TestBed.inject(Router).url).toBe('/');
  });

  it('should update the text after switching to English', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();

    TestBed.inject(LanguageService).setLanguage('en');
    fixture.detectChanges();

    const page = fixture.nativeElement as HTMLElement;
    expect(page.querySelector('.content h1')?.textContent).toContain('Manage & overview');
  });
});
