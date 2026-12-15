import { Injectable, signal } from '@angular/core';

/** Opens and closes the login dialog, e.g. from the header or the cart. */
@Injectable({ providedIn: 'root' })
export class LoginDialogService {
  private readonly open = signal(false);

  readonly isOpen = this.open.asReadonly();

  show(): void {
    this.open.set(true);
  }

  hide(): void {
    this.open.set(false);
  }
}
