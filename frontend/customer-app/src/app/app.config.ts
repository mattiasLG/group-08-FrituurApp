import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import {
  TitleStrategy,
  provideRouter,
  withEnabledBlockingInitialNavigation,
  withInMemoryScrolling,
} from '@angular/router';
import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { TranslatedTitleStrategy } from './i18n/translated-title-strategy';
import { authInterceptor } from './auth/auth.interceptor';

import { routes } from './app.routes';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    // Backend calls; the interceptor adds the login token for our own API.
    provideHttpClient(withFetch(), withInterceptors([authInterceptor])),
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
