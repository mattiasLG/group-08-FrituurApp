import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { App } from './app';
import { routes } from './app.routes';
import { LanguageService } from './i18n/language.service';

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
  });

  it('should show the kitchen board on the default route', async () => {
    const page = await render('/');

    expect(page.querySelector('.content h1')?.textContent).toContain('Alles onder controle.');
    expect(page.querySelectorAll('.fryer').length).toBe(4);
    expect(page.querySelector('nav a.active')?.textContent?.trim()).toBe('Keuken');
  });

  it('should only offer fried products in the fryer baskets', async () => {
    const page = await render('/');

    const options = Array.from(page.querySelectorAll('.fryer:first-child option'));
    expect(options.length).toBeGreaterThan(0);
    expect(options.map((option) => (option as HTMLOptionElement).value)).not.toContain('cola');
  });

  it('should open the demo page', async () => {
    const page = await render('/demo');

    expect(page.querySelector('.demo h1')?.textContent).toContain('Een spitsuur in één klik.');
    expect(page.querySelector('nav a.active')?.textContent?.trim()).toBe('Demo');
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
    expect(page.querySelector('.content h1')?.textContent).toContain('Everything under control.');
  });
});
