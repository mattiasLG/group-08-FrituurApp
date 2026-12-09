import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import {
  TitleStrategy,
  provideRouter,
  withEnabledBlockingInitialNavigation,
  withInMemoryScrolling,
} from '@angular/router';
import { TranslatedTitleStrategy } from './i18n/translated-title-strategy';

import { routes } from './app.routes';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    // A new page starts at the top; the back button restores the previous position.
    provideRouter(
      routes,
      // Keep the document loader until the first lazy page is ready to render.
      withEnabledBlockingInitialNavigation(),
      withInMemoryScrolling({ scrollPositionRestoration: 'enabled' }),
    ),
    // Browser tab titles in the selected language.
    { provide: TitleStrategy, useClass: TranslatedTitleStrategy },
  ],
};
