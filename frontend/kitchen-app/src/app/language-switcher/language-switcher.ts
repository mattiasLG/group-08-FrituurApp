import { Component, inject } from '@angular/core';
import { LANGUAGES } from '../i18n/language';
import { LanguageService } from '../i18n/language.service';
import { TranslatePipe } from '../i18n/translate.pipe';

@Component({
  selector: 'app-language-switcher',
  imports: [TranslatePipe],
  templateUrl: './language-switcher.html',
  styleUrl: './language-switcher.css',
})
export class LanguageSwitcher {
  protected readonly languageService = inject(LanguageService);
  protected readonly languages = LANGUAGES;
}
