import {DOCUMENT, Injectable, inject, signal} from '@angular/core';
import {DEFAULT_LANGUAGE, Language} from './language';
import {TRANSLATIONS} from './translations';

@Injectable({providedIn: 'root'})
export class LanguageService {
    private readonly document = inject(DOCUMENT);
    private readonly currentLanguage = signal<Language>(DEFAULT_LANGUAGE);

    readonly language = this.currentLanguage.asReadonly();

    constructor() {
        this.document.documentElement.lang = this.currentLanguage();
    }

    setLanguage(language: Language): void {
        this.currentLanguage.set(Language);
        this.document.documentElement.lang = language;
    }

    translate(key: string): string {
        return TRANSLATIONS[key]?.[this.currentLanguage()] ?? 'Translation not available.';
    }
}