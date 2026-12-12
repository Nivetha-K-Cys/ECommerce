import { bootstrapApplication } from '@angular/platform-browser';
import { provideRouter } from '@angular/router';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { App } from './app/app';
import { authInterceptor } from './app/auth/auth.interceptor';
import { requestStateInterceptor } from './app/quality/request-state';
import { routes } from './app/app.routes';
bootstrapApplication(App, { providers: [provideRouter(routes), provideHttpClient(withInterceptors([authInterceptor,requestStateInterceptor]))] }).catch(console.error);
