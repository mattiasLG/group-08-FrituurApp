import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { App } from './app';
import { signInForTests } from './auth/auth.testing';
import { routes } from './app.routes';
import { LanguageService } from './i18n/language.service';
import { MockTicketApi } from './tickets/mock-ticket-api';
import { TicketApi } from './tickets/ticket-api';

describe('App', () => {
  beforeEach(async () => {
    sessionStorage.clear();
    localStorage.clear();
    // The staff pages need a login; see staffGuard.
    signInForTests('Kitchen');
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter(routes), { provide: TicketApi, useClass: MockTicketApi }],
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

  it('should list the open orders on the default route', async () => {
    const page = await render('/');

    expect(page.querySelector('.ticket-sidebar h1')?.textContent).toContain('Bestellingen');
    expect(page.querySelectorAll('.ticket-list-item').length).toBe(5);
    expect(page.querySelector('app-ticket-panel')).toBeNull();
    expect(page.querySelector('nav a.active')?.textContent?.trim()).toBe('Keuken');
  });

  it('should open several orders at once and close them again', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    const page = fixture.nativeElement as HTMLElement;
    const items = page.querySelectorAll<HTMLButtonElement>('.ticket-list-item');

    items[0].click();
    items[1].click();
    fixture.detectChanges();
    await fixture.whenStable();
    expect(page.querySelectorAll('app-ticket-panel').length).toBe(2);

    items[0].click();
    fixture.detectChanges();
    await fixture.whenStable();
    expect(page.querySelectorAll('app-ticket-panel').length).toBe(1);
  });

  it('should start and finish an order', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    const page = fixture.nativeElement as HTMLElement;

    page.querySelector<HTMLButtonElement>('.ticket-list-item')!.click();
    fixture.detectChanges();
    await fixture.whenStable();

    page.querySelector<HTMLButtonElement>('app-ticket-panel .primary')!.click();
    fixture.detectChanges();
    await fixture.whenStable();
    expect(page.querySelector('app-ticket-panel .ticket-panel__status')?.textContent).toContain(
      'In bereiding',
    );

    page.querySelector<HTMLButtonElement>('app-ticket-panel .primary')!.click();
    fixture.detectChanges();
    await fixture.whenStable();
    expect(page.querySelector('app-ticket-panel')).toBeNull();
    expect(page.querySelectorAll('.ticket-list-item').length).toBe(4);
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
    expect(page.querySelector('.ticket-sidebar h1')?.textContent).toContain('Orders');

  });
});
