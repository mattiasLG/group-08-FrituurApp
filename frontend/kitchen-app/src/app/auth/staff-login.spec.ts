import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { App } from '../app';
import { routes } from '../app.routes';
import { MockTicketApi } from '../tickets/mock-ticket-api';
import { TicketApi } from '../tickets/ticket-api';
import { AUTH_API } from './auth.config';
import { authInterceptor } from './auth.interceptor';
import { signInForTests } from './auth.testing';

const session = (role: string) => ({
  accessToken: 'token-123',
  expiresAtUtc: new Date(Date.now() + 3_600_000).toISOString(),
  account: { id: 's1', email: 'staff@frituur.test', displayName: 'Sam', role },
});

describe('Staff login', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    sessionStorage.clear();
    localStorage.clear();
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        provideRouter(routes),
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: TicketApi, useClass: MockTicketApi },
      ],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  async function open(url: string) {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl(url);
    await fixture.whenStable();
    fixture.detectChanges();
    return { fixture, page: fixture.nativeElement as HTMLElement };
  }

  async function submitLogin(
    fixture: { detectChanges(): void; whenStable(): Promise<unknown> },
    page: HTMLElement,
    role: string,
  ) {
    page.querySelector<HTMLInputElement>('#auth-email')!.value = 'staff@frituur.test';
    page.querySelector<HTMLInputElement>('#auth-password')!.value = 'geheim-123';
    page
      .querySelector<HTMLFormElement>('.auth-form')!
      .dispatchEvent(new SubmitEvent('submit', { cancelable: true }));
    http.expectOne(`${AUTH_API.baseUrl}/login`).flush(session(role));
    await fixture.whenStable();
    fixture.detectChanges();
  }

  it('sends a visitor without login to the login page, without a way to register', async () => {
    const { page } = await open('/demo');

    expect(TestBed.inject(Router).url).toBe('/login?returnUrl=' + encodeURIComponent('/demo'));
    expect(page.querySelector('app-demo-page')).toBeNull();
    expect(page.querySelector('app-login-page .auth-form')).toBeTruthy();
    expect(page.querySelector('.auth-switch')).toBeNull();
  });

  it('returns to the requested page after logging in as Kitchen', async () => {
    const { fixture, page } = await open('/demo');

    await submitLogin(fixture, page, 'Kitchen');

    expect(TestBed.inject(Router).url).toBe('/demo');
    expect(page.querySelector('app-demo-page')).toBeTruthy();
    expect(page.querySelector('header .header-account')?.textContent).toContain('Sam');
  });

  it('refuses a Customer account', async () => {
    const { fixture, page } = await open('/demo');

    await submitLogin(fixture, page, 'Customer');

    expect(TestBed.inject(Router).url).toContain('/login');
    expect(page.querySelector('[role="alert"]')?.textContent).toContain(
      'geen toegang tot deze app',
    );
    expect(page.querySelector('app-demo-page')).toBeNull();
  });

  it('goes back to the login page after signing out', async () => {
    signInForTests('Kitchen');
    const { fixture, page } = await open('/demo');
    expect(page.querySelector('app-demo-page')).toBeTruthy();

    page.querySelector<HTMLButtonElement>('header button.login')!.click();
    await fixture.whenStable();
    fixture.detectChanges();

    expect(TestBed.inject(Router).url).toBe('/login?returnUrl=' + encodeURIComponent('/demo'));
    expect(page.querySelector('header a.login')?.textContent).toContain('Inloggen');
  });
});
