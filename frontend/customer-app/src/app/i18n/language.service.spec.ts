import { TestBed } from '@angular/core/testing';
import { LanguageService } from './language.service';
import { en } from './en';
import { nl } from './nl';

describe('LanguageService', () => {
  let service: LanguageService;

  beforeEach(() => {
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

  it('should return the key when a translation is missing', () => {
    expect(service.translate('does.not.exist')).toBe('does.not.exist');
  });

  it('should have an English text for every Dutch key', () => {
    expect(Object.keys(en).sort()).toEqual(Object.keys(nl).sort());
  });
});
