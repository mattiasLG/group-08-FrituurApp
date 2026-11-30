import { TestBed } from '@angular/core/testing';
import { LanguageSwitcher } from './language-switcher';
import { LanguageService } from '../i18n/language.service';

describe('LanguageSwitcher', () => {
  beforeEach(async () => {
    sessionStorage.clear();
    await TestBed.configureTestingModule({
      imports: [LanguageSwitcher],
    }).compileComponents();
  });

  it('should show a button for Dutch and English', () => {
    const fixture = TestBed.createComponent(LanguageSwitcher);
    fixture.detectChanges();

    const buttons = fixture.nativeElement.querySelectorAll('button');
    expect(buttons.length).toBe(2);
    expect(buttons[0].textContent.trim()).toBe('NL');
    expect(buttons[1].textContent.trim()).toBe('EN');
  });

  it('should change the language when a button is clicked', async () => {
    const fixture = TestBed.createComponent(LanguageSwitcher);
    const service = TestBed.inject(LanguageService);
    fixture.detectChanges();

    const englishButton: HTMLButtonElement = fixture.nativeElement.querySelectorAll('button')[1];
    englishButton.click();
    await fixture.whenStable();

    expect(service.language()).toBe('en');
    expect(englishButton.getAttribute('aria-pressed')).toBe('true');
  });
});
