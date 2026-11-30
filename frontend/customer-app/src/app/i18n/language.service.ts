import { DOCUMENT, Injectable, inject, signal } from '@angular/core';
import { DEFAULT_LANGUAGE, LOCALES, Language } from './language';
import { TRANSLATIONS } from './translations';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly document = inject(DOCUMENT);
  private readonly currentLanguage = signal<Language>(DEFAULT_LANGUAGE);

  readonly language = this.currentLanguage.asReadonly();

  constructor() {
    this.document.documentElement.lang = LOCALES[this.currentLanguage()];
  }

  setLanguage(language: Language): void {
    this.currentLanguage.set(language);
    this.document.documentElement.lang = LOCALES[language];
  }

  /**
   * Fallback order: selected language -> Dutch (default) -> the key itself,
   * so a missing translation is visible instead of an empty spot.
   */
  translate(key: string): string {
    return (
      TRANSLATIONS[this.currentLanguage()][key] ?? TRANSLATIONS[DEFAULT_LANGUAGE][key] ?? key
    );
  }
}
