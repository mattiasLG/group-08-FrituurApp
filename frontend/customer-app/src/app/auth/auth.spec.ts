import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { App } from '../app';
import { routes } from '../app.routes';
import { AUTH_API } from './auth.config';
import { authInterceptor } from './auth.interceptor';
import { AUTH_STORAGE_KEY, AuthService } from './auth.service';
import { signInForTests } from './auth.testing';

const session = (role = 'Customer', minutes = 60) => ({
  accessToken: 'token-123',
  expiresAtUtc: new Date(Date.now() + minutes * 60_000).toISOString(),
  account: { id: 'a1', email: 'jan@mail.test', displayName: 'Jan', role },
});

describe('Login and registration', () => {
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
      ],
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('logs in, remembers the session and logs out again', () => {
    const auth = TestBed.inject(AuthService);
    let name = '';
    auth.login('jan@mail.test', 'geheim-123').subscribe((account) => (name = account.displayName));

    const request = http.expectOne(`${AUTH_API.baseUrl}/login`);
    expect(request.request.body).toEqual({ email: 'jan@mail.test', password: 'geheim-123' });
    request.flush(session());

    expect(name).toBe('Jan');
    expect(auth.isLoggedIn()).toBe(true);
    expect(JSON.parse(localStorage.getItem(AUTH_STORAGE_KEY)!).accessToken).toBe('token-123');

    auth.logout();
    expect(auth.account()).toBeNull();
    expect(localStorage.getItem(AUTH_STORAGE_KEY)).toBeNull();
  });

  it('ignores an expired stored session', () => {
    localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(session('Customer', -1)));

    expect(TestBed.inject(AuthService).isLoggedIn()).toBe(false);
    expect(localStorage.getItem(AUTH_STORAGE_KEY)).toBeNull();
  });

  it('sends the token only to our own API and logs out when the API refuses it', () => {
    signInForTests('Customer');
    const client = TestBed.inject(HttpClient);

    client.get('https://example.com/other').subscribe();
    expect(http.expectOne('https://example.com/other').request.headers.has('Authorization')).toBe(
      false,
    );

    client.get(`${AUTH_API.apiOrigin}/api/orders`).subscribe({ error: () => undefined });
    const own = http.expectOne(`${AUTH_API.apiOrigin}/api/orders`);
    expect(own.request.headers.get('Authorization')).toBe('Bearer test-token');
    own.flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(TestBed.inject(AuthService).isLoggedIn()).toBe(false);
  });

  it('registers from the header dialog, shows errors and the name after success', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    await fixture.whenStable();
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;

    page.querySelector<HTMLButtonElement>('header .login')!.click();
    fixture.detectChanges();
    const dialog = page.querySelector('[role="dialog"]')!;
    expect(dialog.getAttribute('aria-modal')).toBe('true');
    expect(dialog.querySelector('h2')?.textContent).toContain('Log in op je account');

    dialog.querySelector<HTMLButtonElement>('.auth-switch')!.click();
    fixture.detectChanges();
    expect(dialog.querySelector('h2')?.textContent).toContain('Maak een account');

    const fill = (id: string, value: string) => {
      const input = dialog.querySelector<HTMLInputElement>(`#${id}`)!;
      input.value = value;
    };
    fill('auth-name', 'Jan');
    fill('auth-email', 'jan@mail.test');
    fill('auth-password', 'geheim-123');
    const form = dialog.querySelector<HTMLFormElement>('form')!;

    form.dispatchEvent(new SubmitEvent('submit', { cancelable: true }));
    const taken = http.expectOne(`${AUTH_API.baseUrl}/register`);
    expect(taken.request.body).toEqual({
      displayName: 'Jan',
      email: 'jan@mail.test',
      password: 'geheim-123',
    });
    taken.flush({}, { status: 409, statusText: 'Conflict' });
    fixture.detectChanges();
    expect(dialog.querySelector('[role="alert"]')?.textContent).toContain(
      'Er bestaat al een account met dit e-mailadres.',
    );

    form.dispatchEvent(new SubmitEvent('submit', { cancelable: true }));
    http.expectOne(`${AUTH_API.baseUrl}/register`).flush(session());
    fixture.detectChanges();

    expect(page.querySelector('[role="dialog"]')).toBeNull();
    expect(page.querySelector('header .header-account')?.textContent).toContain('Jan');
    const logout = page.querySelector<HTMLButtonElement>('header .login')!;
    expect(logout.textContent).toContain('Afmelden');

    logout.click();
    fixture.detectChanges();
    expect(page.querySelector('header .header-account')).toBeNull();
    expect(page.querySelector('header .login')?.textContent).toContain('Inloggen');
  });

  it('closes the dialog with Escape and shows a wrong login as one message', async () => {
    const fixture = TestBed.createComponent(App);
    await TestBed.inject(Router).navigateByUrl('/');
    fixture.detectChanges();
    const page = fixture.nativeElement as HTMLElement;

    page.querySelector<HTMLButtonElement>('header .login')!.click();
    fixture.detectChanges();
    page.querySelector<HTMLInputElement>('#auth-email')!.value = 'jan@mail.test';
    page.querySelector<HTMLInputElement>('#auth-password')!.value = 'fout';
    page
      .querySelector<HTMLFormElement>('.auth-form')!
      .dispatchEvent(new SubmitEvent('submit', { cancelable: true }));
    http
      .expectOne(`${AUTH_API.baseUrl}/login`)
      .flush({}, { status: 401, statusText: 'Unauthorized' });
    fixture.detectChanges();
    expect(page.querySelector('[role="alert"]')?.textContent).toContain(
      'E-mailadres of wachtwoord klopt niet.',
    );

    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
    fixture.detectChanges();
    expect(page.querySelector('[role="dialog"]')).toBeNull();
  });
});
