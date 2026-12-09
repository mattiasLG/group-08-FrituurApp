import { TestBed } from '@angular/core/testing';
import { LANGUAGE_STORAGE_KEY, LanguageService } from './language.service';
import { en } from './en';
import { nl } from './nl';

describe('LanguageService', () => {
  let service: LanguageService;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({});
    service = TestBed.inject(LanguageService);
  });

  it('should start in Dutch (nl-BE)', () => {
    expect(service.language()).toBe('nl');
    expect(document.documentElement.lang).toBe('nl-BE');
    expect(service.translate('cart.total')).toBe('Totaal');
  });

  it('should switch to English', () => {
    service.setLanguage('en');

    expect(service.language()).toBe('en');
    expect(document.documentElement.lang).toBe('en');
    expect(service.translate('cart.total')).toBe('Total');
  });

  it('should format euro prices without a space between the symbol and amount', () => {
    expect(service.money(320)).toBe('€3,20');
    service.setLanguage('en');
    expect(service.money(320)).toBe('€3.20');
  });

  it('should return the key when a translation is missing', () => {
    expect(service.translate('does.not.exist')).toBe('does.not.exist');
  });

  it('should have an English text for every Dutch key', () => {
    expect(Object.keys(en).sort()).toEqual(Object.keys(nl).sort());
  });
});

describe('LanguageService session storage', () => {
  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({});
  });

  it('should store the selected language in the session', () => {
    TestBed.inject(LanguageService).setLanguage('en');

    expect(sessionStorage.getItem(LANGUAGE_STORAGE_KEY)).toBe('en');
  });

  it('should restore the stored language on start', () => {
    sessionStorage.setItem(LANGUAGE_STORAGE_KEY, 'en');

    const service = TestBed.inject(LanguageService);

    expect(service.language()).toBe('en');
    expect(document.documentElement.lang).toBe('en');
  });

  it('should use the default language when the stored value is invalid', () => {
    sessionStorage.setItem(LANGUAGE_STORAGE_KEY, 'fr');

    expect(TestBed.inject(LanguageService).language()).toBe('nl');
  });
});
