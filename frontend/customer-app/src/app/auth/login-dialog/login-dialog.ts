import {
  Component,
  DOCUMENT,
  ElementRef,
  HostListener,
  effect,
  inject,
  untracked,
} from '@angular/core';
import { TranslatePipe } from '../../i18n/translate.pipe';
import { LoginForm } from '../login-form/login-form';
import { LoginDialogService } from './login-dialog.service';

/** Customer login and registration in a dialog over the current page. */
@Component({
  selector: 'app-login-dialog',
  imports: [LoginForm, TranslatePipe],
  template: `
    @if (dialog.isOpen()) {
      <div class="auth-overlay" (click)="onBackdrop($event)">
        <section class="auth-card" role="dialog" aria-modal="true" aria-labelledby="auth-title">
          <button
            type="button"
            class="close"
            [attr.aria-label]="'common.close' | t"
            (click)="close()"
          >
            ×
          </button>
          <app-login-form [allowRegister]="true" (done)="close()" />
        </section>
      </div>
    }
  `,
})
export class LoginDialog {
  protected readonly dialog = inject(LoginDialogService);
  private readonly document = inject(DOCUMENT);
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  /** Where the focus goes back to when the dialog closes (normally the login button). */
  private returnFocus: HTMLElement | null = null;

  constructor() {
    effect(() => {
      if (this.dialog.isOpen()) {
        untracked(() => (this.returnFocus = this.document.activeElement as HTMLElement | null));
      }
    });
  }

  @HostListener('document:keydown.escape')
  protected onEscape(): void {
    if (this.dialog.isOpen()) this.close();
  }

  /** Keeps Tab inside the dialog while it is open. */
  @HostListener('document:keydown.tab', ['$event'])
  @HostListener('document:keydown.shift.tab', ['$event'])
  protected onTab(event: Event): void {
    if (!this.dialog.isOpen()) return;
    const controls = Array.from(
      this.host.nativeElement.querySelectorAll<HTMLElement>('.auth-card button, .auth-card input'),
    ).filter((control) => !control.hasAttribute('disabled'));
    if (controls.length === 0) return;
    const current = controls.indexOf(this.document.activeElement as HTMLElement);
    const step = (event as KeyboardEvent).shiftKey ? -1 : 1;
    event.preventDefault();
    controls[(current + step + controls.length) % controls.length].focus();
  }

  protected onBackdrop(event: MouseEvent): void {
    if (event.target === event.currentTarget) this.close();
  }

  protected close(): void {
    this.dialog.hide();
    this.returnFocus?.focus?.();
    this.returnFocus = null;
  }
}
