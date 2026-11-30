import { DOCUMENT, Injectable, inject, signal } from '@angular/core';
import { DEFAULT_LANGUAGE, LANGUAGES, LOCALES, Language } from './language';
import { TRANSLATIONS } from './translations';

/** sessionStorage key: the choice lives as long as the browser tab/session. */
export const LANGUAGE_STORAGE_KEY = 'frituur-language';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly document = inject(DOCUMENT);
  private readonly currentLanguage = signal<Language>(this.readStoredLanguage());

  readonly language = this.currentLanguage.asReadonly();

  constructor() {
    this.document.documentElement.lang = LOCALES[this.currentLanguage()];
  }

  setLanguage(language: Language): void {
    this.currentLanguage.set(language);
    this.document.documentElement.lang = LOCALES[language];
    this.storeLanguage(language);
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

  /** Stored choice, or the default when nothing (valid) was stored. */
  private readStoredLanguage(): Language {
    try {
      const stored = this.document.defaultView?.sessionStorage.getItem(LANGUAGE_STORAGE_KEY);
      return LANGUAGES.find((language) => language === stored) ?? DEFAULT_LANGUAGE;
    } catch {
      // Storage can be blocked (privacy settings, sandboxed iframe).
      return DEFAULT_LANGUAGE;
    }
  }

  private storeLanguage(language: Language): void {
    try {
      this.document.defaultView?.sessionStorage.setItem(LANGUAGE_STORAGE_KEY, language);
    } catch {
      // Not critical: the language still works, it just isn't remembered.
    }
  }
}
