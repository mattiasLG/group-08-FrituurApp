import { TestBed } from '@angular/core/testing';
import { LanguageService } from './language.service';

describe('LanguageService', () => {
  let service: LanguageService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LanguageService);
  });

  it('should start in Dutch', () => {
    expect(service.language()).toBe('nl');
    expect(document.documentElement.lang).toBe('nl');
  });

  it('should switch to English', () => {
    service.setLanguage('en');

    expect(service.language()).toBe('en');
    expect(document.documentElement.lang).toBe('en');
    expect(service.translate('language.label')).toBe('Language');
  });

  it('should return the key when a translation is missing', () => {
    expect(service.translate('does.not.exist')).toBe('does.not.exist');
  });
});
