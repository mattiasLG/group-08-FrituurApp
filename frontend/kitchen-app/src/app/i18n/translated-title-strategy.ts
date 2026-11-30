import { Injectable, effect, inject, signal } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { RouterStateSnapshot, TitleStrategy } from '@angular/router';
import { LanguageService } from './language.service';

export const BRAND = 'Dorvé';

/**
 * Route titles are translation keys (e.g. `title: 'nav.menu'`).
 * The browser tab shows "Dorvé · Menu" and follows the language switcher.
 */
@Injectable({ providedIn: 'root' })
export class TranslatedTitleStrategy extends TitleStrategy {
  private readonly title = inject(Title);
  private readonly i18n = inject(LanguageService);
  private readonly titleKey = signal<string | undefined>(undefined);

  constructor() {
    super();
    // Runs again when the route or the language changes.
    effect(() => {
      const key = this.titleKey();
      this.title.setTitle(key ? `${BRAND} · ${this.i18n.translate(key)}` : BRAND);
    });
  }

  override updateTitle(snapshot: RouterStateSnapshot): void {
    this.titleKey.set(this.buildTitle(snapshot));
  }
}
