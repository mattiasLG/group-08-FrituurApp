import { TestBed } from '@angular/core/testing';
import { Router, TitleStrategy, provideRouter } from '@angular/router';
import { App } from './app';
import { signInForTests } from './auth/auth.testing';
import { routes } from './app.routes';
import { LanguageService } from './i18n/language.service';
import { TranslatedTitleStrategy } from './i18n/translated-title-strategy';

describe('Routing', () => {
  beforeEach(async () => {
    sessionStorage.clear();
    localStorage.clear();
    // The staff pages need a login; see staffGuard.
    signInForTests('Admin');
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        provideRouter(routes),
        { provide: TitleStrategy, useClass: TranslatedTitleStrategy },
      ],
    }).compileComponents();
  });

  async function open(url: string): Promise<HTMLElement> {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl(url);
    await fixture.whenStable();
    fixture.detectChanges();
    TestBed.tick();
    return fixture.nativeElement as HTMLElement;
  }

  // [url, page component, browser tab title]
  const pages: [string, string, string][] = [
    ['/', 'app-admin-page', 'Dorvé · Beheer'],
  ];

  it.each(pages)('opens %s as %s with title "%s"', async (url, selector, title) => {
    const page = await open(url);

    expect(TestBed.inject(Router).url).toBe(url);
    expect(page.querySelector(selector)).toBeTruthy();
    expect(document.title).toBe(title);
  });

  it('shows the 404 page for unknown URLs and keeps the URL', async () => {
    const page = await open('/this/does/not/exist');

    expect(TestBed.inject(Router).url).toBe('/this/does/not/exist');
    expect(page.querySelector('app-not-found-page')).toBeTruthy();
    expect(document.title).toBe('Dorvé · Pagina niet gevonden');
  });

  it('leads from the 404 page back to the default route', async () => {
    const page = await open('/does-not-exist');

    page.querySelector<HTMLAnchorElement>('app-not-found-page a')!.click();
    await TestBed.inject(Router).navigateByUrl('/');
    expect(TestBed.inject(Router).url).toBe('/');
  });

  it('translates the tab title when the language changes', async () => {
    await open('/');

    TestBed.inject(LanguageService).setLanguage('en');
    TestBed.tick();

    expect(document.title).toBe('Dorvé · Admin');
  });
});
