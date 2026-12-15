import {
  Component,
  DestroyRef,
  ElementRef,
  afterNextRender,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable } from 'rxjs';
import { TranslatePipe } from '../../i18n/translate.pipe';
import { Account } from '../account';
import { authErrorKey } from '../auth-error';
import { AuthService } from '../auth.service';

type Mode = 'login' | 'register';

/** Login form; with `allowRegister` it can switch to creating a customer account. */
@Component({
  selector: 'app-login-form',
  imports: [TranslatePipe],
  template: `
    <p class="eyebrow">{{ 'auth.welcome' | t }}</p>
    <h2 id="auth-title">
      {{ (mode() === 'login' ? 'auth.loginTitle' : 'auth.registerTitle') | t }}
    </h2>
    <form class="auth-form" (submit)="submit($event)">
      @if (mode() === 'register') {
        <label for="auth-name">{{ 'auth.displayName' | t }}</label>
        <input id="auth-name" name="displayName" autocomplete="name" required maxlength="100" />
      }
      <label for="auth-email">{{ 'auth.email' | t }}</label>
      <input
        id="auth-email"
        name="email"
        type="email"
        autocomplete="email"
        required
        maxlength="254"
      />
      <label for="auth-password">{{ 'auth.password' | t }}</label>
      <input
        id="auth-password"
        name="password"
        type="password"
        required
        maxlength="128"
        [attr.minlength]="mode() === 'register' ? 8 : null"
        [attr.autocomplete]="mode() === 'register' ? 'new-password' : 'current-password'"
        [attr.aria-describedby]="mode() === 'register' ? 'auth-password-hint' : null"
      />
      @if (mode() === 'register') {
        <p class="auth-hint" id="auth-password-hint">{{ 'auth.passwordHint' | t }}</p>
      }
      @if (errorKey(); as key) {
        <p class="error" role="alert">{{ key | t }}</p>
      }
      <button class="primary full" type="submit" [disabled]="busy()">
        {{ (busy() ? 'auth.busy' : mode() === 'login' ? 'auth.login' : 'auth.register') | t }}
      </button>
    </form>
    @if (allowRegister()) {
      <button type="button" class="auth-switch" (click)="switchMode()">
        {{ (mode() === 'login' ? 'auth.noAccount' : 'auth.existingAccount') | t }}
      </button>
    }
  `,
})
export class LoginForm {
  private readonly auth = inject(AuthService);
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly destroyRef = inject(DestroyRef);

  /** Customers may create an account; staff accounts are made by the administrator. */
  readonly allowRegister = input(false);
  /** Emits the account after a successful login or registration. */
  readonly done = output<Account>();

  protected readonly mode = signal<Mode>('login');
  protected readonly busy = signal(false);
  protected readonly errorKey = signal<string | null>(null);

  constructor() {
    afterNextRender(() => this.focusFirstField());
  }

  protected switchMode(): void {
    this.mode.update((mode) => (mode === 'login' ? 'register' : 'login'));
    this.errorKey.set(null);
    requestAnimationFrame(() => this.focusFirstField());
  }

  protected submit(event: SubmitEvent): void {
    event.preventDefault();
    if (this.busy()) return;

    const data = new FormData(event.target as HTMLFormElement);
    const value = (name: string) => String(data.get(name) ?? '');
    const request: Observable<Account> =
      this.mode() === 'login'
        ? this.auth.login(value('email').trim(), value('password'))
        : this.auth.register(value('displayName').trim(), value('email').trim(), value('password'));

    this.busy.set(true);
    this.errorKey.set(null);
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (account) => {
        this.busy.set(false);
        this.done.emit(account);
      },
      error: (error: unknown) => {
        this.busy.set(false);
        this.errorKey.set(authErrorKey(error));
      },
    });
  }

  private focusFirstField(): void {
    this.host.nativeElement.querySelector<HTMLInputElement>('input')?.focus();
  }
}
