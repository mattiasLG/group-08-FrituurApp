export type Language = 'nl' | 'en';

export const LANGUAGES: readonly Language[] = ['nl', 'en'];

export const DEFAULT_LANGUAGE: Language = 'nl';

/** Value for <html lang="...">: Dutch is Belgian Dutch (nl-BE). */
export const LOCALES: Record<Language, string> = {
  nl: 'nl-BE',
  en: 'en',
};

/** Locale used for numbers and prices (euro). */
export const NUMBER_LOCALES: Record<Language, string> = {
  nl: 'nl-BE',
  en: 'en-IE',
};

/** Text that comes with data (e.g. product names), in both languages. */
export type LocalizedText = Record<Language, string>;
