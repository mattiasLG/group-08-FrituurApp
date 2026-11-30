import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class Language {}

export const LANGUAGES: readonly Language[] = ['nl','en'];

export const DEFAULT_LANGUAGE: Language = 'nl';